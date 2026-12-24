using System.Text.Json.Nodes;
namespace MyProjectManagement;
public static class Timesheets {
 public static bool AllRole(string role)=>role is "Project manager" or "CTO" or "CEO";
 public static bool Default(string role,string flag)=>flag is "viewOwnTimesheets" or "exportTimesheets"||flag=="viewAllTimesheets"&&AllRole(role);
 public static bool All(Policy p)=>p.Owner||AllRole(p.Role)&&p.Flag("viewAllTimesheets");
 public static bool View(Policy p)=>p.Active&&(p.Flag("viewOwnTimesheets")||All(p));
 static JsonObject Pick(JsonObject row,params string[] keys){var result=new JsonObject();foreach(var key in keys)if(row[key] is {} value)result[key]=value.DeepClone();return result;}
 public static JsonArray Rows(Snapshot s,Policy p){var rows=new JsonArray();if(!View(p))return rows;bool all=All(p);
  foreach(var task in s.Records.Where(x=>x.Key.StartsWith("task:")).Select(x=>x.Value))foreach(var a in J.A(task,"allocations").Where(a=>(all||J.S(a,"assignee")==p.Actor)&&Amc.Hours(a,true)>0)){
   var project=s.Records.GetValueOrDefault("project:"+J.S(task,"project"));decimal hours=Amc.Hours(a,true);rows.Add(new JsonObject{["t"]=Pick(task,"id","project","title","activityId","typeId","module","assignee"),["a"]=Pick(a,"id","assignee","date","actualWorkDate","actualHours","actualStartTime","actualEndTime","actualBreakMinutes","deliveredUnits","completionRemarks","chargeType","billableToClient","typeId","subject","status","workMode","actualWorkMode","actualActivityId","actualActivityName","plannedHours","plannedStartTime","plannedEndTime","plannedBreakMinutes","instructions"),["p"]=project is null?new JsonObject():Pick(project,"id","code","name","stageType"),["date"]=J.S(a,"actualWorkDate")==""?J.S(a,"date"):J.S(a,"actualWorkDate"),["employee"]=J.S(a,"assignee"),["hours"]=hours,["deduct"]=J.S(a,"chargeType")=="Client"&&J.B(a,"billableToClient",true)?hours:0});
  }return rows;
 }
 public static JsonArray Report(Snapshot s,Policy p,JsonObject args){J.Require(View(p),"Timesheet access permission required");if(J.B(args,"export"))J.Require(p.Flag("exportTimesheets"),"Timesheet Excel export permission required");var from=J.Day(J.S(args,"from"));var to=J.Day(J.S(args,"to"));J.Require(from<=to,"From date must be on or before To date",400);string employee=J.S(args,"employee");J.Require(All(p)||employee is "" or "all"||employee==p.Actor,"Only your own timesheet is accessible");return new JsonArray(Rows(s,p).OfType<JsonObject>().Where(r=>J.Day(J.S(r,"date"))>=from&&J.Day(J.S(r,"date"))<=to&&(employee is "" or "all"||J.S(r,"employee")==employee)).Select(r=>(JsonNode)r.DeepClone()).ToArray());}
}
