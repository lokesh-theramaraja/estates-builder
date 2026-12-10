# APP-101 Item Master

Maintains active manufacturing items, revisions, units of measure, and plant eligibility.

## Technology

- RPGLE
- SQLRPGLE
- DB2 for i
- IBM i 5250 menu integration

## Business Rules

- Item IDs are unique across Northstar.
- Engineering revisions cannot be deleted once referenced.
- Obsoleted items cannot receive new inventory transactions.
- Each item has a stocking and purchasing unit of measure.
