using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace 雷达引擎.Net
{
    /// <summary>
    /// 雷达数据客户端。
    /// 已确认部分（来自反编译出的字符串）：
    ///   启动：{"jsonrpc":"2.0","method":"scan/startStreaming","id":1}\r\n
    ///   停止：{"jsonrpc":"2.0","method":"scan/stopStreaming","id":1}\r\n
    /// 说明：这两个 JSON-RPC 命令通过 TCP 发到 Config.xml 中该雷达的 IP/端口（默认 2112）。
    /// 雷达回传的"帧"是厂商私有二进制，原始解析代码已被加壳清除，
    /// 因此这里把帧结构集中到 <see cref="RadarFrameParser"/>，便于按实际雷达手册替换。
    /// </summary>
    public class RadarClient : IDisposable
    {
        public const string 启动命令 = "{\"jsonrpc\":\"2.0\",\"method\":\"scan/startStreaming\",\"id\":1}\r\n";
        public const string 停止命令 = "{\"jsonrpc\":\"2.0\",\"method\":\"scan/stopStreaming\",\"id\":1}\r\n";

        private TcpClient client;
        private NetworkStream stream;
        private Thread worker;
        private volatile bool running;

        public string IP { get; private set; }
        public int Port { get; private set; }
        public bool Online { get; private set; }

        /// <summary>收到一帧原始数据。</summary>
        public event Action<byte[]> FrameReceived;

        /// <summary>连接状态变化。</summary>
        public event Action<RadarClient, bool> OnlineChanged;

        public RadarClient(string ip, int port)
        {
            IP = ip;
            Port = port;
        }

        /// <summary>建立 TCP 连接并下发启动命令。</summary>
        public bool Start()
        {
            try
            {
                client = new TcpClient();
                client.NoDelay = true;
                client.ReceiveTimeout = 3000;
                client.Connect(IPAddress.Parse(IP), Port);
                stream = client.GetStream();

                byte[] cmd = Encoding.ASCII.GetBytes(启动命令);
                stream.Write(cmd, 0, cmd.Length);
                stream.Flush();

                running = true;
                worker = new Thread(ReceiveLoop);
                worker.IsBackground = true;
                worker.Name = "radar-" + IP + ":" + Port;
                worker.Start();

                SetOnline(true);
                return true;
            }
            catch (Exception)
            {
                Dispose();
                SetOnline(false);
                return false;
            }
        }

        /// <summary>下发停止命令并断开。</summary>
        public void Stop()
        {
            running = false;
            try
            {
                if (stream != null)
                {
                    byte[] cmd = Encoding.ASCII.GetBytes(停止命令);
                    stream.Write(cmd, 0, cmd.Length);
                    stream.Flush();
                }
            }
            catch (Exception)
            {
            }

            Dispose();
            SetOnline(false);
        }

        private void SetOnline(bool value)
        {
            if (Online == value)
            {
                return;
            }

            Online = value;
            Action<RadarClient, bool> handler = OnlineChanged;
            if (handler != null)
            {
                handler(this, value);
            }
        }

        private void ReceiveLoop()
        {
            byte[] header = new byte[4];
            byte[] buffer = new byte[64 * 1024];

            while (running)
            {
                try
                {
                    if (!ReadExactly(header, 4))
                    {
                        break;
                    }

                    int length = BitConverter.ToInt32(header, 0);
                    if (length <= 0 || length > buffer.Length)
                    {
                        // 帧头异常，断开重连由上层负责
                        break;
                    }

                    if (!ReadExactly(buffer, length))
                    {
                        break;
                    }

                    byte[] payload = new byte[length];
                    Buffer.BlockCopy(buffer, 0, payload, 0, length);

                    Action<byte[]> handler = FrameReceived;
                    if (handler != null)
                    {
                        handler(payload);
                    }
                }
                catch (Exception)
                {
                    break;
                }
            }

            SetOnline(false);
        }

        private bool ReadExactly(byte[] buffer, int count)
        {
            int offset = 0;
            while (offset < count)
            {
                int read = stream.Read(buffer, offset, count - offset);
                if (read <= 0)
                {
                    return false;
                }
                offset += read;
            }

            return true;
        }

        public void Dispose()
        {
            running = false;
            try
            {
                if (stream != null)
                {
                    stream.Close();
                }
            }
            catch (Exception)
            {
            }

            try
            {
                if (client != null)
                {
                    client.Close();
                }
            }
            catch (Exception)
            {
            }

            stream = null;
            client = null;
        }
    }

    /// <summary>
    /// 雷达帧解析。
    /// ⚠ 假设：帧体为 4 字节小端点计数 + N*(2 字节角度 ×0.01° + 2 字节距离 mm)。
    /// 原始解析在 Litra/SDKELI 两个方法里且已被清除，若实际雷达不符，
    /// 只需要改这一个方法，其余（标定/映射/转发）不受影响。
    /// </summary>
    public static class RadarFrameParser
    {
        public static Point[] Parse(int mode, byte[] frame, int rotateDeg, bool flipX, bool flipY)
        {
            if (frame == null || frame.Length < 4)
            {
                return new Point[0];
            }

            int count = BitConverter.ToInt32(frame, 0);
            int maxPoints = (frame.Length - 4) / 4;
            if (count <= 0 || count > maxPoints)
            {
                count = maxPoints;
            }

            Point[] points = new Point[count];
            int offset = 4;
            for (int i = 0; i < count; i++)
            {
                ushort angleRaw = BitConverter.ToUInt16(frame, offset);
                ushort distance = BitConverter.ToUInt16(frame, offset + 2);
                offset += 4;

                float angleDeg = angleRaw * 0.01f;
                PointF p = Core.Correction.PolarToCartesian(angleDeg, distance, rotateDeg, flipX, flipY);
                points[i] = new Point((int)Math.Round(p.X), (int)Math.Round(p.Y));
            }

            return points;
        }
    }
}
