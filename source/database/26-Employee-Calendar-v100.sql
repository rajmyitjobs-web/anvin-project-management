-- v100 optional, non-destructive reporting view. No schema or data migration is
-- required: draft plans/client confirmations use existing project JSON payloads.
-- No records, company mappings, allocations, actuals or histories are modified.
CREATE OR ALTER VIEW dbo.vwEmployeeCalendarPlans AS
SELECT r.WorkspaceId,r.RecordId AS ProjectId,
 JSON_VALUE(r.Payload,'$.code') AS ProjectCode,
 c.CalendarEntryId,c.SourceType,c.ClientStatus,c.PlanDate,c.StartTime,c.FinishTime,
 c.ModuleName,c.ActivityId,c.Hours,c.StaffJson,c.LinksJson,
 (SELECT COUNT(*) FROM OPENJSON(c.LinksJson)) AS LinkedAllocations
FROM dbo.WorkspaceRecords r
CROSS APPLY OPENJSON(r.Payload,'$.employeeCalendarPlans') WITH (
 CalendarEntryId nvarchar(100) '$.id', SourceType nvarchar(20) '$.source',
 ClientStatus nvarchar(10) '$.clientStatus', PlanDate date '$.date',
 StartTime nvarchar(5) '$.start',FinishTime nvarchar(5) '$.end',
 ModuleName nvarchar(140) '$.module',ActivityId nvarchar(100) '$.activityId',
 Hours decimal(12,4) '$.hours',StaffJson nvarchar(max) '$.staff' AS JSON,
 LinksJson nvarchar(max) '$.links' AS JSON
) c
WHERE r.Kind='project';
GO
