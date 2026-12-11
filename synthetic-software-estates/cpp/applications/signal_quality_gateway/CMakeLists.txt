cmake_minimum_required(VERSION 3.20)
project(signal_quality_gateway LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

add_library(signal_quality_gateway
    src/telemetry.cc
    src/policy.cpp
    src/route_engine.c++
    src/replay.cxx
)
target_include_directories(signal_quality_gateway PUBLIC include)

add_executable(test_routes tests/test_routes.cpp)
target_link_libraries(test_routes PRIVATE signal_quality_gateway)

enable_testing()
add_test(NAME route_policy COMMAND test_routes)
