using System;
using System.Net.Sockets;

namespace ComponentPanel.SocketServer
{
    public class ClientModel
    {
        public string ClientId { get; set; }
        public string ClientIP { get; set; }
        public int ClientPort { get; set; }
        public TcpClient Instance { get; set; }
        public NetworkStream Stream { get; set; }
        public DateTime ConnectedTime { get; set; }
    }
}
