import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from src.forecast_service import DemandObservation, bounded_blend, forecast_lane, validate_observation


class ForecastServiceTests(unittest.TestCase):
    def setUp(self):
        self.observations = [
            DemandObservation("LANE-12", 100, 80.0, 170.0),
            DemandObservation("LANE-12", 200, 120.0, 140.0),
        ]

    def test_forecast_applies_trend_seasonality_and_capacity_floor(self):
        result = forecast_lane(self.observations, trend=0.1, seasonal_factor=1.2, confidence=0.8)
        self.assertEqual(result.baseline, 100.0)
        self.assertAlmostEqual(result.predicted_load, 132.0)
        self.assertAlmostEqual(result.confidence_low, 105.6)
        self.assertAlmostEqual(result.confidence_high, 158.4)
        self.assertEqual(result.status, "CAPACITY_SHORTFALL")

    def test_invalid_observation_is_reported(self):
        invalid = DemandObservation("", 0, -1.0, 20.0)
        self.assertEqual(
            validate_observation(invalid),
            ["LANE_REQUIRED", "INTERVAL_INVALID", "BOOKED_LOAD_INVALID"],
        )

    def test_blend_rejects_out_of_range_weight(self):
        with self.assertRaises(ValueError):
            bounded_blend(10, 20, 1.5)


if __name__ == "__main__":
    unittest.main()
