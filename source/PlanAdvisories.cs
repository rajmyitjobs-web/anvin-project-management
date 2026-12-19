using System.Text.Json.Nodes;
namespace MyProjectManagement;

// These are informational only. Confirmed allocation/leave validation stays in ScheduleConflicts.
public static class PlanAdvisories {
 public static JsonArray Find(Snapshot s,Policy policy,string date,IEnumerable<string> employees,string exceptTask=""){
  var wanted=employees.ToHashSet();var warnings=new JsonArray();var seen=new HashSet<string>();
  foreach(var task in s.Records.Where(x=>x.Key.StartsWith("task:")).Select(x=>x.Value)){
   string tid=J.S(task,"id"),pid=J.S(task,"project");if(tid==exceptTask||!ProjectPlanLifecycle.Reviewed(task)||J.S(task,"status")=="Completed"||ActivityTypes.Id(task)=="amc"||ActivityTypes.OnCall(s.Settings,ActivityTypes.Id(task)))continue;
   var project=policy.Project(pid);if(project is null)continue;
   var baseline=J.A(project,"implementationPlanRows").FirstOrDefault(r=>J.S(r,"taskId")==tid);
   List<(string Date,decimal Hours)> slots;try{slots=EmployeeCalendar.PlanSlots(task,baseline);}catch(Exception error) when(error is ApiError or FormatException or OverflowException or InvalidOperationException){continue;}
   foreach(var slot in slots){
    string source="plan:"+tid+":"+slot.Date;
    var stored=J.A(project,EmployeeCalendar.Field).FirstOrDefault(e=>J.S(e,"sourceKey")==source);
    if(stored is not null&&(J.B(stored,"cancelled")||J.B(stored,"deleted")||J.A(stored,"links").Any()))continue;
    string proposed=stored is null?slot.Date:J.S(stored,"date");if(proposed!=date)continue;
    var people=(stored?["staff"] as JsonArray??baseline?["people"] as JsonArray??new JsonArray(JsonValue.Create(J.S(task,"assignee")))).Select(x=>x?.ToString()??"").Distinct();
    foreach(string employee in people.Where(wanted.Contains)){
     var archived=J.A(task,"pendingPlanAllocations").Where(a=>J.S(a,"date")==slot.Date&&J.S(a,"assignee")==employee).Select(a=>J.S(a,"id")).ToHashSet();
     bool allocated=J.A(task,"allocations").Any(a=>J.S(a,"assignee")==employee&&(J.S(a,"date")==slot.Date||J.S(a,"planProposalKey")==source||baseline is not null&&J.S(a,"planProposalKey")==J.S(baseline,"id")+"/"+slot.Date||archived.Contains(J.S(a,"planProposalKey"))));
     if(allocated||!seen.Add(tid+"|"+employee+"|"+date))continue;
     bool readable=policy.Read("task",task)||policy.ProjectScope(pid)&&(policy.Can("assignTasks",pid)||policy.Can("managePlans",pid));
     string name=J.S(s.Members.GetValueOrDefault(employee),"name"),projectName=readable?J.S(project,"name"):"Another project",activity=readable?J.S(task,"title"):"Planned activity";
     if(warnings.Count>=200)return warnings;warnings.Add(new JsonObject{["employeeId"]=employee,["employeeName"]=name,["projectId"]=readable?pid:"",["taskId"]=readable?tid:"",["projectName"]=projectName,["activity"]=activity,["date"]=date,["message"]=name+" · "+projectName+" · "+activity+" · "+date+" — initial plan only; not allocated."});
    }
   }
  }return warnings;
 }
 public static JsonObject Report(Snapshot s,Policy policy,JsonObject body){
  string pid=J.S(body,"projectId"),date=J.S(body,"date");J.Day(date);J.Require(policy.Active&&policy.Project(pid) is not null&&policy.ProjectScope(pid),"Project access required");
  J.Require(body["employees"] is JsonArray input&&input.All(x=>x is JsonValue v&&v.TryGetValue<string>(out _)),"Select employees",400);var people=body["employees"]!.AsArray().Select(x=>x!.ToString()).Distinct().ToList();J.Require(people.Count is >0 and <=50&&people.All(s.Members.ContainsKey),"Select up to 50 employees",400);
  bool allocator=policy.Can("assignTasks",pid)||policy.Can("scheduleMeetings",pid);bool own=people.All(id=>id==policy.Actor)&&(policy.Can("createOwnWork",pid)||policy.Can("rescheduleAllocations",pid));J.Require(allocator||own,"Employee scheduling access required");
  return new(){["revision"]=s.Revision,["warnings"]=Find(s,policy,date,people,J.S(body,"exceptTaskId"))};
 }
 public static void Map(WebApplication app,Func<HttpContext,Db,Task<AppUser>> current)=>app.MapPost("/api/schedule/advisories",async(HttpContext ctx,Db db,IAccountStore accounts)=>{var user=await current(ctx,db);var body=(await JsonNode.ParseAsync(ctx.Request.Body))?.AsObject()??throw new ApiError(400,"Schedule required");var s=await accounts.Workspace(user);return Results.Json(Report(s,new Policy(s,user),body));}).RequireAuthorization();
}
