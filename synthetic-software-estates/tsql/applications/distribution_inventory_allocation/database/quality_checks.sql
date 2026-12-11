SELECT w.Code, l.Sku, SUM(l.OnHand) AS ReleasedOnHand,
       COUNT_BIG(*) AS LotCount, MIN(l.ReceivedAt) AS OldestLot
FROM inventory.InventoryLot AS l
JOIN inventory.Warehouse AS w ON w.WarehouseId = l.WarehouseId
WHERE l.QualityState = 'RELEASED'
GROUP BY w.Code, l.Sku
HAVING SUM(l.OnHand) < 100
ORDER BY w.Code, l.Sku;
