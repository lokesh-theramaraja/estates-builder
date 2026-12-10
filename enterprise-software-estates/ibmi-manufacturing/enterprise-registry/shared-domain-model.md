# Shared Manufacturing Domain Model

## Item

Every material and finished good is identified by `ITEM_ID` and a plant-specific revision.

## Inventory

Inventory is owned at item, warehouse, location, lot, and status granularity. Reservations and issue transactions must remain balanced.

## Work Order

Work orders progress `PLANNED -> RELEASED -> IN_PROCESS -> COMPLETE -> CLOSED`. Only released orders can consume components.

## Quality

Inspections result in `PENDING`, `ACCEPTED`, or `REJECTED`. Rejected lots are placed on hold and cannot ship.

## Shipment

A shipment cannot contain rejected inventory or quantities exceeding the confirmed available balance.
