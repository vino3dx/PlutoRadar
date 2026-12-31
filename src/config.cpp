#include "plutoradar/config.h"

#include <fstream>
#include <sstream>

namespace plutoradar {

const XmlNode* XmlNode::find(const std::string& childName) const {
    for (const XmlNode& c : children) {
        if (c.name == childName) return &c;
    }
    return nullptr;
}

std::string XmlNode::childText(const std::string& childName, const std::string& fallback) const {
    const XmlNode* n = find(childName);
    return n ? n->text : fallback;
}

static void skipSpace(const std::string& s, size_t& p) {
    while (p < s.size() && (s[p] == ' ' || s[p] == '\t' || s[p] == '\r' || s[p] == '\n')) ++p;
}

static std::string xmlUnescape(const std::string& s) {
    std::string out;
    out.reserve(s.size());
    for (size_t i = 0; i < s.size(); ++i) {
        if (s[i] == '&') {
            if (s.compare(i, 5, "&amp;") == 0) { out.push_back('&'); i += 4; continue; }
            if (s.compare(i, 4, "&lt;") == 0) { out.push_back('<'); i += 3; continue; }
            if (s.compare(i, 4, "&gt;") == 0) { out.push_back('>'); i += 3; continue; }
            if (s.compare(i, 6, "&quot;") == 0) { out.push_back('"'); i += 5; continue; }
            if (s.compare(i, 6, "&apos;") == 0) { out.push_back('\''); i += 5; continue; }
        }
        out.push_back(s[i]);
    }
    return out;
}

static bool parseElement(const std::string& s, size_t& p, XmlNode& out, std::string& err) {
    skipSpace(s, p);
    if (p >= s.size() || s[p] != '<') {
        err = "expected '<' at byte " + std::to_string(p);
        return false;
    }
    if (s.compare(p, 4, "<!--") == 0) {
        size_t e = s.find("-->", p + 4);
        if (e == std::string::npos) { err = "unterminated comment"; return false; }
        p = e + 3;
        return parseElement(s, p, out, err);
    }
    if (s.compare(p, 2, "<?") == 0) {
        size_t e = s.find("?>", p + 2);
        if (e == std::string::npos) { err = "unterminated declaration"; return false; }
        p = e + 2;
        return parseElement(s, p, out, err);
    }
    ++p;
    size_t nameStart = p;
    while (p < s.size() && s[p] != '>' && s[p] != '/' &&
           s[p] != ' ' && s[p] != '\t' && s[p] != '\r' && s[p] != '\n') {
        ++p;
    }
    out.name = s.substr(nameStart, p - nameStart);
    if (out.name.empty()) { err = "empty element name"; return false; }

    while (p < s.size() && s[p] != '>') ++p;
    if (p >= s.size()) { err = "unterminated start tag " + out.name; return false; }
    if (p > nameStart && s[p - 1] == '/') { ++p; return true; }
    ++p;

    while (p < s.size()) {
        if (s.compare(p, 2, "</") == 0) {
            size_t e = s.find('>', p + 2);
            if (e == std::string::npos) { err = "unterminated end tag"; return false; }
            p = e + 1;
            return true;
        }
        if (s.compare(p, 4, "<!--") == 0) {
            size_t e = s.find("-->", p + 4);
            if (e == std::string::npos) { err = "unterminated comment"; return false; }
            p = e + 3;
            continue;
        }
        if (s[p] == '<') {
            XmlNode child;
            if (!parseElement(s, p, child, err)) return false;
            out.children.push_back(std::move(child));
        } else {
            size_t e = s.find('<', p);
            if (e == std::string::npos) e = s.size();
            out.text += xmlUnescape(s.substr(p, e - p));
            p = e;
        }
    }
    err = "unterminated element " + out.name;
    return false;
}

bool ParseXml(const std::string& utf8, XmlNode& root, std::string& err) {
    size_t p = 0;
    if (utf8.size() >= 3 &&
        static_cast<unsigned char>(utf8[0]) == 0xEF &&
        static_cast<unsigned char>(utf8[1]) == 0xBB &&
        static_cast<unsigned char>(utf8[2]) == 0xBF) {
        p = 3;
    }
    return parseElement(utf8, p, root, err);
}

static std::string readAll(const std::string& path) {
    std::ifstream f(path, std::ios::binary);
    if (!f) return std::string();
    std::ostringstream ss;
    ss << f.rdbuf();
    return ss.str();
}

bool LoadConfig(const std::string& path, Config& config,
                std::vector<RadarSetting>& radars, std::string& err) {
    radars.clear();
    std::string raw = readAll(path);
    if (raw.empty()) { err = "文件不存在或为空"; return false; }

    XmlNode root;
    if (!ParseXml(raw, root, err)) return false;

    if (const XmlNode* n = root.find("运行参数")) {
        config.mode = ToInt(n->childText("模式"), RunModeKind::TouchForward);
        config.minPoint = ToInt(n->childText("最小点"), 3);
        config.port = ToInt(n->childText("广播端口"), 8088);
    }

    const XmlNode* list = root.find("雷达列表");
    if (!list) return true;
    for (const XmlNode& item : list->children) {
        if (item.name != "设置") continue;
        RadarSetting r;
        r.id = ToInt(item.childText("ID"), static_cast<int>(radars.size()));
        r.mode = ToInt(item.childText("模式"), RadarProtocol::Sdkeli);
        r.ip = Trim(item.childText("IP", r.ip));
        r.port = Trim(item.childText("端口", r.port));
        r.name = item.childText("名称");
        r.angle = ToInt(item.childText("旋转角度"));
        r.flipX = ToInt(item.childText("水平翻转"));
        r.flipY = ToInt(item.childText("上下翻转"));
        if (const XmlNode* rc = item.find("交互区域")) {
            r.rect.x = ToInt(rc->childText("起点X"));
            r.rect.y = ToInt(rc->childText("起点Y"));
            r.rect.w = ToInt(rc->childText("宽"));
            r.rect.h = ToInt(rc->childText("高"));
        }
        radars.push_back(r);
    }
    return true;
}

static std::string xmlEscape(const std::string& s) {
    std::string out;
    out.reserve(s.size());
    for (char c : s) {
        switch (c) {
        case '&': out += "&amp;"; break;
        case '<': out += "&lt;"; break;
        case '>': out += "&gt;"; break;
        case '"': out += "&quot;"; break;
        case '\'': out += "&apos;"; break;
        default: out.push_back(c); break;
        }
    }
    return out;
}

bool SaveConfig(const std::string& path, const Config& config,
                const std::vector<RadarSetting>& radars) {
    std::string s;
    s += "\xEF\xBB\xBF";
    s += "<雷达引擎 xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns=\"技术支持：18080806780\">\r\n";
    s += "  <运行参数>\r\n";
    s += "    <模式>" + std::to_string(config.mode) + "</模式>\r\n";
    s += "    <最小点>" + std::to_string(config.minPoint) + "</最小点>\r\n";
    s += "    <广播端口>" + std::to_string(config.port) + "</广播端口>\r\n";
    s += "  </运行参数>\r\n";
    s += "  <雷达列表>\r\n";
    for (const RadarSetting& r : radars) {
        s += "    <设置>\r\n";
        s += "      <ID>" + std::to_string(r.id) + "</ID>\r\n";
        s += "      <模式>" + std::to_string(r.mode) + "</模式>\r\n";
        s += "      <IP>" + xmlEscape(r.ip) + "</IP>\r\n";
        s += "      <端口>" + xmlEscape(r.port) + "</端口>\r\n";
        s += "      <名称>" + xmlEscape(r.name) + "</名称>\r\n";
        s += "      <旋转角度>" + std::to_string(r.angle) + "</旋转角度>\r\n";
        s += "      <水平翻转>" + std::to_string(r.flipX) + "</水平翻转>\r\n";
        s += "      <上下翻转>" + std::to_string(r.flipY) + "</上下翻转>\r\n";
        s += "      <交互区域>\r\n";
        s += "        <起点X>" + std::to_string(r.rect.x) + "</起点X>\r\n";
        s += "        <起点Y>" + std::to_string(r.rect.y) + "</起点Y>\r\n";
        s += "        <宽>" + std::to_string(r.rect.w) + "</宽>\r\n";
        s += "        <高>" + std::to_string(r.rect.h) + "</高>\r\n";
        s += "      </交互区域>\r\n";
        s += "    </设置>\r\n";
    }
    s += "  </雷达列表>\r\n";
    s += "</雷达引擎>\r\n";

    std::ofstream f(path, std::ios::binary | std::ios::trunc);
    if (!f) return false;
    f.write(s.data(), static_cast<std::streamsize>(s.size()));
    return f.good();
}

}  // namespace plutoradar
