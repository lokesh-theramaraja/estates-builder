#include "route_policy.hpp"
#include "telemetry.hxx"
#include <string>

namespace northstar::signal {
std::optional<RoutePlan> evaluate(const Observation& input, const QualityPolicy& policy) {
    if (!validate_observation(input).empty() || !validate_policy(policy).empty()) return std::nullopt;
    const Observation observation = normalize_observation(input);
    RoutePlan plan{"route-" + observation.site_id + "-" + std::to_string(observation.interval_epoch),
                   observation.site_id, RouteState::candidate, 0.0, "QUALITY_PASS", 1};
    if (observation.packet_loss > policy.max_packet_loss) {
        plan.state = RouteState::held;
        plan.reason = "LOSS_THRESHOLD";
    } else if (observation.p95_latency_ms > policy.max_latency_ms) {
        plan.state = RouteState::held;
        plan.reason = "LATENCY_THRESHOLD";
    } else if (observation.available_capacity_mbps < policy.min_capacity_mbps) {
        plan.state = RouteState::held;
        plan.reason = "CAPACITY_FLOOR";
    } else {
        plan.reserved_capacity_mbps = observation.available_capacity_mbps * policy.reservation_fraction;
    }
    return plan;
}

std::optional<RoutePlan> approve_plan(const RoutePlan& plan, std::uint64_t expected_version) {
    if (plan.version != expected_version || plan.state != RouteState::candidate ||
        plan.reserved_capacity_mbps <= 0) return std::nullopt;
    RoutePlan approved = plan;
    approved.state = RouteState::approved;
    ++approved.version;
    return approved;
}

bool can_publish(const RoutePlan& plan, std::uint64_t expected_version) {
    return plan.version == expected_version && plan.state == RouteState::approved &&
           plan.reserved_capacity_mbps > 0 && !plan.plan_id.empty();
}
}
