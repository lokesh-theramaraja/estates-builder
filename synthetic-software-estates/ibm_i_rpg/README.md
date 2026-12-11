# Northstar Precision Manufacturing - IBM i RPG Platform

## Overview

Northstar Precision Manufacturing is a fictional manufacturer of industrial sensors, control assemblies, and replacement parts across three plants. Plant Operations owns production and shop-floor execution; Supply Chain owns inventory and logistics; Engineering owns item and revision data; Quality Assurance owns inspection and disposition. IBM i Operations manages DB2 for i, RPG objects, batch jobs, and 5250 access.

## Technology

- RPGLE and SQLRPGLE
- RPG/36-compatible fixed-format source
- DB2 for i
- IBM i `*PGM` and `*SRVPGM` objects, job queues, and service programs
- 5250 and data queue integration patterns

## Application Registry

| ID | Application | Owner | Architecture | Deployment |
|---|---|---|---|---|
| APP-101 | Item Master | Product Engineering | Legacy 5250 layered program | IBM i `*PGM` and `*SRVPGM` |
| APP-102 | Inventory Control | Warehouse Operations | Layered inventory transaction system | IBM i job and 5250 application |
| APP-103 | Production Scheduling | Manufacturing Planning | Planning module with SQL batch jobs | IBM i batch and interactive objects |
| APP-104 | Shop Floor Execution | Plant Operations | Transaction-oriented shop-floor system | IBM i 5250 and data queue |
| APP-105 | Quality Inspection | Quality Assurance | Workflow-oriented inspection module | IBM i interactive and batch objects |
| APP-106 | Shipping and Logistics | Logistics | Shipment transaction system | IBM i 5250 and carrier interface |
| APP-718 | Manufacturing Work Order Fulfillment | Manufacturing | IBM i RPGLE, Db2 for i, SQLRPGLE, data queues, CL deployment | [`applications/manufacturing_work_order_fulfillment/`](./applications/manufacturing_work_order_fulfillment/) |

## Shared Manufacturing Domain

- **Item:** Materials and finished goods use `ITEM_ID` and a plant-specific revision.
- **Inventory:** Balances are tracked by item, warehouse, location, lot, and status. Reservation and issue transactions must balance.
- **Work order:** Lifecycle is `PLANNED -> RELEASED -> IN_PROCESS -> COMPLETE -> CLOSED`. Only released orders consume components.
- **Quality:** Inspection disposition is `PENDING`, `ACCEPTED`, or `REJECTED`; rejected lots are held from shipment.
- **Shipment:** Shipped quantities cannot exceed confirmed available stock and rejected inventory cannot ship.

## Integrations

| Consumer | Provider | Mechanism | Purpose |
|---|---|---|---|
| Production Scheduling | Item Master | SQL join/service program | Retrieve active item and revision |
| Shop Floor Execution | Inventory Control | RPG service program | Reserve and issue components |
| Quality Inspection | Shop Floor Execution | DB2 tables and data queue | Inspect completed operations |
| Quality Inspection | Inventory Control | DB2 status update | Place rejected lots on hold |
| Shipping and Logistics | Inventory Control | SQL transaction | Verify availability and hold status |
| Shipping and Logistics | Quality Inspection | DB2 disposition lookup | Confirm lot release |
| All applications | Shared audit records | DB2 procedure/trigger pattern | Record user, timestamp, and operation |

## Application Relationships

```mermaid
flowchart LR
  ITEM[APP-101 Item Master]
  INV[APP-102 Inventory Control]
  PLAN[APP-103 Production Scheduling]
  FLOOR[APP-104 Shop Floor]
  QA[APP-105 Quality Inspection]
  SHIP[APP-106 Shipping]
  DB[(DB2 for i)]
  ITEM --> DB
  INV --> DB
  PLAN --> DB
  FLOOR --> DB
  QA --> DB
  SHIP --> DB
  PLAN -->|item and revision| ITEM
  FLOOR -->|issue and reserve| INV
  QA -->|operation completion| FLOOR
  QA -->|quality hold| INV
  SHIP -->|availability and hold| INV
  SHIP -->|lot disposition| QA
```

## Structure

- `applications/item_master`: item and revision management
- `applications/inventory_control`: balance and lot controls
- `applications/production_scheduling`: work-order planning
- `applications/shop_floor`: operation reporting
- `applications/quality_inspection`: inspection disposition
- `applications/shipping_logistics`: shipment validation and records
- `tests/manufacturing-scenarios.txt`: representative quality scenarios

## Configuration

The per-application `deployment/build.txt` files show example IBM i compile and SQL commands. Review libraries, source-stream paths, release compatibility, authority, and deployment procedures before execution.

## Limitations

The source artefacts are representative examples and have not been compiled on IBM i. Some repository adapters, transactional DB2 updates, screen files, carrier integration, and operational security controls remain illustrative or unimplemented.

## Enterprise Context

**Business purpose:** Schedules and executes work orders with material reservations, operation reporting and lot traceability.

**Functional areas:** Order release and component allocation, Operation start/complete, Yield and scrap accounting, Lot trace and shipment readiness.

**Enterprise dependencies:** T-SQL warehouse allocation, SAP CPI supplier integration.
