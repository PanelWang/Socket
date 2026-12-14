using System;
using System.Net.Sockets;
using System.Threading;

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
        /// <summary>最近一次收到该客户端数据或心跳包的时间，用于心跳超时判断。</summary>
        public DateTime LastActiveTime { get; set; }
        /// <summary>用于停止该客户端心跳循环的取消令牌源。</summary>
        public CancellationTokenSource HeartbeatCts { get; set; }
        /// <summary>保证同一连接上写操作串行化，避免心跳包与业务数据包并发交错写入。</summary>
        public SemaphoreSlim SendLock { get; } = new SemaphoreSlim(1, 1);
        /// <summary>标记该连接正在被主动关闭，用于抑制关闭过程中因流已释放而产生的预期内异常。</summary>
        public volatile bool IsClosing;
    }
}
