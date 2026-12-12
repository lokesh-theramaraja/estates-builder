-- Inventory Reorder Planning: auditable workflow eligibility view
SELECT work_reference, status, updated_at
FROM workflow_work_item
WHERE work_reference IS NOT NULL
  AND status IN ('READY', 'REVIEW')
ORDER BY updated_at DESC;
