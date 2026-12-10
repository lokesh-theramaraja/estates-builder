# Integration Catalogue

| Consumer | Provider | Mechanism | Purpose |
|---|---|---|---|
| Production Scheduling | Item Master | SQL join/service call | Retrieve active item and revision |
| Shop Floor Execution | Inventory Control | RPG service program | Reserve and issue components |
| Quality Inspection | Shop Floor Execution | DB2 tables and data queue | Inspect completed operations |
| Shipping | Inventory and Quality | SQL transaction | Verify hold status and available quantity |
| All applications | Shared audit tables | DB2 trigger/procedure | Record user, timestamp, and operation |
