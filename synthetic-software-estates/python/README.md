# Python Estate

A connected logistics and supply chain application estate for Northstar Meridian Holdings.

## Application Registry

| ID | Application | Domain | Technology | Repository |
|---|---|---|---|---|
| APP-716 | Regional Fleet Demand Forecast | Logistics and Supply Chain | Python 3.12, FastAPI, pandas, Cython, PostgreSQL, Docker | [`applications/regional_fleet_demand_forecast/`](./applications/regional_fleet_demand_forecast/) |

## Enterprise Context

**Business purpose:** Forecasts vehicle and driver capacity by lane, shift and service promise while exposing uncertainty and overrides.

**Functional areas:** Demand and event ingestion, Feature and capacity preparation, Forecast and confidence estimation, Planner override and audit.

**Enterprise dependencies:** C++ signal quality gateway, T-SQL warehouse allocation.
