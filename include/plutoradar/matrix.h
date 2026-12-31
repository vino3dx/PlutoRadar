#pragma once

#include "plutoradar/common.h"

#include <map>
#include <string>

namespace plutoradar {

struct SaveData {
    Grid radar;
    int rows = 0;
    int cols = 0;
    std::vector<Point> exclude;
};

using MatrixMap = std::map<std::string, SaveData>;

bool LoadMatrices(const std::string& path, MatrixMap& matrices, std::string& err);
bool SaveMatrices(const std::string& path, const MatrixMap& matrices);

}  // namespace plutoradar
