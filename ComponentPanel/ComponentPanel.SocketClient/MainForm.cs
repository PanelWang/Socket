using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentPanel.SocketClient
{
    public partial class MainForm : Form
    {
        private event EventHandler OnConnect;
        private event EventHandler OnReceive;
        private event EventHandler OnSend;
        private event EventHandler OnError;
        private event EventHandler OnDisconnect;
        private TcpClient client;
        private NetworkStream stream;
        private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);
        private readonly object disconnectLock = new object();
        private CancellationTokenSource heartbeatCts;
        private DateTime lastActiveTime;
        private bool isConnected;
        private volatile bool isClosing;
        public MainForm()
        {
            InitializeComponent();

            OnConnect += MainForm_OnConnect;
            OnReceive += MainForm_OnReceive;
            OnSend += MainForm_OnSend;
            OnError += MainForm_OnError;
            OnDisconnect += MainForm_OnDisconnect;

            EnableButton(false);
            LoadStatus(0);
        }

        private void CloseClient()
        {
            isClosing = true;

            heartbeatCts?.Cancel();
            heartbeatCts = null;

            if (stream != null)
            {
                stream.Close();
                stream = null;
            }
            if (client != null)
            {
                client.Close();
                client = null;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CloseClient();
        }

        private void MainForm_OnError(object sender, EventArgs e)
        {
            Exception ex = sender as Exception;
            if (ex != null)
            {
                AddLog($"Err: {ex.Message}");
            }
        }

        private void MainForm_OnSend(object sender, EventArgs e)
        {
            string message = sender as string;
            if (!string.IsNullOrEmpty(message))
            {
                AddLog($"Send: {message}");
            }
        }

        private void MainForm_OnReceive(object sender, EventArgs e)
        {
            string message = sender as string;
            if (!string.IsNullOrEmpty(message))
            {
                AddLog($"Rece: {message}");
            }
        }

        private void MainForm_OnConnect(object sender, EventArgs e)
        {
            string clientId = sender as string;
            if (!string.IsNullOrEmpty(clientId))
            {
                EnableButton(true);
                LoadStatus(2);

                AddLog($"Conn：{clientId}");
            }
        }

        private void MainForm_OnDisconnect(object sender, EventArgs e)
        {
            string reason = sender as string;

            EnableButton(false);
            LoadStatus(0);
            CloseClient();

            AddLog($"Disc: {reason}");
        }

        /// <summary>
        /// 统一处理连接断开（对端关闭连接、读写异常、心跳超时），通过 isConnected 标记防止重复触发。
        /// </summary>
        private void HandleDisconnected(string reason)
        {
            lock (disconnectLock)
            {
                if (!isConnected)
                    return;

                isConnected = false;
            }

            OnDisconnect.Invoke(reason, EventArgs.Empty);
        }

        private void LoadStatus(int type)
        {
            if (type == 0)
            {
                Ss_Status.SafeInvoke(() =>
                {
                    Tssi_Tip.Text = "服务未连接";
                    Tspb_Progress.Style = ProgressBarStyle.Blocks;
                });
            }
            else if (type == 1)
            {
                Ss_Status.SafeInvoke(() =>
                {
                    Tssi_Tip.Text = "服务连接中";
                    Tspb_Progress.Style = ProgressBarStyle.Marquee;
                });
            }
            else if (type == 2)
            {
                Ss_Status.SafeInvoke(() =>
                {
                    Tssi_Tip.Text = "服务已连接";
                    Tspb_Progress.Style = ProgressBarStyle.Blocks;
                });
            }
        }  

        private void EnableButton(bool isConnect)
        {
            Btn_Connect.SafeInvoke(() => { Btn_Connect.Enabled = !isConnect; });
            Btn_DisConnect.SafeInvoke(() => { Btn_DisConnect.Enabled = isConnect; });
            Btn_Send.SafeInvoke(() => { Btn_Send.Enabled = isConnect; });
        }

        private void AddLog(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                Rtb_Log.SafeInvoke(() =>
                {
                    Rtb_Log.AppendText($"{DateTime.Now.ToString("HH:mm:ss fff")} {message} \n");
                });
            }
        }

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            EnableButton(true);
            LoadStatus(1);
            try
            {
                string ip = Tb_IP.Text.Trim();
                int port = Int32.Parse(Tb_Port.Text.Trim());

                isClosing = false;
                stream = null;
                client = new TcpClient();

                _ = ConnectAsync(IPAddress.Parse(ip), port);
            }
            catch (Exception ex)
            {
                EnableButton(false);
                LoadStatus(0);

                OnError.Invoke(ex, EventArgs.Empty);

                if (client != null)
                {
                    client.Close();
                }
            }
        }

        private async Task ConnectAsync(IPAddress ipaddress, int port)
        {
            try
            {
                await client.ConnectAsync(ipaddress, port);

                //客户端连接成功后，获取网络流
                stream = client.GetStream();
                if (stream != null)
                {
                    lastActiveTime = DateTime.Now;
                    isConnected = true;
                    heartbeatCts = new CancellationTokenSource();

                    OnConnect.Invoke(client.Client.LocalEndPoint.ToString(), EventArgs.Empty);

                    _ = RecevieDataAsync(stream);
                    _ = HeartbeatLoopAsync(stream, heartbeatCts.Token);
                }
            }
            catch (Exception ex)
            {
                OnError.Invoke(ex, EventArgs.Empty);
            }
        }

        /// <summary>
        /// 定时向服务端发送心跳包；若超过心跳超时时间未收到服务端任何数据（含心跳应答），判定连接已断开。
        /// </summary>
        private async Task HeartbeatLoopAsync(NetworkStream heartbeatStream, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(PacketProtocol.HeartbeatIntervalMs, token);

                    if ((DateTime.Now - lastActiveTime).TotalMilliseconds > PacketProtocol.HeartbeatTimeoutMs)
                    {
                        HandleDisconnected("心跳超时，服务端无响应");
                        break;
                    }

                    await SendPacketAsync(heartbeatStream, PacketType.HeartbeatPing, string.Empty);
                }
            }
            catch (OperationCanceledException)
            {
                // 连接关闭时的正常取消，无需处理
            }
            catch (Exception ex)
            {
                // 主动断开连接过程中，流可能已被释放，由此产生的异常属于预期情况，无需上报为错误
                if (!isClosing)
                {
                    OnError.Invoke(ex, EventArgs.Empty);
                }
            }
        }

        private async Task RecevieDataAsync(NetworkStream stream)
        {
            byte[] buffer = new byte[4_096];
            PacketReceiveBuffer receiveBuffer = new PacketReceiveBuffer();

            try
            {
                while (client != null)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        break;
                    }

                    // 将本次读取到的数据追加到接收缓冲区，再循环拆包，
                    // 从而兼容一次读取到多个包（粘包）或一个包被拆分为多次读取（半包）的情况。
                    receiveBuffer.Append(buffer, bytesRead);

                    while (receiveBuffer.TryReadPacket(out PacketType type, out string payload))
                    {
                        lastActiveTime = DateTime.Now;

                        if (type == PacketType.Data)
                        {
                            OnReceive.Invoke(payload, EventArgs.Empty);
                        }
                        else if (type == PacketType.HeartbeatPing)
                        {
                            _ = SendPacketAsync(stream, PacketType.HeartbeatPong, string.Empty);
                        }
                        // HeartbeatPong 仅用于刷新上面的存活时间，无需额外处理。
                    }
                }
            }
            catch (Exception ex)
            {
                // 主动断开连接过程中，流可能已被释放，由此产生的异常属于预期情况，无需上报为错误
                if (!isClosing)
                {
                    OnError.Invoke(ex, EventArgs.Empty);
                }
            }

            HandleDisconnected("与服务端的连接已断开");
        }

        private async Task SendDataAsync(NetworkStream stream, string message)
        {
            if (stream == null || string.IsNullOrEmpty(message))
                return;

            await SendPacketAsync(stream, PacketType.Data, message);

            OnSend.Invoke(message, EventArgs.Empty);
        }

        /// <summary>
        /// 按协议封包后发送。使用信号量保证同一连接上的写操作串行化，避免心跳包与业务数据包并发交错写入。
        /// </summary>
        private async Task SendPacketAsync(NetworkStream stream, PacketType type, string payload)
        {
            if (stream == null)
                return;

            byte[] frame = PacketProtocol.Pack(type, payload);

            await sendLock.WaitAsync();
            try
            {
                await stream.WriteAsync(frame, 0, frame.Length);
            }
            catch (Exception) when (isClosing)
            {
                // 正在主动断开连接，流可能已被释放，忽略由此产生的异常
            }
            finally
            {
                sendLock.Release();
            }
        }


        private void Btn_DisConnect_Click(object sender, EventArgs e)
        {
            lock (disconnectLock)
            {
                isConnected = false;
            }

            EnableButton(false);
            LoadStatus(0);
            CloseClient();
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            Rtb_Log.Clear();
        }

        private void Btn_Send_Click(object sender, EventArgs e)
        {
            _ = SendDataAsync(stream, Rtb_Message.Text.Trim());
        }
    }
}
