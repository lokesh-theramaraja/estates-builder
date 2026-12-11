from libc.math cimport isfinite
from forecast_types cimport ForecastPoint

cdef double bounded_blend(double previous, double incoming, double alpha) except *:
    if not isfinite(previous) or not isfinite(incoming) or not isfinite(alpha):
        raise ValueError("blend inputs must be finite")
    if previous < 0 or incoming < 0 or alpha < 0 or alpha > 1:
        raise ValueError("blend input outside permitted range")
    return previous * (1.0 - alpha) + incoming * alpha

cdef int validate_point(ForecastPoint* point) except -1:
    if point.interval_epoch <= 0:
        return 1
    if not isfinite(point.observed_demand) or point.observed_demand < 0:
        return 2
    if not isfinite(point.predicted_demand) or point.predicted_demand < 0:
        return 3
    if point.confidence_low < 0 or point.confidence_high < point.confidence_low:
        return 4
    return 0

cpdef tuple demand_capacity(double baseline, double trend, double seasonal,
                            double confidence, double available):
    cdef double predicted
    cdef double reserve
    if not isfinite(baseline) or not isfinite(trend) or not isfinite(seasonal):
        raise ValueError("forecast features must be finite")
    if baseline < 0 or available < 0 or confidence < 0 or confidence > 1:
        raise ValueError("forecast input outside permitted range")
    predicted = baseline * (1.0 + trend) * seasonal
    if predicted < 0:
        predicted = 0
    reserve = predicted * (1.0 + (1.0 - confidence))
    if reserve > available:
        return (predicted, available, "CAPACITY_SHORTFALL")
    return (predicted, reserve, "CAPACITY_AVAILABLE")
