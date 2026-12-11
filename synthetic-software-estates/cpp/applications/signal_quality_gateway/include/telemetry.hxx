#pragma once
#include "domain.hh"
#include <string>
#include <vector>

namespace northstar::signal {
Observation normalize_observation(const Observation&);
std::vector<std::string> validate_observation(const Observation&);
}
