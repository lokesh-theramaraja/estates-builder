# Deployment and operations

- Build the Python service and Cython extension against the same numeric contract; run lane aggregation and capacity-boundary checks before release.
- Record the input interval range, trend and seasonal settings, and model version for every forecast run.
- Monitor missing lane intervals, capacity shortfalls, high override rates, and forecast-to-actual variance by service period.
