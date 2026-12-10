#include "net.h"

#include <cstring>

#ifndef SD_BOTH
#define SD_BOTH 2
#endif

const char* kStartCommand = "{\"jsonrpc\":\"2.0\",\"method\":\"scan/startStreaming\",\"id\":1}\r\n";
const char* kStopCommand = "{\"jsonrpc\":\"2.0\",\"method\":\"scan/stopStreaming\",\"id\":1}\r\n";

static bool g_netReady = false;

bool NetInit(std::string& err) {
    if (g_netReady) return true;
    WSADATA wsa{};
    int r = WSAStartup(MAKEWORD(2, 2), &wsa);
    if (r != 0) { err = "WSAStartup 失败: " + std::to_string(r); return false; }
    g_netReady = true;
    return true;
}

void NetCleanup() {
    if (g_netReady) { WSACleanup(); g_netReady = false; }
}

static void appendString(std::vector<uint8_t>& b, const std::string& s) {
    b.insert(b.end(), s.begin(), s.end());
    size_t pad = 4 - (s.size() % 4);
    while (pad-- > 0) b.push_back(0);
}

static void appendInt32(std::vector<uint8_t>& b, int32_t v) {
    uint32_t net = htonl(static_cast<uint32_t>(v));
    uint8_t tmp[4];
    std::memcpy(tmp, &net, 4);
    b.insert(b.end(), tmp, tmp + 4);
}

static void appendFloat32(std::vector<uint8_t>& b, float v) {
    uint32_t raw = 0;
    std::memcpy(&raw, &v, 4);
    uint32_t net = htonl(raw);
    uint8_t tmp[4];
    std::memcpy(tmp, &net, 4);
    b.insert(b.end(), tmp, tmp + 4);
}

RadarClient::RadarClient(std::string ip, int port, FrameHandler onFrame, OnlineHandler onOnline)
    : m_ip(std::move(ip)), m_port(port), m_onFrame(std::move(onFrame)), m_onOnline(std::move(onOnline)) {}

RadarClient::~RadarClient() { stop(); }

void RadarClient::setOnline(bool v) {
    bool was = m_online.exchange(v);
    if (was != v && m_onOnline) m_onOnline(v);
}

bool RadarClient::start() {
    stop();
    m_sock = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (m_sock == INVALID_SOCKET) { setOnline(false); return false; }

    BOOL noDelay = TRUE;
    setsockopt(m_sock, IPPROTO_TCP, TCP_NODELAY, reinterpret_cast<const char*>(&noDelay), sizeof(noDelay));
    DWORD timeout = 3000;
    setsockopt(m_sock, SOL_SOCKET, SO_RCVTIMEO, reinterpret_cast<const char*>(&timeout), sizeof(timeout));

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(m_port));
    addr.sin_addr.s_addr = inet_addr(m_ip.c_str());
    if (::connect(m_sock, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) == SOCKET_ERROR) {
        stop();
        setOnline(false);
        return false;
    }

    std::string cmd = kStartCommand;
    ::send(m_sock, cmd.data(), static_cast<int>(cmd.size()), 0);

    m_running = true;
    m_thread = std::thread(&RadarClient::run, this);
    setOnline(true);
    return true;
}

void RadarClient::stop() {
    m_running = false;
    {
        std::lock_guard<std::mutex> lock(m_sendMutex);
        if (m_sock != INVALID_SOCKET) {
            std::string cmd = kStopCommand;
            ::send(m_sock, cmd.data(), static_cast<int>(cmd.size()), 0);
            ::shutdown(m_sock, SD_BOTH);
            ::closesocket(m_sock);
            m_sock = INVALID_SOCKET;
        }
    }
    if (m_thread.joinable()) {
        if (m_thread.get_id() == std::this_thread::get_id()) m_thread.detach();
        else m_thread.join();
    }
    setOnline(false);
}

bool RadarClient::readExact(void* dst, size_t len) {
    size_t off = 0;
    while (off < len && m_running) {
        int r = ::recv(m_sock, static_cast<char*>(dst) + off, static_cast<int>(len - off), 0);
        if (r <= 0) return false;
        off += static_cast<size_t>(r);
    }
    return off == len;
}

void RadarClient::run() {
    std::vector<uint8_t> frame(64 * 1024);
    while (m_running) {
        int32_t length = 0;
        if (!readExact(&length, 4)) break;
        if (length <= 0 || length > static_cast<int32_t>(frame.size())) break;
        if (!readExact(frame.data(), static_cast<size_t>(length))) break;
        if (m_onFrame) m_onFrame(std::vector<uint8_t>(frame.begin(), frame.begin() + length));
    }
    setOnline(false);
}

