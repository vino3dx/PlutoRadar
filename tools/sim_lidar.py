"""本地模拟雷达：按 RadarFrameParser 假设的帧格式发数据。

帧格式：4 字节小端帧长 + [4 字节点数 + N*(2 字节角度×0.01 + 2 字节距离 mm)]
用途：在没有真实硬件时验证画布、统计、标定与转发链路。
"""
import socket, struct, math, time

HOST = "127.0.0.1"
PORT = 2112
FPS = 12.0
ROOM = 225          # 房间半径 mm（画布 1 mm ≈ 1 px）
STEP = 0.5          # 房间轮廓角度分辨率（度）


def frame_from_points(pts):
    body = struct.pack("<i", len(pts))
    for angle, dist in pts:
        body += struct.pack("<HH", int(angle * 100) % 36000, max(0, min(65535, int(dist))))
    return struct.pack("<i", len(body)) + body


def build(t):
    pts = []

    # 1) 房间墙壁：一圈扫描点，带轻微不规则，模拟真实墙面反射
    a = 0.0
    while a < 360.0:
        rad = math.radians(a)
        d = ROOM + 5.0 * math.sin(rad * 3.0) + 2.0 * math.sin(rad * 11.0 + t * 0.3)
        pts.append((a, d))
        a += STEP

    # 2) 三个移动目标：各自一段连续角度上的点，形成一个小弧段
    for i in range(3):
        speed = 5.0 + i * 2.5                 # 度/秒，三个目标速度不同
        center = (55.0 + i * 110.0 + t * speed) % 360.0
        radius = 85.0 + i * 42.0 + 18.0 * math.sin(t * 0.8 + i)   # 径向轻微起伏
        span = 2.4                            # 目标张角（度）
        n = 9
        for k in range(n):
            off = -span / 2.0 + span * k / (n - 1.0)
            pts.append(((center + off) % 360.0, radius + 3.0 * math.sin(k * 1.1 + t)))
    return pts


def serve():
    srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    srv.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    srv.bind((HOST, PORT))
    srv.listen(4)
    print("listening", HOST, PORT, flush=True)
    while True:
        conn, addr = srv.accept()
        print("client", addr, flush=True)
        try:
            conn.settimeout(1.0)
            try:
                conn.recv(4096)          # 吃掉 scan/startStreaming 请求
            except Exception:
                pass
            start = time.time()
            while True:
                t = time.time() - start
                conn.sendall(frame_from_points(build(t)))
                time.sleep(1.0 / FPS)
        except Exception as e:
            print("client gone", e, flush=True)
        finally:
            conn.close()


serve()
