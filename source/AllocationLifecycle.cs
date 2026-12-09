using System.Text.Json.Nodes;
namespace MyProjectManagement;
// Retain project-plan baselines without reviving cancelled employee work.
public static class AllocationLifecycle {
 public static bool BaselineAssigned(JsonObject task,string employee)=>!ProjectPlanLifecycle.Reviewed(task)&&J.S(task,"assignee")==employee&&!J.A(task,"allocationCancellations").Any(c=>J.S(c,"assignee")==employee);
 public static bool Contributes(JsonObject task,string employee)=>BaselineAssigned(task,employee)||J.A(task,"allocations").Any(a=>J.S(a,"assignee")==employee);
 public static void Record(JsonObject task,JsonObject row,string by,string at,string reason){string id=J.S(row,"id");if(J.A(task,"allocationCancellations").Any(c=>J.S(c,"allocationId")==id))return;(task["allocationCancellations"]??=new JsonArray()).AsArray().Add(new JsonObject{["allocationId"]=id,["assignee"]=J.S(row,"assignee"),["date"]=J.S(row,"date"),["by"]=by,["at"]=at,["reason"]=reason});}
 public static void Validate(JsonObject task,JsonObject? old){J.Require(JsonNode.DeepEquals(task["allocationCancellations"],old?["allocationCancellations"]),"Allocation cancellation history is protected; refresh shared records",409);var removed=J.A(old,"allocationCancellations").Select(c=>J.S(c,"allocationId")).ToHashSet();J.Require(!J.A(task,"allocations").Any(a=>removed.Contains(J.S(a,"id"))),"This allocation was cancelled. Refresh and create a new allocation if work is required",409);}
 // v88/v86 cancellation audits already contain authoritative before-images. Recover only
 // proven missing rows; no guesses from empty tasks, and no database writes on reads.
 public static void Recover(Snapshot s){foreach(var audit in s.Records.Where(x=>x.Key.StartsWith("activity:")).Select(x=>x.Value).OrderBy(a=>J.S(a,"at")).ThenBy(a=>J.S(a,"id"))){
  string action=J.S(audit,"action");if(action=="allocation-delete"&&audit["beforeTask"] is JsonObject task)RecoverTask(s,audit,task,a=>J.S(a,"id")==J.S(audit,"allocationId"));
  else if(action=="amc-schedule-delete")foreach(var taskBefore in J.A(audit,"beforeTasks"))RecoverTask(s,audit,taskBefore,a=>J.S(a,"amcVisitId")==J.S(audit,"visitId"));
 }}
 static void RecoverTask(Snapshot s,JsonObject audit,JsonObject before,Func<JsonObject,bool> selected){if(!s.Records.TryGetValue("task:"+J.S(before,"id"),out var current)||J.S(current,"project")!=J.S(before,"project")||J.S(audit,"project")!=J.S(before,"project"))return;var active=J.A(current,"allocations").Select(a=>J.S(a,"id")).ToHashSet();foreach(var removed in J.A(before,"allocations").Where(a=>selected(a)&&!active.Contains(J.S(a,"id"))))Record(current,removed,J.S(audit,"who"),J.S(audit,"at"),J.S(audit,"reason"));}
}
