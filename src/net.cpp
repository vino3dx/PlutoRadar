#include "plutoradar/net.h"

#include <chrono>
#include <cstring>

#ifndef SD_BOTH
#define SD_BOTH 2
#endif

namespace plutoradar {

const char* kStartCommand = "{\"jsonrpc\":\"2.0\",\"method\":\"scan/startStreaming\",\"id\":1}\r\n";
const char* kStopCommand  = "{\"jsonrpc\":\"2.0\",\"method\":\"scan/stopStreaming\",\"id\":1}\r\n";

static bool g_netReady = false;

bool NetInit(std::string& err) {
    if (g_netReady) return true;
    WSADATA wsa{};
    int r = ::WSAStartup(MAKEWORD(2, 2), &wsa);
    if (r != 0) {
        err = "WSAStartup 失败: " + std::to_string(r);
        return false;
    }
    g_netReady = true;
    return true;
}

void NetCleanup() {
    if (g_netReady) {
        ::WSACleanup();
        g_netReady = false;
    }
}

static void appendOscString(std::vector<uint8_t>& b, const std::string& s) {
    b.insert(b.end(), s.begin(), s.end());
    size_t pad = 4 - (s.size() % 4);
    while (pad-- > 0) b.push_back(0);
}

static void appendBigInt32(std::vector<uint8_t>& b, int32_t v) {
    uint32_t net = htonl(static_cast<uint32_t>(v));
    uint8_t tmp[4];
    std::memcpy(tmp, &net, 4);
    b.insert(b.end(), tmp, tmp + 4);
}

static void appendBigUInt64(std::vector<uint8_t>& b, uint64_t v) {
    for (int shift = 56; shift >= 0; shift -= 8) {
        b.push_back(static_cast<uint8_t>((v >> shift) & 0xFF));
    }
}

static void appendBigFloat32(std::vector<uint8_t>& b, float v) {
    uint32_t raw = 0;
    std::memcpy(&raw, &v, 4);
    uint32_t net = htonl(raw);
    uint8_t tmp[4];
    std::memcpy(tmp, &net, 4);
    b.insert(b.end(), tmp, tmp + 4);
}

static bool connectSocketWithTimeout(SOCKET sock, const sockaddr_in& addr, int timeoutMs,
                                     const std::atomic<bool>* runningFlag) {
    u_long nonBlocking = 1;
    if (::ioctlsocket(sock, FIONBIO, &nonBlocking) != 0) return false;

    int rc = ::connect(sock, reinterpret_cast<const sockaddr*>(&addr), sizeof(addr));
    bool connected = false;
    if (rc == 0) {
        connected = true;
    } else if (::WSAGetLastError() == WSAEWOULDBLOCK) {
        int remaining = std::max(50, timeoutMs);
        while (remaining > 0) {
            if (runningFlag && !runningFlag->load()) break;
            int slice = std::min(remaining, 100);
            fd_set wfds, efds;
            FD_ZERO(&wfds);
            FD_ZERO(&efds);
            FD_SET(sock, &wfds);
            FD_SET(sock, &efds);
            timeval tv{};
            tv.tv_sec = slice / 1000;
            tv.tv_usec = (slice % 1000) * 1000;
            int sel = ::select(0, nullptr, &wfds, &efds, &tv);
            if (sel > 0) {
                int soErr = 0;
                int errLen = sizeof(soErr);
                ::getsockopt(sock, SOL_SOCKET, SO_ERROR, reinterpret_cast<char*>(&soErr), &errLen);
                connected = (soErr == 0 && FD_ISSET(sock, &wfds));
                break;
            }
            if (sel < 0) break;
            remaining -= slice;
        }
    }

    u_long blocking = 0;
    ::ioctlsocket(sock, FIONBIO, &blocking);
    return connected;
}

// ==================== RadarClient ====================

RadarClient::RadarClient(std::string ip, int port, int protocolId,
                         DataHandler onData, OnlineHandler onOnline,
                         SimTickHandler onSimTick)
    : m_ip(std::move(ip)),
      m_port(port),
      m_protocolId(protocolId),
      m_onData(std::move(onData)),
      m_onOnline(std::move(onOnline)),
      m_onSimTick(std::move(onSimTick)) {}

RadarClient::~RadarClient() { stop(); }

void RadarClient::setOnline(bool v, bool connectFailed) {
    bool was = m_online.exchange(v);
    if ((was != v || connectFailed) && m_onOnline) {
        m_onOnline(v, connectFailed);
    }
}

void RadarClient::startAsync(int connectTimeoutMs) {
    stop();
    m_running = true;
    TransportKind tk = GetProtocolSpec(m_protocolId).transport;
    if (tk == TransportKind::Simulator) {
        m_thread = std::thread(&RadarClient::runSimulator, this);
    } else if (tk == TransportKind::Udp) {
        m_thread = std::thread(&RadarClient::runUdp, this);
    } else {
        m_thread = std::thread(&RadarClient::runTcp, this, connectTimeoutMs);
    }
}

void RadarClient::stop() {
    m_running = false;
    {
        std::lock_guard<std::mutex> lock(m_sockMutex);
        if (m_sock != INVALID_SOCKET) {
            if (m_online.load() && GetProtocolSpec(m_protocolId).transport == TransportKind::Tcp) {
                std::vector<uint8_t> stopCmd = BuildStopCommand(m_protocolId);
                if (!stopCmd.empty()) {
                    ::send(m_sock, reinterpret_cast<const char*>(stopCmd.data()),
                           static_cast<int>(stopCmd.size()), 0);
                }
            }
            ::shutdown(m_sock, SD_BOTH);
            ::closesocket(m_sock);
            m_sock = INVALID_SOCKET;
        }
    }
    if (m_thread.joinable()) {
        if (m_thread.get_id() == std::this_thread::get_id()) m_thread.detach();
        else m_thread.join();
    }
    m_online.store(false);
}

bool RadarClient::connectWithTimeout(SOCKET sock, const sockaddr_in& addr, int timeoutMs) {
    return connectSocketWithTimeout(sock, addr, timeoutMs, &m_running);
}

void RadarClient::runTcp(int connectTimeoutMs) {
    SOCKET sock = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (sock == INVALID_SOCKET) {
        m_running = false;
        setOnline(false, true);
        return;
    }

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(m_port));
    if (::inet_pton(AF_INET, m_ip.c_str(), &addr.sin_addr) != 1) {
        ::closesocket(sock);
        m_running = false;
        setOnline(false, true);
        return;
    }

