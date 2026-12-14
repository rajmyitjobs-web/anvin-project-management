using System.Text.Json.Nodes;
namespace MyProjectManagement;
// A flexible planned activity keeps its baseline; performed work is selected per employee allocation.
public static class GeneralActivity {
 static bool General(string text)=>text.Trim().Equals("General",StringComparison.OrdinalIgnoreCase);
 public static bool Is(JsonObject settings,string id,string title=""){var master=J.A(settings,"activityMaster").FirstOrDefault(m=>J.S(m,"id")==id);return master is null?General(title):General(J.S(master,"name"))||General(J.S(master,"code"));}
 public static string Instructions(JsonObject task,JsonObject? allocation)=>J.S(allocation,"instructions").Trim() is {Length:>0} notes?notes:J.S(task,"notes").Trim();
 public static string CalendarText(JsonObject settings,JsonObject task,JsonObject allocation)=>Is(settings,J.S(task,"activityId"),J.S(task,"title"))?Instructions(task,allocation):J.S(allocation,"subject")==""?J.S(task,"title"):J.S(allocation,"subject");
 public static void Task(Snapshot state,JsonObject task,JsonObject? old){if(!Is(state.Settings,J.S(task,"activityId"),J.S(task,"title")))return;
  if(!J.A(task,"allocations").Any()&&(old is null||new[]{"notes","activityId","title"}.Any(k=>!JsonNode.DeepEquals(task[k],old[k]))))J.Require(J.S(task,"notes").Trim()!="","Instructions are required for General activity",400);
  if(!J.A(task,"allocations").Any())J.Require(new[]{"actualStart","actualFinish"}.All(k=>J.S(task,k)==J.S(old,k)),"Allocate daily work and select the actual activity performed; General cannot record actuals",400);
  J.Require(J.A(task,"sessions").Count()==J.A(old,"sessions").Count()&&J.A(task,"sessions").All(session=>J.A(old,"sessions").Any(prior=>JsonNode.DeepEquals(prior,session))),"Choose the performed activity in daily actual updates; General cannot record actual sessions",400);
 }
 public static void Allocation(Snapshot state,JsonObject task,JsonObject row,JsonObject? old){
  bool general=Is(state.Settings,J.S(task,"activityId"),J.S(task,"title"));
  bool planChanged=old is null||new[]{"instructions","assignee","date","plannedHours","plannedStartTime","plannedEndTime"}.Any(k=>!JsonNode.DeepEquals(row[k],old[k]));
  if(general&&planChanged)J.Require(Instructions(task,row)!="","Instructions are required for General activity",400);
  string id=J.S(row,"actualActivityId");bool identityChanged=!JsonNode.DeepEquals(row["actualActivityId"],old?["actualActivityId"])||!JsonNode.DeepEquals(row["actualActivityName"],old?["actualActivityName"]);
  if(!general){J.Require(!identityChanged,"Performed activity selection applies only to General activity",400);return;}
  bool changed=old is null||new[]{"actualHours","actualWorkDate","actualStartTime","actualEndTime","actualBreakMinutes","status","completionRemarks","actualSavedAt","actualHistory","deliveredUnits","countsAsAmcVisit","actualActivityId","actualActivityName"}.Any(k=>!JsonNode.DeepEquals(row[k],old[k]));
  bool reporting=Workforce.HasActual(row)||J.S(row,"actualSavedAt")!=""||J.S(row,"actualWorkDate")!=""||J.S(row,"status")!="Planned"||identityChanged;
  if(!changed||!reporting)return;
  var master=J.A(state.Settings,"activityMaster").FirstOrDefault(m=>J.S(m,"id")==id&&ActivityTypes.Id(m)==ActivityTypes.Id(task)&&!Is(state.Settings,J.S(m,"id"),J.S(m,"name")));
  J.Require(master is not null&&(J.B(master,"active",true)||old is not null&&id==J.S(old,"actualActivityId")&&Workforce.HasActual(old)),"Select the actual activity performed. General cannot be used for actual updates",400);
  row["actualActivityName"]=old is not null&&id==J.S(old,"actualActivityId")&&J.S(old,"actualActivityName")!=""?J.S(old,"actualActivityName"):J.S(master,"name");
 }
}
