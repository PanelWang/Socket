using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting.Messaging;
using System.Text;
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
        private TcpClient client;
        private NetworkStream stream;
        public MainForm()
        {
            InitializeComponent();

            OnConnect += MainForm_OnConnect;
            OnReceive += MainForm_OnReceive;
            OnSend += MainForm_OnSend;
            OnError += MainForm_OnError;

            EnableButton(false);
            LoadStatus(0);
        }

        private void CloseClient()
        {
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
                    OnConnect.Invoke(client.Client.LocalEndPoint.ToString(), EventArgs.Empty);

                    _ = RecevieDataAsync(stream);
                }
            }
            catch (Exception ex)
            {
                OnError.Invoke(ex, EventArgs.Empty);
            }
        }

        private async Task RecevieDataAsync(NetworkStream stream)
        {
            byte[] buffer = new byte[1_024];
            while (client != null)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0)
                {
                    break;
                }
                    
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                OnReceive.Invoke(message, EventArgs.Empty);
            }
        }

        private async Task SendDataAsync(NetworkStream stream, string message)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(buffer, 0, buffer.Length);

            OnSend.Invoke(message, EventArgs.Empty);
        }


        private void Btn_DisConnect_Click(object sender, EventArgs e)
        {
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
