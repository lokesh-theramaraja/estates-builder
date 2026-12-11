#include "telemetry.hxx"
#include <algorithm>
#include <cctype>
#include <cmath>

namespace northstar::signal {
Observation normalize_observation(const Observation& input) {
    Observation normalized = input;
    const auto first = normalized.site_id.find_first_not_of(" \t\r\n");
    if (first == std::string::npos) {
        normalized.site_id.clear();
        return normalized;
    }
    const auto last = normalized.site_id.find_last_not_of(" \t\r\n");
    normalized.site_id = normalized.site_id.substr(first, last - first + 1);
    std::transform(normalized.site_id.begin(), normalized.site_id.end(),
                   normalized.site_id.begin(), [](unsigned char ch) {
                       return static_cast<char>(std::toupper(ch));
                   });
    return normalized;
}

std::vector<std::string> validate_observation(const Observation& input) {
    const Observation observation = normalize_observation(input);
    std::vector<std::string> errors;
    if (observation.site_id.empty()) errors.emplace_back("SITE_REQUIRED");
    if (observation.interval_epoch == 0) errors.emplace_back("INTERVAL_REQUIRED");
    if (!std::isfinite(observation.packet_loss) || observation.packet_loss < 0 || observation.packet_loss > 1)
        errors.emplace_back("PACKET_LOSS_OUT_OF_RANGE");
    if (!std::isfinite(observation.p95_latency_ms) || observation.p95_latency_ms < 0)
        errors.emplace_back("LATENCY_INVALID");
    if (!std::isfinite(observation.available_capacity_mbps) || observation.available_capacity_mbps < 0)
        errors.emplace_back("CAPACITY_INVALID");
    return errors;
}
}