    {
        std::lock_guard<std::mutex> lock(m_sockMutex);
        m_sock = sock;
    }

    if (!connectWithTimeout(sock, addr, connectTimeoutMs)) {
        std::lock_guard<std::mutex> lock(m_sockMutex);
        if (m_sock != INVALID_SOCKET) {
            ::closesocket(m_sock);
            m_sock = INVALID_SOCKET;
        }
        bool stoppedManually = !m_running.load();
        m_running = false;
        if (!stoppedManually) setOnline(false, true);
        return;
    }

    BOOL noDelay = TRUE;
    ::setsockopt(sock, IPPROTO_TCP, TCP_NODELAY,
                 reinterpret_cast<const char*>(&noDelay), sizeof(noDelay));
    DWORD timeout = 3000;
    ::setsockopt(sock, SOL_SOCKET, SO_RCVTIMEO,
                 reinterpret_cast<const char*>(&timeout), sizeof(timeout));

    std::vector<uint8_t> startCmd = BuildStartCommand(m_protocolId);
    if (!startCmd.empty()) {
        int sent = ::send(sock, reinterpret_cast<const char*>(startCmd.data()),
                          static_cast<int>(startCmd.size()), 0);
        if (sent == SOCKET_ERROR) {
            std::lock_guard<std::mutex> lock(m_sockMutex);
            if (m_sock != INVALID_SOCKET) {
                ::closesocket(m_sock);
                m_sock = INVALID_SOCKET;
            }
            m_running = false;
            setOnline(false, true);
            return;
        }
    }

    setOnline(true, false);

