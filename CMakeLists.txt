cmake_minimum_required(VERSION 3.16)
project(PlutoRadar VERSION 0.0.1 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

if(NOT WIN32)
    message(FATAL_ERROR "PlutoRadar currently targets Windows (Win32 API + Winsock2).")
endif()

add_library(plutoradar_core STATIC
    src/config.cpp
    src/matrix.cpp
    src/geometry.cpp
    src/protocol.cpp
    src/input.cpp
    src/net.cpp
    src/engine.cpp
)

target_include_directories(plutoradar_core PUBLIC
    "${CMAKE_CURRENT_SOURCE_DIR}/include"
)

target_compile_definitions(plutoradar_core PUBLIC
    UNICODE
    _UNICODE
    NOMINMAX
    WIN32_LEAN_AND_MEAN
    _WIN32_WINNT=0x0A00
)

if(MSVC)
    target_compile_options(plutoradar_core PUBLIC /utf-8 /W4 /WX /wd4100 /EHsc)
endif()

target_link_libraries(plutoradar_core PUBLIC ws2_32 user32 advapi32)

add_executable(RadarStudio WIN32
    src/main.cpp
    src/ui.cpp
    src/app.rc
    assets/app.manifest
)

target_link_libraries(RadarStudio PRIVATE
    plutoradar_core
    gdi32
    gdiplus
    dwmapi
    comctl32
    shell32
)

add_custom_command(TARGET RadarStudio POST_BUILD
    COMMAND ${CMAKE_COMMAND} -E copy_if_different
        "${CMAKE_CURRENT_SOURCE_DIR}/config/Config.xml"
        "$<TARGET_FILE_DIR:RadarStudio>/Config.xml"
    COMMAND ${CMAKE_COMMAND} -E copy_if_different
        "${CMAKE_CURRENT_SOURCE_DIR}/config/Matrix.mz"
        "$<TARGET_FILE_DIR:RadarStudio>/Matrix.mz"
)

include(CTest)
if(BUILD_TESTING)
    add_executable(plutoradar_tests tests/selftest.cpp)
    target_link_libraries(plutoradar_tests PRIVATE plutoradar_core)

    add_test(NAME plutoradar_unit_tests
        COMMAND plutoradar_tests
        WORKING_DIRECTORY "${CMAKE_CURRENT_SOURCE_DIR}/config"
    )
endif()
