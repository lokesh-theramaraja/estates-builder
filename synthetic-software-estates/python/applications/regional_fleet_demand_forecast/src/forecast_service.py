from dataclasses import dataclass
from math import isfinite
from statistics import fmean
from typing import Iterable, Mapping


@dataclass(frozen=True)
class DemandObservation:
    lane_id: str
    interval_epoch: int
    booked_load: float
    available_capacity: float


@dataclass(frozen=True)
class LaneForecast:
    lane_id: str
    baseline: float
    predicted_load: float
    confidence_low: float
    confidence_high: float
    capacity_reserve: float
    status: str


def validate_observation(observation: DemandObservation) -> list[str]:
    errors = []
    if not observation.lane_id.strip():
        errors.append("LANE_REQUIRED")
    if observation.interval_epoch <= 0:
        errors.append("INTERVAL_INVALID")
    if not isfinite(observation.booked_load) or observation.booked_load < 0:
        errors.append("BOOKED_LOAD_INVALID")
    if not isfinite(observation.available_capacity) or observation.available_capacity < 0:
        errors.append("CAPACITY_INVALID")
    return errors


def bounded_blend(previous: float, incoming: float, alpha: float) -> float:
    if not all(isfinite(value) for value in (previous, incoming, alpha)):
        raise ValueError("blend inputs must be finite")
    if previous < 0 or incoming < 0 or not 0 <= alpha <= 1:
        raise ValueError("blend input outside permitted range")
    return previous * (1 - alpha) + incoming * alpha


def forecast_lane(
    observations: Iterable[DemandObservation],
    trend: float,
    seasonal_factor: float,
    confidence: float,
) -> LaneForecast:
    series = sorted(observations, key=lambda item: item.interval_epoch)
    if not series:
        raise ValueError("at least one lane observation is required")
    errors = [error for item in series for error in validate_observation(item)]
    if errors:
        raise ValueError(",".join(errors))
    lane_ids = {item.lane_id.strip() for item in series}
    if len(lane_ids) != 1:
        raise ValueError("observations must belong to one lane")
    if not isfinite(trend) or trend < -1:
        raise ValueError("trend must be finite and greater than -1")
    if not isfinite(seasonal_factor) or seasonal_factor <= 0:
        raise ValueError("seasonal factor must be positive")
    if not isfinite(confidence) or not 0 < confidence <= 1:
        raise ValueError("confidence must be in (0, 1]")

    baseline = fmean(item.booked_load for item in series)
    predicted = max(0.0, baseline * (1 + trend) * seasonal_factor)
    margin = predicted * (1 - confidence)
    low = max(0.0, predicted - margin)
    high = predicted + margin
    reserve = predicted * (1 + (1 - confidence))
    capacity = min(item.available_capacity for item in series)
    return LaneForecast(
        lane_id=next(iter(lane_ids)),
        baseline=baseline,
        predicted_load=predicted,
        confidence_low=low,
        confidence_high=high,
        capacity_reserve=reserve,
        status="CAPACITY_SHORTFALL" if reserve > capacity else "CAPACITY_AVAILABLE",
    )


def forecast_network(
    observations: Iterable[DemandObservation],
    trends: Mapping[str, float],
    seasonal_factors: Mapping[str, float],
    confidence: float,
) -> list[LaneForecast]:
    by_lane: dict[str, list[DemandObservation]] = {}
    for observation in observations:
        by_lane.setdefault(observation.lane_id.strip(), []).append(observation)
    return [
        forecast_lane(
            series,
            trends.get(lane_id, 0.0),
            seasonal_factors.get(lane_id, 1.0),
            confidence,
        )
        for lane_id, series in sorted(by_lane.items())
    ]
