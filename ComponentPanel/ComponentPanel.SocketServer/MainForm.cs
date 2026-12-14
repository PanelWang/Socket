using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentPanel.SocketServer
{
    public partial class MainForm : Form
    {
        private event EventHandler OnStart;
        private event EventHandler OnAccept;
        private event EventHandler OnDisconnect;
        private event EventHandler OnReceive;
        private event EventHandler OnSend;
        private event EventHandler OnError;
        private TcpListener listener = null;
        private ConcurrentDictionary<string, ClientModel> models = null;

        public MainForm()
        {
            InitializeComponent();

            OnStart += MainForm_OnStart;
            OnAccept += MainForm_OnAccept;
            OnReceive += MainForm_OnReceive;
            OnSend += MainForm_OnSend;
            OnError += MainForm_OnError;
            OnDisconnect += MainForm_OnDisconnect;

            EnableButton(false);
        }

        private void MainForm_OnDisconnect(object sender, EventArgs e)
        {
            string clientId = sender as string;
            if(!string.IsNullOrEmpty(clientId))
            {
                Lv_Clients.SafeInvoke(() =>
                {
                    foreach (ListViewItem item in Lv_Clients.Items)
                    {
                        if (item.Text == clientId)
                        {
                            Lv_Clients.Items.Remove(item);
                            break;
                        }
                    }
                });
                AddLog($"Disc: {clientId}");
            }
        }

        private void LoadStatus(int type)
        {
            if(type == 0)
            {
                Ss_Status.SafeInvoke(() =>
                {
                    Tssi_Tip.Text = "服务未启动";
                    Tspb_Progress.Style = ProgressBarStyle.Blocks;
                });
            }
            else if(type == 1)
            {
                Ss_Status.SafeInvoke(() =>
                {
                    Tssi_Tip.Text = "服务启动中";
                    Tspb_Progress.Style = ProgressBarStyle.Marquee;
                });
            }
            else if(type == 2)
            {
                Ss_Status.SafeInvoke(() =>
                {
                    Tssi_Tip.Text = "服务已启动";
                    Tspb_Progress.Style = ProgressBarStyle.Blocks;
                });
            }
        }

        private void EnableButton(bool isStart)
        {
            Btn_Start.SafeInvoke(() => { Btn_Start.Enabled = !isStart; });
            Btn_Stop.SafeInvoke(() => { Btn_Stop.Enabled = isStart; });
            Btn_Send.SafeInvoke(() => { Btn_Send.Enabled = isStart; });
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

        private void MainForm_OnSend(object sender, EventArgs e)
        {
            string message = sender as string;
            if (!string.IsNullOrEmpty(message))
            {
                AddLog($"Send: {message}");
            }
        }

        private void MainForm_OnError(object sender, EventArgs e)
        {
            Exception ex = sender as Exception;
            if (ex != null)
            {
                AddLog($"Err: {ex.Message}");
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

        private void MainForm_OnAccept(object sender, EventArgs e)
        {
            string clientId = sender as string;
            if(!string.IsNullOrEmpty(clientId))
            {
                AddLog($"Conn: {clientId}");
            }
        }

        private void MainForm_OnStart(object sender, EventArgs e)
        {
            IPEndPoint endPoint = sender as IPEndPoint;
            if (endPoint != null)
            {
                EnableButton(true);
                LoadStatus(2);
                AddLog($"Serv: {endPoint.Address}:{endPoint.Port} Success");
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopAllClients();

            if (listener != null)
            {
                listener.Stop();
                listener = null;
            }
        }

        /// <summary>
        /// 停止所有客户端的心跳循环并关闭其连接，用于服务关闭或程序退出时清理资源。
        /// </summary>
        private void StopAllClients()
        {
            if (models == null)
                return;

            foreach (ClientModel model in models.Values)
            {
                model.IsClosing = true;
                model.HeartbeatCts?.Cancel();
                try { model.Stream?.Close(); } catch { }
                try { model.Instance?.Close(); } catch { }
            }
            models.Clear();
        }

        private void Btn_Start_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            LoadStatus(1);
            try
            {
                string ip = Tb_IP.Text.Trim();
                int port = Int32.Parse(Tb_Port.Text.Trim());

                models = new ConcurrentDictionary<string, ClientModel>();
                listener = new TcpListener(IPAddress.Parse(ip), port);
                listener.Start(100);

                OnStart.Invoke(listener.Server.LocalEndPoint, EventArgs.Empty);

                _ = AcceptClientAsync();
            }
            catch (Exception ex)
            {
                EnableButton(false);
                LoadStatus(0);

                OnError.Invoke(ex, EventArgs.Empty);

                if(listener != null)
                {
                    listener.Stop();
                }
            }
        }

        private async Task AcceptClientAsync()
        {
            while (listener != null)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();

                if (client != null)
                {
                    string clientId = AddClientModel(client);
                    if (!string.IsNullOrEmpty(clientId))
                    {
                        OnAccept.Invoke(clientId, EventArgs.Empty);

                        NetworkStream stream = client.GetStream();
                        if (stream != null)
                        {
                            ClientModel model = models[clientId];
                            model.Stream = stream;
                            model.LastActiveTime = DateTime.Now;
                            model.HeartbeatCts = new CancellationTokenSource();

                            _ = SendDataAsync(model, clientId);

                            _ = RecevieDataAsync(model);

                            _ = HeartbeatLoopAsync(model);
                        }
                        else
                        {
                            client.Close();
                        }
                    }
                    else
                    {
                        client.Close();
                    }
                }
            }  
        }

        private string AddClientModel(TcpClient client)
        {
            if (models == null)
                return "";

            IPEndPoint ipep = client.Client.RemoteEndPoint as IPEndPoint;
            if (ipep == null)
                return "";

            ClientModel model = new ClientModel
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientIP = ipep.Address.ToString(),
                ClientPort = ipep.Port,
                Instance = client,
                ConnectedTime = DateTime.Now
            };

            if (models.TryAdd(model.ClientId, model))
            {
                Lv_Clients.SafeInvoke(() =>
                {
                    Lv_Clients.Items.Add(new ListViewItem(new string[] { model.ClientId, DateTime.Now.ToString("HH:mm:ss fff") }));
                });

                return model.ClientId;

            }
            return "";
        }

        private async Task SendDataAsync(ClientModel model, string message)
        {
            if (model?.Stream == null || string.IsNullOrEmpty(message))
                return;

            await SendPacketAsync(model, PacketType.Data, message);

            OnSend.Invoke(message, EventArgs.Empty);
        }

        /// <summary>
        /// 按协议封包后发送。使用每个客户端自己的信号量保证同一连接上的写操作串行化，
        /// 避免心跳包与业务数据包并发交错写入。
        /// </summary>
        private async Task SendPacketAsync(ClientModel model, PacketType type, string payload)
        {
            if (model?.Stream == null)
                return;

            byte[] frame = PacketProtocol.Pack(type, payload);

            await model.SendLock.WaitAsync();
            try
            {
                await model.Stream.WriteAsync(frame, 0, frame.Length);
            }
            catch (Exception) when (model.IsClosing)
            {
                // 正在主动断开连接，流可能已被释放，忽略由此产生的异常
            }
            finally
            {
                model.SendLock.Release();
            }
        }

        private async Task RecevieDataAsync(ClientModel model)
        {
            byte[] buffer = new byte[4_096];
            PacketReceiveBuffer receiveBuffer = new PacketReceiveBuffer();
            NetworkStream stream = model.Stream;

            try
            {
                while (listener != null)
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
                        model.LastActiveTime = DateTime.Now;

                        if (type == PacketType.Data)
                        {
                            OnReceive.Invoke(payload, EventArgs.Empty);
                        }
                        else if (type == PacketType.HeartbeatPing)
                        {
                            _ = SendPacketAsync(model, PacketType.HeartbeatPong, string.Empty);
                        }
                        // HeartbeatPong 仅用于刷新上面的存活时间，无需额外处理。
                    }
                }
            }
            catch (Exception)
            {
                // 读取异常，统一走下方的断线清理逻辑
            }

            DisconnectClient(model.ClientId, "客户端连接已断开");
        }

        /// <summary>
        /// 定时向指定客户端发送心跳包；若超过心跳超时时间未收到该客户端任何数据（含心跳应答），判定连接已断开并主动断开。
        /// </summary>
        private async Task HeartbeatLoopAsync(ClientModel model)
        {
            CancellationToken token = model.HeartbeatCts.Token;
            try
            {
                while (!token.IsCancellationRequested && listener != null)
                {
                    await Task.Delay(PacketProtocol.HeartbeatIntervalMs, token);

                    if ((DateTime.Now - model.LastActiveTime).TotalMilliseconds > PacketProtocol.HeartbeatTimeoutMs)
                    {
                        DisconnectClient(model.ClientId, "心跳超时，客户端无响应");
                        break;
                    }

                    await SendPacketAsync(model, PacketType.HeartbeatPing, string.Empty);
                }
            }
            catch (OperationCanceledException)
            {
                // 客户端断开时的正常取消，无需处理
            }
            catch (Exception ex)
            {
                // 主动断开连接过程中，流可能已被释放，由此产生的异常属于预期情况，无需上报为错误
                if (!model.IsClosing)
                {
                    OnError.Invoke(ex, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// 统一处理客户端断开：从字典中移除、停止心跳、关闭连接并更新 UI。
        /// 使用 ConcurrentDictionary.TryRemove 保证即使接收循环与心跳循环同时触发也只会处理一次。
        /// </summary>
        private void DisconnectClient(string clientId, string reason)
        {
            if (models == null)
                return;

            if (models.TryRemove(clientId, out ClientModel model))
            {
                model.IsClosing = true;
                model.HeartbeatCts?.Cancel();

                try { model.Stream?.Close(); } catch { }
                try { model.Instance?.Close(); } catch { }

                if (!string.IsNullOrEmpty(reason))
                {
                    AddLog($"{reason}: {clientId}");
                }

                OnDisconnect.Invoke(clientId, EventArgs.Empty);
            }
        }

        private void Btn_Stop_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            LoadStatus(0);
            if (listener != null)
            {
                StopAllClients();

                listener.Stop();
                listener = null;

                AddLog("Server stopped.");
                Lv_Clients.Items.Clear();
            }
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            Rtb_Log.Clear();
        }

        private void Btn_Send_Click(object sender, EventArgs e)
        {
            if (Lv_Clients.Items.Count == 0)
                MessageBox.Show("暂无客户端连接，取消发送");

            string message = Rtb_Message.Text.Trim();
            if(string.IsNullOrEmpty(message))
                MessageBox.Show("发送消息内容为空，取消发送");

            int count = Lv_Clients.SelectedItems.Count;
            if(count == 0)
            {
                foreach (ListViewItem item in Lv_Clients.Items)
                {
                    _ = SendDataAsync(models[item.Text], message);
                }
            }
            else
            {
                foreach (ListViewItem item in Lv_Clients.SelectedItems)
                {
                    _ = SendDataAsync(models[item.Text], message);
                }
            }
        }

        
    }
}
