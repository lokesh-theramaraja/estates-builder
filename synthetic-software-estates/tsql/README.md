# T-SQL (SQL Server) Estate

A connected logistics and supply chain application estate for Northstar Meridian Holdings.

## Application Registry

| ID | Application | Domain | Technology | Repository |
|---|---|---|---|---|
| APP-722 | Distribution Inventory Allocation | Logistics and Supply Chain | SQL Server 2022, T-SQL, SQL Agent, row-versioned transactions, Azure Monitor | [`applications/distribution_inventory_allocation/`](./applications/distribution_inventory_allocation/) |

## Enterprise Context

**Business purpose:** Allocates available stock to confirmed demand while respecting lot quality, priority, safety stock and shipment cutoffs.

**Functional areas:** Inventory and reservation schema, ATP and priority allocation, Pick-wave generation, Shortage, reversal and audit.

**Enterprise dependencies:** RPG work order fulfillment, Python fleet forecasting.
