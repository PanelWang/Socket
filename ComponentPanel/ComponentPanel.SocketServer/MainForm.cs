using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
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
            if (listener != null)
            {
                listener = null;
            }
            if (listener != null)
            {
                listener = null;
            }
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
                            models[clientId].Stream = stream;

                            _ = SendDataAsync(stream, clientId);

                            _ = RecevieDataAsync(stream, clientId);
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

        private async Task SendDataAsync(NetworkStream stream, string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            byte[] dataBytes = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(dataBytes, 0, dataBytes.Length);

            OnSend.Invoke(message, EventArgs.Empty);
        }

        private async Task RecevieDataAsync(NetworkStream stream, string clientId)
        {
            byte[] buffer = new byte[1_024];
            while (listener != null)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0)
                {
                    stream.Close();
                    OnDisconnect.Invoke(clientId, EventArgs.Empty);
                    break;
                }

                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                OnReceive.Invoke(message, EventArgs.Empty);
            }
        }

        private void Btn_Stop_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            LoadStatus(0);
            if (listener != null)
            {
                listener.Stop();
                listener = null;
                AddLog("Server stopped.");
                Lv_Clients.Clear();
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
                    _ = SendDataAsync(models[item.Text].Stream, message);
                }
            }
            else
            {
                foreach (ListViewItem item in Lv_Clients.SelectedItems)
                {
                    _ = SendDataAsync(models[item.Text].Stream, message);
                }
            }
        }

        
    }
}
