#pragma once

#include "common.h"

#include <atomic>
#include <functional>
#include <memory>
#include <mutex>
#include <string>
#include <thread>
#include <vector>

bool NetInit(std::string& err);
void NetCleanup();

extern const char* kStartCommand;
extern const char* kStopCommand;

class RadarClient {
public:
    using FrameHandler = std::function<void(const std::vector<uint8_t>&)>;
    using OnlineHandler = std::function<void(bool)>;

    RadarClient(std::string ip, int port, FrameHandler onFrame, OnlineHandler onOnline);
    ~RadarClient();

    bool start();
    void stop();
    bool online() const { return m_online.load(); }
    const std::string& ip() const { return m_ip; }
    int port() const { return m_port; }

private:
    void run();
    bool readExact(void* dst, size_t len);
    void setOnline(bool v);

    std::string m_ip;
    int m_port;
    FrameHandler m_onFrame;
    OnlineHandler m_onOnline;
    SOCKET m_sock = INVALID_SOCKET;
    std::thread m_thread;
    std::atomic<bool> m_running{false};
    std::atomic<bool> m_online{false};
    std::mutex m_sendMutex;
};

class TuioServer {
public:
    explicit TuioServer(int port = 3333);
    ~TuioServer();

    void sendTouch(float nx, float ny);

private:
    SOCKET m_sock = INVALID_SOCKET;
    sockaddr_in m_addr{};
    int m_frameId = 0;
    int m_sessionId = 0;
    bool m_hasCursor = false;
    float m_x = 0.0f;
    float m_y = 0.0f;
};

class UdpBroadcaster {
public:
    UdpBroadcaster();
    ~UdpBroadcaster();
    bool send(const std::vector<uint8_t>& payload, int port);

private:
    SOCKET m_sock = INVALID_SOCKET;
};

class UdpReceiver {
public:
    explicit UdpReceiver(int port);
    ~UdpReceiver();
    bool start();
    void stop();

private:
    void run();
    SOCKET m_sock = INVALID_SOCKET;
    int m_port = 0;
    std::thread m_thread;
    std::atomic<bool> m_running{false};
};

void SetMousePos(int x, int y);
void MouseClick(bool down);
