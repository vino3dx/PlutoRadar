#pragma once

#include "plutoradar/common.h"

#include <string>
#include <vector>

namespace plutoradar {

struct XmlNode {
    std::string name;
    std::string text;
    std::vector<XmlNode> children;

    const XmlNode* find(const std::string& childName) const;
    std::string childText(const std::string& childName,
                          const std::string& fallback = std::string()) const;
};

struct Rect {
    int x = 0;
    int y = 0;
    int w = 0;
    int h = 0;
};

namespace RunModeKind {
constexpr int Broadcast = 1;
constexpr int TouchForward = 2;
constexpr int DebugOnly = 3;
}  // namespace RunModeKind

namespace RadarProtocol {
constexpr int Litra = 1;
constexpr int Sdkeli = 2;
}  // namespace RadarProtocol

struct Config {
    int mode = RunModeKind::TouchForward;
    int minPoint = 3;
    int port = 8088;
};

struct RadarSetting {
    int id = 0;
    int mode = RadarProtocol::Sdkeli;
    std::string ip = "192.168.1.100";
    std::string port = "2112";
    std::string name;
    int angle = 0;
    int flipX = 0;
    int flipY = 0;
    Rect rect;

    int portNumber() const { return ToInt(port, 2112); }
    bool flipXBool() const { return flipX != 0; }
    bool flipYBool() const { return flipY != 0; }
};

inline std::string RadarKey(const RadarSetting& r) { return r.ip + ":" + r.port; }

bool ParseXml(const std::string& utf8, XmlNode& root, std::string& err);

bool LoadConfig(const std::string& path, Config& config,
                std::vector<RadarSetting>& radars, std::string& err);
bool SaveConfig(const std::string& path, const Config& config,
                const std::vector<RadarSetting>& radars);

}  // namespace plutoradar
