# Deployment and operations

- Build the C++20 route library and run telemetry normalization, policy-boundary, stale-version, and replay checks before packaging.
- Deploy policy revisions with the service release; compare candidate route outputs against the approved threshold set before enabling publication.
- Monitor malformed observation counts, held plans, replay duplicates, and route publication delay; retain the interval and policy revision for investigation.
