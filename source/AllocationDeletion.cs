using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;
namespace MyProjectManagement;
public static class AllocationDeletion {
 public static void Delete(Snapshot s,Policy policy,JsonObject body){
  J.Require(s.Revision==(long)J.N(body,"expectedRevision",-1),"Allocations changed. Refresh before deleting",409);
  string tid=J.S(body,"taskId"),aid=J.S(body,"allocationId");var task=s.Records.GetValueOrDefault("task:"+tid);J.Require(task is not null,"Activity not found",404);string pid=J.S(task,"project");J.Require(policy.Active&&policy.ProjectScope(pid)&&policy.Can("assignTasks",pid)&&policy.Can("rescheduleAllocations",pid),"Allocation and rescheduling permissions required");
  var row=J.A(task,"allocations").FirstOrDefault(a=>J.S(a,"id")==aid);J.Require(row is not null,"Allocation no longer exists. Refresh the page",404);
  string reason=J.S(body,"reason").Trim();J.Require(reason.Length is >0 and <=1000,"Enter a deletion reason (maximum 1000 characters)",400);
  if(J.S(row,"amcVisitId")!=""){
   J.Require(J.B(body,"confirmWholeAmcVisit"),"Confirm cancellation of the whole AMC visit and all its employees",400);
   string[] visit=J.S(row,"amcVisitId").Split('/');J.Require(visit.Length==4&&int.TryParse(visit[3],out _),"Open AMC Schedule to review this legacy visit",400);
   AmcSchedule.Delete(s,policy,new JsonObject{["expectedRevision"]=s.Revision,["projectId"]=pid,["contractId"]=visit[1],["cycleStart"]=visit[2],["visitIndex"]=int.Parse(visit[3]),["reason"]=reason});return;
  }
  J.Require(!AmcSchedule.Updated(task!,row!),"Activity, actual or billing updates are recorded. This allocation cannot be deleted",400);
  var before=J.Clone(task!);AllocationLifecycle.Record(task!,row!,policy.Actor,DateTimeOffset.UtcNow.ToString("O"),reason);task!["allocations"]=new JsonArray(J.A(task,"allocations").Where(a=>J.S(a,"id")!=aid).Select(a=>(JsonNode)a.DeepClone()).ToArray());
  // Keep the project-plan baseline. A zero-effort completion-only task cannot exist without allocations.
  if(!J.A(task,"allocations").Any()&&J.N(task,"plannedSessions")==0&&J.B(row,"completionOnly"))s.Records.Remove("task:"+tid);
  string id=Guid.NewGuid().ToString();s.Records["activity:"+id]=new JsonObject{["id"]=id,["who"]=policy.Actor,["project"]=pid,["at"]=DateTimeOffset.UtcNow.ToString("O"),["action"]="allocation-delete",["text"]="deleted pending daily allocation: "+J.S(task,"title")+" — "+reason,["reason"]=reason,["allocationId"]=aid,["beforeTask"]=before};Workforce.SyncCalendar(s);
 }
 public static void Map(WebApplication app,Func<HttpContext,Db,Task<AppUser>> current){app.MapPost("/api/allocations/delete",async(HttpContext ctx,Db db)=>{var u=await current(ctx,db);var body=(await JsonNode.ParseAsync(ctx.Request.Body))?.AsObject()??new JsonObject();await using var c=await db.Open();await using var tx=(SqlTransaction)await c.BeginTransactionAsync();var before=await db.Load(u.Workspace,c,tx);var after=before.Copy();Delete(after,new Policy(after,u),body);await db.Save(before,after,c,tx);await tx.CommitAsync();return Results.Json(new{revision=after.Revision});}).RequireAuthorization();}
}
