-- v99 optional, non-destructive reporting migration.
-- The application continues using existing WorkspaceRecords JSON; no mandatory
-- schema migration, deletes or updates to projects, allocations or actuals.
-- Untouched generated implementation schedules are retained in each task's
-- pendingPlanAllocations on the first subsequent transactional workspace save.
CREATE OR ALTER VIEW dbo.vwProjectPlanAllocationState AS
SELECT r.WorkspaceId, r.RecordId AS TaskId,
 JSON_VALUE(r.Payload,'$.project') AS ProjectId,
 JSON_VALUE(r.Payload,'$.implementationPlanRowId') AS PlanRowId,
 JSON_VALUE(r.Payload,'$.title') AS Activity,
 JSON_VALUE(r.Payload,'$.planAllocationMode') AS AllocationMode,
 JSON_VALUE(r.Payload,'$.plannedStart') AS BaselineStart,
 JSON_VALUE(r.Payload,'$.plannedFinish') AS BaselineFinish,
 (SELECT COUNT(*) FROM OPENJSON(r.Payload,'$.allocations')) AS ConfirmedAllocations,
 (SELECT COUNT(*) FROM OPENJSON(r.Payload,'$.pendingPlanAllocations')) AS RetainedProposals
FROM dbo.WorkspaceRecords r
WHERE r.Kind='task' AND JSON_VALUE(r.Payload,'$.planAllocationMode')='review';
GO