    std::vector<uint8_t> buf(16 * 1024);
    while (m_running.load()) {
        SOCKET s = INVALID_SOCKET;
        {
            std::lock_guard<std::mutex> lock(m_sockMutex);
            s = m_sock;
        }
        if (s == INVALID_SOCKET) break;
        int r = ::recv(s, reinterpret_cast<char*>(buf.data()), static_cast<int>(buf.size()), 0);
        if (r > 0) {
            if (m_onData) m_onData(buf.data(), static_cast<size_t>(r), false);
        } else {
            int err = ::WSAGetLastError();
            if (r == SOCKET_ERROR && err == WSAETIMEDOUT && m_running.load()) {
                continue;  // 允许低频设备短暂无包而不误断连
            }
            break;
        }
    }

    {
        std::lock_guard<std::mutex> lock(m_sockMutex);
        if (m_sock != INVALID_SOCKET) {
            ::shutdown(m_sock, SD_BOTH);
            ::closesocket(m_sock);
            m_sock = INVALID_SOCKET;
        }
    }
    bool wasRunning = m_running.exchange(false);
    if (wasRunning) {
        setOnline(false, false);
    } else {
        m_online.store(false);
    }
}

void RadarClient::runUdp() {
    SOCKET sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (sock == INVALID_SOCKET) {
        m_running = false;
        setOnline(false, true);
        return;
    }

    BOOL reuse = TRUE;
    ::setsockopt(sock, SOL_SOCKET, SO_REUSEADDR, reinterpret_cast<const char*>(&reuse), sizeof(reuse));
    BOOL broadcast = TRUE;
    ::setsockopt(sock, SOL_SOCKET, SO_BROADCAST,
                 reinterpret_cast<const char*>(&broadcast), sizeof(broadcast));
    DWORD timeout = 500;
    ::setsockopt(sock, SOL_SOCKET, SO_RCVTIMEO,
                 reinterpret_cast<const char*>(&timeout), sizeof(timeout));

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(m_port));
    addr.sin_addr.s_addr = INADDR_ANY;

    if (::bind(sock, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) == SOCKET_ERROR) {
        ::closesocket(sock);
        m_running = false;
        setOnline(false, true);
        return;
    }

    {
        std::lock_guard<std::mutex> lock(m_sockMutex);
        m_sock = sock;
    }
    setOnline(true, false);

    std::vector<uint8_t> buf(65536);
    while (m_running.load()) {
        SOCKET s = INVALID_SOCKET;
        {
            std::lock_guard<std::mutex> lock(m_sockMutex);
            s = m_sock;
        }
        if (s == INVALID_SOCKET) break;
        sockaddr_in from{};
        int fromLen = sizeof(from);
        int r = ::recvfrom(s, reinterpret_cast<char*>(buf.data()), static_cast<int>(buf.size()), 0,
                           reinterpret_cast<sockaddr*>(&from), &fromLen);
        if (r > 0) {
            if (m_onData) m_onData(buf.data(), static_cast<size_t>(r), true);
        } else if (r == SOCKET_ERROR && ::WSAGetLastError() == WSAETIMEDOUT) {
            continue;
        } else {
            break;
        }
    }

    {
        std::lock_guard<std::mutex> lock(m_sockMutex);
        if (m_sock != INVALID_SOCKET) {
            ::closesocket(m_sock);
            m_sock = INVALID_SOCKET;
        }
    }
    bool wasRunning = m_running.exchange(false);
    if (wasRunning) setOnline(false, false);
    else m_online.store(false);
}

void RadarClient::runSimulator() {
    setOnline(true, false);
    auto t0 = std::chrono::steady_clock::now();
    while (m_running.load()) {
        auto now = std::chrono::steady_clock::now();
        double elapsed = std::chrono::duration<double>(now - t0).count();
        if (m_onSimTick) m_onSimTick(elapsed);
        std::this_thread::sleep_for(std::chrono::milliseconds(33));
    }
    m_online.store(false);
}

// ==================== OSC 1.0 ====================

OscMessage::OscMessage(std::string address) : m_address(std::move(address)) {}

OscMessage& OscMessage::addInt(int32_t value) {
    m_tags.push_back('i');
    appendBigInt32(m_payload, value);
    return *this;
}

