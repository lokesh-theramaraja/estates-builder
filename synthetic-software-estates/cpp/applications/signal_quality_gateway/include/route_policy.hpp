#pragma once
#include "domain.hh"
#include <optional>
#include <string>
#include <vector>

namespace northstar::signal {
std::vector<std::string> validate_policy(const QualityPolicy&);
std::optional<RoutePlan> evaluate(const Observation&, const QualityPolicy&);
std::vector<RoutePlan> replay(const std::vector<Observation>&, const QualityPolicy&);
std::optional<RoutePlan> approve_plan(const RoutePlan&, std::uint64_t expected_version);
bool can_publish(const RoutePlan&, std::uint64_t expected_version);
}