TuioServer::TuioServer(int port) {
    m_sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    BOOL broadcast = TRUE;
    if (m_sock != INVALID_SOCKET) {
        setsockopt(m_sock, SOL_SOCKET, SO_BROADCAST, reinterpret_cast<const char*>(&broadcast), sizeof(broadcast));
    }
    m_addr.sin_family = AF_INET;
    m_addr.sin_port = htons(static_cast<u_short>(port));
    m_addr.sin_addr.s_addr = INADDR_BROADCAST;
}

TuioServer::~TuioServer() {
    if (m_sock != INVALID_SOCKET) ::closesocket(m_sock);
}

void TuioServer::sendTouch(float nx, float ny) {
    if (m_sock == INVALID_SOCKET) return;
    ++m_frameId;

    std::vector<uint8_t> alive;
    appendString(alive, "/tuio/2Dcur");
    appendString(alive, ",s");
    if (!m_hasCursor) {
        m_sessionId++;
        m_hasCursor = true;
        m_x = nx;
        m_y = ny;
    }
    appendInt32(alive, m_sessionId);

    float vx = nx - m_x;
    float vy = ny - m_y;
    m_x = nx;
    m_y = ny;

    std::vector<uint8_t> set;
    appendString(set, "/tuio/2Dcur");
    appendString(set, ",siffff");
    appendInt32(set, m_sessionId);
    appendFloat32(set, nx);
    appendFloat32(set, ny);
    appendFloat32(set, vx);
    appendFloat32(set, vy);
    appendFloat32(set, 0.0f);

    std::vector<uint8_t> fseq;
    appendString(fseq, "/tuio/2Dcur");
    appendString(fseq, ",i");
    appendInt32(fseq, m_frameId);

    std::vector<uint8_t> bundle;
    appendString(bundle, "#bundle");
    uint8_t tag[8] = {0, 0, 0, 0, 0, 0, 0, 1};
    bundle.insert(bundle.end(), tag, tag + 8);
    for (const std::vector<uint8_t>* msg : {&alive, &set, &fseq}) {
        appendInt32(bundle, static_cast<int32_t>(msg->size()));
        bundle.insert(bundle.end(), msg->begin(), msg->end());
    }
    ::sendto(m_sock, reinterpret_cast<const char*>(bundle.data()), static_cast<int>(bundle.size()), 0,
             reinterpret_cast<sockaddr*>(&m_addr), sizeof(m_addr));
}

UdpBroadcaster::UdpBroadcaster() {
    m_sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    BOOL broadcast = TRUE;
    if (m_sock != INVALID_SOCKET) {
        setsockopt(m_sock, SOL_SOCKET, SO_BROADCAST, reinterpret_cast<const char*>(&broadcast), sizeof(broadcast));
    }
}

UdpBroadcaster::~UdpBroadcaster() {
    if (m_sock != INVALID_SOCKET) ::closesocket(m_sock);
}

bool UdpBroadcaster::send(const std::vector<uint8_t>& payload, int port) {
    if (m_sock == INVALID_SOCKET || payload.empty()) return false;
    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(port));
    addr.sin_addr.s_addr = INADDR_BROADCAST;
    int r = ::sendto(m_sock, reinterpret_cast<const char*>(payload.data()), static_cast<int>(payload.size()), 0,
                     reinterpret_cast<sockaddr*>(&addr), sizeof(addr));
    return r != SOCKET_ERROR;
}

UdpReceiver::UdpReceiver(int port) : m_port(port) {}

UdpReceiver::~UdpReceiver() { stop(); }

bool UdpReceiver::start() {
    stop();
    m_sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (m_sock == INVALID_SOCKET) return false;
    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(m_port));
    addr.sin_addr.s_addr = INADDR_ANY;
    if (::bind(m_sock, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) == SOCKET_ERROR) {
        ::closesocket(m_sock);
        m_sock = INVALID_SOCKET;
        return false;
    }
    m_running = true;
    m_thread = std::thread(&UdpReceiver::run, this);
    return true;
}

void UdpReceiver::stop() {
    m_running = false;
    if (m_sock != INVALID_SOCKET) {
        ::shutdown(m_sock, SD_BOTH);
        ::closesocket(m_sock);
        m_sock = INVALID_SOCKET;
    }
    if (m_thread.joinable()) {
        if (m_thread.get_id() == std::this_thread::get_id()) m_thread.detach();
        else m_thread.join();
    }
}

void UdpReceiver::run() {
    std::vector<uint8_t> buf(65536);
    while (m_running && m_sock != INVALID_SOCKET) {
        int r = ::recv(m_sock, reinterpret_cast<char*>(buf.data()), static_cast<int>(buf.size()), 0);
        if (r == SOCKET_ERROR || r == 0) break;
    }
}

void SetMousePos(int x, int y) { ::SetCursorPos(x, y); }

void MouseClick(bool down) {
    ::mouse_event(down ? MOUSEEVENTF_LEFTDOWN : MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
}