OscMessage& OscMessage::addFloat(float value) {
    m_tags.push_back('f');
    appendBigFloat32(m_payload, value);
    return *this;
}

OscMessage& OscMessage::addString(const std::string& value) {
    m_tags.push_back('s');
    appendOscString(m_payload, value);
    return *this;
}

OscMessage& OscMessage::addBlob(const std::vector<uint8_t>& blob) {
    m_tags.push_back('b');
    appendBigInt32(m_payload, static_cast<int32_t>(blob.size()));
    m_payload.insert(m_payload.end(), blob.begin(), blob.end());
    size_t pad = 4 - (blob.size() % 4);
    if (pad < 4) {
        while (pad-- > 0) m_payload.push_back(0);
    }
    return *this;
}

std::vector<uint8_t> OscMessage::toBytes() const {
    std::vector<uint8_t> out;
    appendOscString(out, m_address);
    appendOscString(out, m_tags);
    out.insert(out.end(), m_payload.begin(), m_payload.end());
    return out;
}

OscBundle::OscBundle(uint64_t timeTag) : m_timeTag(timeTag) {}

OscBundle& OscBundle::add(const OscMessage& message) {
    m_messages.push_back(message.toBytes());
    return *this;
}

std::vector<uint8_t> OscBundle::toBytes() const {
    std::vector<uint8_t> out;
    appendOscString(out, "#bundle");
    appendBigUInt64(out, m_timeTag);
    for (const auto& body : m_messages) {
        appendBigInt32(out, static_cast<int32_t>(body.size()));
        out.insert(out.end(), body.begin(), body.end());
    }
    return out;
}

// ==================== TUIO 1.1 / 2Dcur ====================

TuioServer::TuioServer(const std::string& host, int port) {
    m_sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (m_sock != INVALID_SOCKET) {
        BOOL broadcast = TRUE;
        ::setsockopt(m_sock, SOL_SOCKET, SO_BROADCAST,
                     reinterpret_cast<const char*>(&broadcast), sizeof(broadcast));
    }
    m_addr.sin_family = AF_INET;
    m_addr.sin_port = htons(static_cast<u_short>(port));
    if (host == "255.255.255.255") {
        m_addr.sin_addr.s_addr = INADDR_BROADCAST;
    } else if (::inet_pton(AF_INET, host.c_str(), &m_addr.sin_addr) != 1) {
        m_addr.sin_addr.s_addr = INADDR_BROADCAST;
    }
}

TuioServer::~TuioServer() {
    if (m_sock != INVALID_SOCKET) {
        ::closesocket(m_sock);
        m_sock = INVALID_SOCKET;
    }
}

void TuioServer::initFrame() {
    for (TuioCursor& c : m_cursors) c.alive = false;
}

TuioCursor& TuioServer::addCursor(float x, float y) {
    TuioCursor c;
    c.sessionId = ++m_sessionId;
    c.x = x;
    c.y = y;
    c.vx = 0.0f;
    c.vy = 0.0f;
    c.alive = true;
    m_cursors.push_back(c);
    return m_cursors.back();
}

void TuioServer::updateCursor(size_t index, float x, float y) {
    if (index >= m_cursors.size()) return;
    TuioCursor& c = m_cursors[index];
    c.vx = x - c.x;
    c.vy = y - c.y;
    c.x = x;
    c.y = y;
    c.alive = true;
}

void TuioServer::removeCursor(size_t index) {
    if (index < m_cursors.size()) {
        m_cursors.erase(m_cursors.begin() + static_cast<ptrdiff_t>(index));
    }
}

void TuioServer::clear() { m_cursors.clear(); }

