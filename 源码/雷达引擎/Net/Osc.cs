using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace 雷达引擎.Net
{
    /// <summary>
    /// OSC 1.0 报文（write-only）。
    /// 说明：原程序内置 OSC.NET（第三方库，方法体在加壳时同样被清除），
    /// 这里按 OSC 1.0 规范重写，只保留引擎需要的最小实现。
    /// </summary>
    public abstract class OscPacket
    {
        public abstract byte[] ToBytes();

        protected static void WriteString(BinaryWriter writer, string value)
        {
            byte[] raw = Encoding.ASCII.GetBytes(value ?? string.Empty);
            writer.Write(raw);
            int pad = 4 - (raw.Length % 4);
            for (int i = 0; i < pad; i++)
            {
                writer.Write((byte)0);
            }
        }

        protected static void WriteBlob(BinaryWriter writer, byte[] blob)
        {
            writer.Write(IPAddress.HostToNetworkOrder(blob.Length));
            writer.Write(blob);
            int pad = 4 - (blob.Length % 4);
            for (int i = 0; i < pad; i++)
            {
                writer.Write((byte)0);
            }
        }
    }

    public class OscMessage : OscPacket
    {
        public string Address;
        public List<object> Arguments = new List<object>();

        public OscMessage(string address)
        {
            Address = address;
        }

        public OscMessage Add(object value)
        {
            Arguments.Add(value);
            return this;
        }

        public override byte[] ToBytes()
        {
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(ms, Encoding.ASCII))
            {
                WriteString(writer, Address);

                StringBuilder tags = new StringBuilder(",");
                foreach (object arg in Arguments)
                {
                    if (arg is int || arg is long)
                    {
                        tags.Append('i');
                    }
                    else if (arg is float || arg is double)
                    {
                        tags.Append('f');
                    }
                    else if (arg is byte[])
                    {
                        tags.Append('b');
                    }
                    else
                    {
                        tags.Append('s');
                    }
                }

                WriteString(writer, tags.ToString());

                foreach (object arg in Arguments)
                {
                    if (arg is int || arg is long)
                    {
                        writer.Write(IPAddress.HostToNetworkOrder(Convert.ToInt32(arg)));
                    }
                    else if (arg is float || arg is double)
                    {
                        byte[] fb = BitConverter.GetBytes(Convert.ToSingle(arg));
                        if (BitConverter.IsLittleEndian)
                        {
                            Array.Reverse(fb);
                        }
                        writer.Write(fb);
                    }
                    else if (arg is byte[])
                    {
                        WriteBlob(writer, (byte[])arg);
                    }
                    else
                    {
                        WriteString(writer, Convert.ToString(arg));
                    }
                }

                writer.Flush();
                return ms.ToArray();
            }
        }
    }

    public class OscBundle : OscPacket
    {
        public long TimeTag;
        public List<OscPacket> Messages = new List<OscPacket>();

        public OscBundle()
        {
            // 立即发送（0x0000000000000001）
            TimeTag = 1;
        }

        public OscBundle Add(OscMessage message)
        {
            Messages.Add(message);
            return this;
        }

        public override byte[] ToBytes()
        {
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(ms, Encoding.ASCII))
            {
                WriteString(writer, "#bundle");

                byte[] tag = BitConverter.GetBytes(TimeTag);
                if (BitConverter.IsLittleEndian)
                {
                    Array.Reverse(tag);
                }
                writer.Write(tag);

                foreach (OscPacket packet in Messages)
                {
                    byte[] body = packet.ToBytes();
                    writer.Write(IPAddress.HostToNetworkOrder(body.Length));
                    writer.Write(body);
                }

                writer.Flush();
                return ms.ToArray();
            }
        }
    }

    /// <summary>OSC 发送器（UDP）。</summary>
    public class OscTransmitter : IDisposable
    {
        private readonly UdpClient client;
        private readonly IPEndPoint endpoint;

        public OscTransmitter(string host, int port)
        {
            client = new UdpClient();
            client.EnableBroadcast = true;
            endpoint = new IPEndPoint(IPAddress.Parse(host), port);
        }

        public void Send(OscPacket packet)
        {
            byte[] data = packet.ToBytes();
            client.Send(data, data.Length, endpoint);
        }

        public void Dispose()
        {
            try
            {
                client.Close();
            }
            catch (Exception)
            {
            }
        }
    }
}
