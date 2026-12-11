#pragma once
#include <cstdint>
#include <string>

namespace northstar::signal {
enum class RouteState { candidate, approved, held, published };
struct Observation {
    std::string site_id;
    std::uint64_t interval_epoch;
    double packet_loss;
    double p95_latency_ms;
    double available_capacity_mbps;
};
struct RoutePlan {
    std::string plan_id;
    std::string site_id;
    RouteState state;
    double reserved_capacity_mbps;
    std::string reason;
    std::uint64_t version;
};
struct QualityPolicy {
    double max_packet_loss;
    double max_latency_ms;
    double min_capacity_mbps;
    double reservation_fraction;
};
}
