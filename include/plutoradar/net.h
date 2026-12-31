#pragma once

#include "plutoradar/common.h"
#include "plutoradar/protocol.h"

#include <atomic>
#include <functional>
#include <mutex>
#include <string>
#include <thread>
#include <vector>

namespace plutoradar {

bool NetInit(std::string& err);
void NetCleanup();

extern const char* kStartCommand;
extern const char* kStopCommand;

// 多协议雷达客户端（支持 TCP 非阻塞流 / UDP 监听 / 内置模拟器）
class RadarClient {
public:
    using DataHandler = std::function<void(const uint8_t* data, size_t len, bool isDatagram)>;
    using SimTickHandler = std::function<void(double elapsedSec)>;
    using OnlineHandler = std::function<void(bool online, bool connectFailed)>;

    RadarClient(std::string ip, int port, int protocolId,
                DataHandler onData, OnlineHandler onOnline,
                SimTickHandler onSimTick = nullptr);
    ~RadarClient();

    RadarClient(const RadarClient&) = delete;
    RadarClient& operator=(const RadarClient&) = delete;

    void startAsync(int connectTimeoutMs = 1000);
    void stop();

    bool online() const { return m_online.load(); }
    bool active() const { return m_running.load(); }
    const std::string& ip() const { return m_ip; }
    int port() const { return m_port; }
    int protocolId() const { return m_protocolId; }

private:
    void runTcp(int connectTimeoutMs);
    void runUdp();
    void runSimulator();
    bool connectWithTimeout(SOCKET sock, const sockaddr_in& addr, int timeoutMs);
    void setOnline(bool v, bool connectFailed);

    std::string m_ip;
    int m_port = 2112;
    int m_protocolId = RadarProtocol::Sdkeli;
    DataHandler m_onData;
    OnlineHandler m_onOnline;
    SimTickHandler m_onSimTick;
    SOCKET m_sock = INVALID_SOCKET;
    std::thread m_thread;
    std::atomic<bool> m_running{false};
    std::atomic<bool> m_online{false};
    std::mutex m_sockMutex;
};

// OSC 1.0 编码（支持 int32 / float32 / string / blob 以及 #bundle）
class OscMessage {
public:
    explicit OscMessage(std::string address);

    OscMessage& addInt(int32_t value);
    OscMessage& addFloat(float value);
    OscMessage& addString(const std::string& value);
    OscMessage& addBlob(const std::vector<uint8_t>& blob);

    std::vector<uint8_t> toBytes() const;

private:
    std::string m_address;
    std::string m_tags = ",";
    std::vector<uint8_t> m_payload;
};

class OscBundle {
public:
    explicit OscBundle(uint64_t timeTag = 1);

    OscBundle& add(const OscMessage& message);
    std::vector<uint8_t> toBytes() const;

private:
    uint64_t m_timeTag = 1;
    std::vector<std::vector<uint8_t>> m_messages;
};

struct TuioCursor {
    int32_t sessionId = 0;
    float x = 0.0f;
    float y = 0.0f;
    float vx = 0.0f;
    float vy = 0.0f;
    bool alive = true;
};

// TUIO 1.1 / 2Dcur 服务端（UDP 广播默认 255.255.255.255:3333）
class TuioServer {
public:
    explicit TuioServer(const std::string& host = "255.255.255.255", int port = 3333);
    ~TuioServer();

    TuioServer(const TuioServer&) = delete;
    TuioServer& operator=(const TuioServer&) = delete;

    void initFrame();
    TuioCursor& addCursor(float x, float y);
    void updateCursor(size_t index, float x, float y);
    void removeCursor(size_t index);
    void clear();

    std::vector<uint8_t> commitFrameBytes();
    bool commitFrame();

    const std::vector<TuioCursor>& cursors() const { return m_cursors; }
    int32_t frameId() const { return m_frameId; }
    int32_t sessionId() const { return m_sessionId; }

private:
    SOCKET m_sock = INVALID_SOCKET;
    sockaddr_in m_addr{};
    std::vector<TuioCursor> m_cursors;
    int32_t m_frameId = 0;
    int32_t m_sessionId = 0;
};

class UdpBroadcaster {
public:
    UdpBroadcaster();
    ~UdpBroadcaster();

    UdpBroadcaster(const UdpBroadcaster&) = delete;
    UdpBroadcaster& operator=(const UdpBroadcaster&) = delete;

    bool send(const std::vector<uint8_t>& payload, int port);
    bool sendTo(const std::string& ip, int port, const std::vector<uint8_t>& payload);

private:
    SOCKET m_sock = INVALID_SOCKET;
};

class UdpReceiver {
public:
    explicit UdpReceiver(int port);
    ~UdpReceiver();

    UdpReceiver(const UdpReceiver&) = delete;
    UdpReceiver& operator=(const UdpReceiver&) = delete;

    bool start();
    void stop();

private:
    void run();

    SOCKET m_sock = INVALID_SOCKET;
    int m_port = 0;
    std::thread m_thread;
    std::atomic<bool> m_running{false};
};

bool UdpSendMessage(const std::string& ip, int port, const std::vector<uint8_t>& payload);
bool TcpSendMessage(const std::string& ip, int port, const std::string& message,
                    int timeoutMs = 1000);

}  // namespace plutoradar