std::vector<uint8_t> TuioServer::commitFrameBytes() {
    ++m_frameId;
    OscBundle bundle(1);

    OscMessage alive("/tuio/2Dcur");
    alive.addString("alive");
    for (const TuioCursor& c : m_cursors) {
        if (c.alive) alive.addInt(c.sessionId);
    }
    bundle.add(alive);

    for (const TuioCursor& c : m_cursors) {
        if (!c.alive) continue;
        OscMessage set("/tuio/2Dcur");
        set.addString("set")
            .addInt(c.sessionId)
            .addFloat(c.x)
            .addFloat(c.y)
            .addFloat(c.vx)
            .addFloat(c.vy)
            .addFloat(0.0f);
        bundle.add(set);
    }

    OscMessage fseq("/tuio/2Dcur");
    fseq.addString("fseq").addInt(m_frameId);
    bundle.add(fseq);

    m_cursors.erase(
        std::remove_if(m_cursors.begin(), m_cursors.end(),
                       [](const TuioCursor& c) { return !c.alive; }),
        m_cursors.end());

    return bundle.toBytes();
}

bool TuioServer::commitFrame() {
    std::vector<uint8_t> data = commitFrameBytes();
    if (m_sock == INVALID_SOCKET || data.empty()) return false;
    int r = ::sendto(m_sock, reinterpret_cast<const char*>(data.data()),
                     static_cast<int>(data.size()), 0,
                     reinterpret_cast<sockaddr*>(&m_addr), sizeof(m_addr));
    return r != SOCKET_ERROR;
}

// ==================== UDP / TCP Helpers ====================

UdpBroadcaster::UdpBroadcaster() {
    m_sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (m_sock != INVALID_SOCKET) {
        BOOL broadcast = TRUE;
        ::setsockopt(m_sock, SOL_SOCKET, SO_BROADCAST,
                     reinterpret_cast<const char*>(&broadcast), sizeof(broadcast));
    }
}

UdpBroadcaster::~UdpBroadcaster() {
    if (m_sock != INVALID_SOCKET) ::closesocket(m_sock);
}

bool UdpBroadcaster::send(const std::vector<uint8_t>& payload, int port) {
    return sendTo("255.255.255.255", port, payload);
}

bool UdpBroadcaster::sendTo(const std::string& ip, int port, const std::vector<uint8_t>& payload) {
    if (m_sock == INVALID_SOCKET || payload.empty()) return false;
    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(port));
    if (ip == "255.255.255.255") {
        addr.sin_addr.s_addr = INADDR_BROADCAST;
    } else if (::inet_pton(AF_INET, ip.c_str(), &addr.sin_addr) != 1) {
        return false;
    }
    int r = ::sendto(m_sock, reinterpret_cast<const char*>(payload.data()),
                     static_cast<int>(payload.size()), 0,
                     reinterpret_cast<sockaddr*>(&addr), sizeof(addr));
    return r != SOCKET_ERROR;
}

UdpReceiver::UdpReceiver(int port) : m_port(port) {}

UdpReceiver::~UdpReceiver() { stop(); }

bool UdpReceiver::start() {
    stop();
    m_sock = ::socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (m_sock == INVALID_SOCKET) return false;
    BOOL broadcast = TRUE;
    ::setsockopt(m_sock, SOL_SOCKET, SO_BROADCAST,
                 reinterpret_cast<const char*>(&broadcast), sizeof(broadcast));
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
    while (m_running.load() && m_sock != INVALID_SOCKET) {
        int r = ::recv(m_sock, reinterpret_cast<char*>(buf.data()), static_cast<int>(buf.size()), 0);
        if (r == SOCKET_ERROR || r == 0) break;
    }
}

bool UdpSendMessage(const std::string& ip, int port, const std::vector<uint8_t>& payload) {
    UdpBroadcaster sender;
    return sender.sendTo(ip, port, payload);
}

bool TcpSendMessage(const std::string& ip, int port, const std::string& message, int timeoutMs) {
    SOCKET sock = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (sock == INVALID_SOCKET) return false;
    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(static_cast<u_short>(port));
    if (::inet_pton(AF_INET, ip.c_str(), &addr.sin_addr) != 1) {
        ::closesocket(sock);
        return false;
    }
    bool ok = false;
    if (connectSocketWithTimeout(sock, addr, timeoutMs, nullptr)) {
        int sent = ::send(sock, message.data(), static_cast<int>(message.size()), 0);
        ok = (sent == static_cast<int>(message.size()));
    }
    ::closesocket(sock);
    return ok;
}

}  // namespace plutoradar
