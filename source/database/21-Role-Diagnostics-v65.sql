/* READ ONLY. No data or schema changes. Use the owner-reviewed application merge
   for duplicate lead roles; this script never chooses roles or grants rights. */
USE [MyProjectManagement];
GO
DECLARE @WorkspaceId uniqueidentifier = NULL; -- optionally set your workspace ID
;WITH Roles AS (
 SELECT w.Id AS WorkspaceId,r.[key] AS RoleIndex,
 JSON_VALUE(r.value,'$.name') COLLATE Latin1_General_CI_AS AS RoleKey,
 JSON_VALUE(r.value,'$.code') COLLATE Latin1_General_CI_AS AS RoleCode,
 JSON_VALUE(r.value,'$.label') COLLATE Latin1_General_CI_AS AS RoleLabel,
 JSON_VALUE(r.value,'$.baseRole') AS BaseScope
 FROM dbo.Workspaces w CROSS APPLY OPENJSON(w.SettingsJson,'$.roleMaster') r
 WHERE @WorkspaceId IS NULL OR w.Id=@WorkspaceId
)
SELECT WorkspaceId,RoleIndex,RoleKey,RoleCode,RoleLabel,BaseScope,
 COUNT(*) OVER(PARTITION BY WorkspaceId,LOWER(LTRIM(RTRIM(RoleKey)))) AS DuplicateKeys,
 COUNT(*) OVER(PARTITION BY WorkspaceId,LOWER(LTRIM(RTRIM(RoleCode)))) AS DuplicateCodes,
 COUNT(*) OVER(PARTITION BY WorkspaceId,LOWER(LTRIM(RTRIM(RoleLabel)))) AS DuplicateLabels
FROM Roles ORDER BY WorkspaceId,RoleLabel,RoleKey;
SELECT m.WorkspaceId,JSON_VALUE(m.Payload,'$.role') COLLATE Latin1_General_BIN2 AS RoleKey,COUNT(*) AS Profiles
FROM dbo.TeamMembers m WHERE @WorkspaceId IS NULL OR m.WorkspaceId=@WorkspaceId
GROUP BY m.WorkspaceId,JSON_VALUE(m.Payload,'$.role') COLLATE Latin1_General_BIN2;
