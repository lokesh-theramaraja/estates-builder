CREATE SCHEMA inventory AUTHORIZATION dbo;
CREATE TABLE inventory.Warehouse (
    WarehouseId int NOT NULL PRIMARY KEY,
    Code varchar(12) NOT NULL UNIQUE,
    TimeZoneId varchar(60) NOT NULL,
    Active bit NOT NULL DEFAULT (1)
);
CREATE TABLE inventory.InventoryLot (
    LotId bigint IDENTITY PRIMARY KEY,
    WarehouseId int NOT NULL REFERENCES inventory.Warehouse(WarehouseId),
    Sku varchar(32) NOT NULL,
    LotCode varchar(40) NOT NULL,
    OnHand decimal(12,3) NOT NULL CHECK (OnHand >= 0),
    QualityState varchar(12) NOT NULL CHECK (QualityState IN ('RELEASED','QUARANTINED','RECALLED')),
    ReceivedAt datetime2 NOT NULL,
    RowVersion rowversion NOT NULL,
    CONSTRAINT UQ_InventoryLot UNIQUE (WarehouseId, Sku, LotCode)
);
CREATE INDEX IX_Lot_Allocation ON inventory.InventoryLot(WarehouseId, Sku, QualityState, ReceivedAt) INCLUDE (OnHand);
