from libc.stdint cimport int64_t

cdef struct ForecastPoint:
    int64_t interval_epoch
    double observed_demand
    double predicted_demand
    double confidence_low
    double confidence_high
