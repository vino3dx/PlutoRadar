using System;
using System.Collections.Generic;

namespace 雷达引擎.Net
{
    /// <summary>一个 TUIO 光标（手指）实例。</summary>
    public class TuioCursor
    {
        public int SessionID;
        public float X;
        public float Y;
        public float VX;
        public float VY;
        public bool Alive = true;

        public TuioCursor(int sessionId, float x, float y)
        {
            SessionID = sessionId;
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// TUIO 1.1 / 2Dcur 服务端。
    /// 恢复依据：反编译出的 TUIO 服务类（构造参数 host="255.255.255.255", port=3333
    /// 以及 addTuioCursor / updateTuioCursor / removeTuioCursor / initFrame / commitFrame）。
    /// 妙展播放器通过 3333 端口接收 TUIO 触摸。
    /// </summary>
    public class TuioServer : IDisposable
    {
        private readonly OscTransmitter transmitter;
        private readonly List<TuioCursor> cursorList = new List<TuioCursor>();
        private int frameID;
        private int sessionID;

        public TuioServer(string host = "255.255.255.255", int port = 3333, int size = 65536)
        {
            transmitter = new OscTransmitter(host, port);
        }

        public IList<TuioCursor> Cursors { get { return cursorList; } }

        public int SessionID { get { return sessionID; } }

        public int FrameID { get { return frameID; } }

        public TuioCursor AddTuioCursor(float x, float y)
        {
            TuioCursor cursor = new TuioCursor(++sessionID, x, y);
            cursorList.Add(cursor);
            return cursor;
        }

        public void UpdateTuioCursor(TuioCursor cursor, float x, float y)
        {
            if (cursor == null)
            {
                return;
            }

            cursor.VX = x - cursor.X;
            cursor.VY = y - cursor.Y;
            cursor.X = x;
            cursor.Y = y;
            cursor.Alive = true;
        }

        public void RemoveTuioCursor(TuioCursor cursor)
        {
            if (cursor != null)
            {
                cursorList.Remove(cursor);
            }
        }

        public void Clear()
        {
            cursorList.Clear();
        }

        /// <summary>一帧开始：清空存活标记。</summary>
        public void InitFrame()
        {
            foreach (TuioCursor cursor in cursorList)
            {
                cursor.Alive = false;
            }
        }

        /// <summary>一帧结束：发送 alive / set / fseq。</summary>
        public void CommitFrame()
        {
            frameID++;

            OscBundle bundle = new OscBundle();

            // alive：本帧仍然存在的会话
            OscMessage alive = new OscMessage("/tuio/2Dcur").Add("alive");
            List<TuioCursor> stale = new List<TuioCursor>();
            foreach (TuioCursor cursor in cursorList)
            {
                if (cursor.Alive)
                {
                    alive.Add(cursor.SessionID);
                }
                else
                {
                    stale.Add(cursor);
                }
            }
            bundle.Add(alive);

            // set：每个光标的坐标与速度
            foreach (TuioCursor cursor in cursorList)
            {
                if (!cursor.Alive)
                {
                    continue;
                }

                bundle.Add(new OscMessage("/tuio/2Dcur")
                    .Add("set")
                    .Add(cursor.SessionID)
                    .Add(cursor.X)
                    .Add(cursor.Y)
                    .Add(cursor.VX)
                    .Add(cursor.VY)
                    .Add(0f));
            }

            // fseq：帧序号
            bundle.Add(new OscMessage("/tuio/2Dcur").Add("fseq").Add(frameID));

            try
            {
                transmitter.Send(bundle);
            }
            catch (Exception)
            {
                // 网络不可用时忽略，避免拖死采集线程
            }

            foreach (TuioCursor cursor in stale)
            {
                cursorList.Remove(cursor);
            }
        }

        public void Dispose()
        {
            transmitter.Dispose();
        }
    }
}
