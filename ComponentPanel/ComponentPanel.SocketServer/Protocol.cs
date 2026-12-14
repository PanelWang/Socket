using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ComponentPanel.SocketServer
{
    /// <summary>
    /// 数据包类型。
    /// </summary>
    public enum PacketType : byte
    {
        /// <summary>普通业务数据。</summary>
        Data = 1,
        /// <summary>心跳请求。</summary>
        HeartbeatPing = 2,
        /// <summary>心跳应答。</summary>
        HeartbeatPong = 3
    }

    /// <summary>
    /// 简单的 TCP 封包协议：1 字节类型 + 4 字节网络字节序长度 + N 字节 UTF8 负载。
    /// 用于解决 TCP 传输中的粘包、半包问题。
    /// </summary>
    public static class PacketProtocol
    {
        /// <summary>包头长度（类型 1 字节 + 长度 4 字节）。</summary>
        public const int HeaderLength = 5;

        /// <summary>心跳发送间隔（毫秒）。</summary>
        public const int HeartbeatIntervalMs = 5_000;

        /// <summary>心跳超时时间（毫秒），超过该时间未收到任何数据则判定连接已断开。</summary>
        public const int HeartbeatTimeoutMs = 15_000;

        public static byte[] Pack(PacketType type, string payload)
        {
            byte[] payloadBytes = string.IsNullOrEmpty(payload) ? new byte[0] : Encoding.UTF8.GetBytes(payload);
            byte[] frame = new byte[HeaderLength + payloadBytes.Length];

            frame[0] = (byte)type;

            byte[] lengthBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(payloadBytes.Length));
            Buffer.BlockCopy(lengthBytes, 0, frame, 1, 4);

            Buffer.BlockCopy(payloadBytes, 0, frame, HeaderLength, payloadBytes.Length);

            return frame;
        }
    }

    /// <summary>
    /// 累积网络流读取到的字节，并按照 <see cref="PacketProtocol"/> 协议拆包。
    /// 自动处理一次读取到多个完整包（粘包）以及一个包被拆分为多次读取（半包）的情况。
    /// </summary>
    public class PacketReceiveBuffer
    {
        private readonly List<byte> buffer = new List<byte>();

        public void Append(byte[] data, int count)
        {
            if (count <= 0)
                return;

            if (count == data.Length)
            {
                buffer.AddRange(data);
            }
            else
            {
                byte[] slice = new byte[count];
                Array.Copy(data, slice, count);
                buffer.AddRange(slice);
            }
        }

        /// <summary>
        /// 尝试从缓冲区中取出一个完整的数据包。缓冲区数据不足以构成完整包（半包）时返回 false。
        /// 调用方应循环调用该方法，直到返回 false，以取出粘在一起的多个包。
        /// </summary>
        public bool TryReadPacket(out PacketType type, out string payload)
        {
            type = default(PacketType);
            payload = string.Empty;

            if (buffer.Count < PacketProtocol.HeaderLength)
                return false;

            byte[] lengthBytes = buffer.GetRange(1, 4).ToArray();
            int payloadLength = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(lengthBytes, 0));

            if (payloadLength < 0)
            {
                // 非法包头，清空缓冲区避免死循环
                buffer.Clear();
                throw new InvalidOperationException("接收到非法数据包。");
            }

            int totalLength = PacketProtocol.HeaderLength + payloadLength;
            if (buffer.Count < totalLength)
                return false; // 半包，等待更多数据到达

            type = (PacketType)buffer[0];
            payload = payloadLength > 0
                ? Encoding.UTF8.GetString(buffer.GetRange(PacketProtocol.HeaderLength, payloadLength).ToArray())
                : string.Empty;

            buffer.RemoveRange(0, totalLength);
            return true;
        }
    }
}
