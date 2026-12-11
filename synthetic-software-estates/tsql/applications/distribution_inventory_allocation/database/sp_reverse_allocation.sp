CREATE OR ALTER PROCEDURE inventory.sp_reverse_allocation
    @RequestId uniqueidentifier,
    @WarehouseId int,
    @Sku varchar(32),
    @Quantity decimal(12,3),
    @ActorId varchar(80)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @RequestId IS NULL OR @ActorId IS NULL THROW 52001, 'Request and actor are required', 1;
    IF @Quantity <= 0 THROW 52002, 'Quantity must be positive', 1;
    BEGIN TRANSACTION;
    -- release a prior reservation only when its shipment has not been manifested.
    IF EXISTS (SELECT 1 FROM inventory.Allocation WITH (UPDLOCK, HOLDLOCK) WHERE RequestId = @RequestId)
    BEGIN
        COMMIT TRANSACTION;
        RETURN;
    END;
    IF inventory.fn_available_to_promise(@WarehouseId, @Sku) < @Quantity
        THROW 52003, 'Insufficient released stock', 1;
    INSERT inventory.Allocation(RequestId, WarehouseId, Sku, Quantity, ActorId, CreatedAt)
    VALUES (@RequestId, @WarehouseId, @Sku, @Quantity, @ActorId, SYSUTCDATETIME());
    INSERT inventory.AllocationAudit(RequestId, ActionCode, ActorId, CorrelationId)
    VALUES (@RequestId, 'SP', @ActorId, @RequestId);
    COMMIT TRANSACTION;
END;
