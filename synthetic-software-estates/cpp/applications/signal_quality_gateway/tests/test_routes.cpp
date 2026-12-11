#include "route_policy.hpp"
#include "telemetry.hxx"
#include <cassert>

int main() {
    using namespace northstar::signal;
    const QualityPolicy policy{0.02, 80.0, 100.0, 0.25};
    const Observation observation{" site-17 ", 1700000000, 0.005, 42.0, 800.0};

    const auto candidate = evaluate(observation, policy);
    assert(candidate.has_value());
    assert(candidate->site_id == "SITE-17");
    assert(candidate->reserved_capacity_mbps == 200.0);
    assert(!can_publish(*candidate, candidate->version));

    const auto approved = approve_plan(*candidate, candidate->version);
    assert(approved.has_value());
    assert(can_publish(*approved, approved->version));
    assert(!approve_plan(*candidate, candidate->version + 1).has_value());

    const Observation duplicate{"SITE-17", 1700000000, 0.005, 42.0, 800.0};
    const auto replayed = replay({observation, duplicate}, policy);
    assert(replayed.size() == 1);
    return 0;
}
