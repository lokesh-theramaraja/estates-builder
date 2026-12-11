#include "route_policy.hpp"
#include "telemetry.hxx"
#include <algorithm>
#include <set>
#include <utility>

namespace northstar::signal {
std::vector<RoutePlan> replay(const std::vector<Observation>& observations, const QualityPolicy& policy) {
    std::vector<Observation> ordered = observations;
    std::stable_sort(ordered.begin(), ordered.end(), [](const Observation& left, const Observation& right) {
        if (left.interval_epoch != right.interval_epoch) return left.interval_epoch < right.interval_epoch;
        return left.site_id < right.site_id;
    });
    std::set<std::pair<std::string, std::uint64_t>> seen;
    std::vector<RoutePlan> plans;
    for (const auto& observation : ordered) {
        const auto normalized = normalize_observation(observation);
        const auto key = std::make_pair(normalized.site_id, normalized.interval_epoch);
        if (!seen.insert(key).second) continue;
        auto plan = evaluate(normalized, policy);
        if (plan) plans.push_back(*plan);
    }
    return plans;
}
}
