#include "route_policy.hpp"
#include <cmath>

namespace northstar::signal {
std::vector<std::string> validate_policy(const QualityPolicy& policy) {
    std::vector<std::string> errors;
    if (!std::isfinite(policy.max_packet_loss) || policy.max_packet_loss < 0 || policy.max_packet_loss > 1)
        errors.emplace_back("MAX_LOSS_INVALID");
    if (!std::isfinite(policy.max_latency_ms) || policy.max_latency_ms <= 0)
        errors.emplace_back("MAX_LATENCY_INVALID");
    if (!std::isfinite(policy.min_capacity_mbps) || policy.min_capacity_mbps < 0)
        errors.emplace_back("MIN_CAPACITY_INVALID");
    if (!std::isfinite(policy.reservation_fraction) || policy.reservation_fraction <= 0 || policy.reservation_fraction > 1)
        errors.emplace_back("RESERVATION_FRACTION_INVALID");
    return errors;
}
}
