using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
namespace MyProjectManagement;

// Calendar drafts live inside existing project JSON. Only Push creates employee work.
public static class EmployeeCalendar {
 public const string Field="employeeCalendarPlans";
 static readonly string[][] EmployeeOrder=[["rajesh"],["manoj"],["kareem"],["faheem"],["ayoob"],["akshay"],["shessy"],["joshuva","joshua"],["athira"],["eric"],["hasif"],["mazher"]];
 static int EmployeeRank(JsonObject member){var words=Regex.Matches(J.S(member,"name").ToLowerInvariant(),"[a-z]+").Select(m=>m.Value).ToHashSet();int rank=Array.FindIndex(EmployeeOrder,aliases=>aliases.Any(words.Contains));return rank<0?EmployeeOrder.Length:rank;}
 static bool Executive(JsonObject settings,JsonObject member){
  bool Match(string text)=>new[]{"CTO","CEO","CHIEFTECHNOLOGYOFFICER","CHIEFEXECUTIVEOFFICER"}.Contains(Regex.Replace(text.ToUpperInvariant(),"[^A-Z0-9]",""));
  string key=J.S(member,"role");var role=MasterData.Roles(settings).OfType<JsonObject>().FirstOrDefault(r=>J.S(r,"name")==key);
  return Match(key)||new[]{"name","label","code"}.Any(field=>Match(J.S(role,field)));
 }
 static string Id(string source)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source))).ToLowerInvariant();
 static IEnumerable<JsonObject> Tasks(Snapshot s)=>s.Records.Where(x=>x.Key.StartsWith("task:")).Select(x=>x.Value);
 static bool Edit(Policy p,string pid)=>p.Active&&p.Project(pid) is not null&&p.ProjectScope(pid)&&p.Can("assignTasks",pid);
 static bool View(Policy p,JsonObject t,JsonObject a)=>p.Active&&(Edit(p,J.S(t,"project"))||p.Read("task",t)&&(p.Flag("viewAllProjects")||J.S(a,"assignee")==p.Actor));
 static JsonArray Staff(IEnumerable<string> ids)=>new(ids.Distinct().Select(x=>(JsonNode?)JsonValue.Create(x)).ToArray());
 static JsonArray Links(IEnumerable<(JsonObject Task,JsonObject Row)> rows)=>new(rows.Select(x=>(JsonNode)new JsonObject{["taskId"]=J.S(x.Task,"id"),["allocationId"]=J.S(x.Row,"id")}).ToArray());
 static List<(JsonObject Task,JsonObject Row)> Linked(Snapshot s,JsonObject entry)=>J.A(entry,"links").Select(l=>(Task:s.Records.GetValueOrDefault("task:"+J.S(l,"taskId")),Id:J.S(l,"allocationId"))).Where(x=>x.Task is not null).SelectMany(x=>J.A(x.Task,"allocations").Where(a=>J.S(a,"id")==x.Id).Select(a=>(x.Task!,a))).ToList();
 static JsonObject AllocationEntry(JsonObject task,List<(JsonObject Task,JsonObject Row)> rows,string source){
  var a=rows[0].Row;return new(){["id"]=Id(source),["sourceKey"]=source,["projectId"]=J.S(task,"project"),["source"]=J.S(a,"amcVisitId")!=""?"amc":"daily",["taskId"]=J.S(task,"id"),["companyId"]=J.S(task,"companyId"),["module"]=J.S(task,"module"),["activityId"]=J.S(task,"activityId"),["activity"]=J.S(a,"subject")==""?J.S(task,"title"):J.S(a,"subject"),["date"]=J.S(a,"date"),["start"]=J.S(a,"plannedStartTime"),["end"]=J.S(a,"plannedEndTime"),["hours"]=Amc.Hours(a,false),["staff"]=Staff(rows.Select(x=>J.S(x.Row,"assignee"))),["mode"]=J.S(a,"workMode"),["charge"]=J.S(a,"chargeType"),["notes"]=J.S(a,"instructions"),["completionOnly"]=rows.All(x=>J.B(x.Row,"completionOnly")),["clientStatus"]="white",["links"]=Links(rows)};
 }
 static string Signature(IEnumerable<(JsonObject Task,JsonObject Row)> rows)=>new JsonArray(rows.OrderBy(x=>J.S(x.Task,"id")).ThenBy(x=>J.S(x.Row,"id")).Select(x=>(JsonNode)new JsonObject{["task"]=J.S(x.Task,"id"),["allocation"]=J.S(x.Row,"id"),["staff"]=J.S(x.Row,"assignee"),["date"]=J.S(x.Row,"date"),["start"]=J.S(x.Row,"plannedStartTime"),["end"]=J.S(x.Row,"plannedEndTime"),["hours"]=Amc.Hours(x.Row,false),["mode"]=J.S(x.Row,"workMode"),["charge"]=J.S(x.Row,"chargeType"),["notes"]=J.S(x.Row,"instructions")}).ToArray()).ToJsonString();
 static IEnumerable<string> People(JsonObject entry)=>(entry["staff"] as JsonArray??new()).Select(x=>x?.ToString()??"");
 static void CopySchedule(JsonObject target,JsonObject source){foreach(string key in new[]{"date","start","end","hours","staff","mode","charge","notes"})target[key]=source[key]?.DeepClone();}
 static bool Same(JsonObject entry,List<(JsonObject Task,JsonObject Row)> rows){
  if(rows.Count==0||rows.Count!=People(entry).Count())return false;
  return People(entry).Order().SequenceEqual(rows.Select(x=>J.S(x.Row,"assignee")).Order())&&rows.All(x=>J.S(x.Row,"date")==J.S(entry,"date")&&J.S(x.Row,"plannedStartTime")==J.S(entry,"start")&&J.S(x.Row,"plannedEndTime")==J.S(entry,"end")&&Math.Abs(Amc.Hours(x.Row,false)-J.N(entry,"hours"))<.01m&&(!J.B(entry,"draftChanged")||J.S(x.Row,"workMode")==J.S(entry,"mode")&&J.S(x.Row,"chargeType")==J.S(entry,"charge")&&J.S(x.Row,"instructions")==J.S(entry,"notes")));
 }
 static bool Recorded(JsonObject task,JsonObject row)=>AmcSchedule.Updated(new JsonObject{["status"]="To do"},row)||J.B(task,"legacyActualUnknown")||J.S(task,"status")=="Completed"&&J.S(row,"status")!="Completed"||J.A(task,"sessions").Any(x=>J.S(x,"date")==J.S(row,"date")&&(J.S(x,"assignee")==""||J.S(x,"assignee")==J.S(row,"assignee")));
 static JsonObject Decorate(Snapshot s,Policy p,JsonObject entry){
  var e=J.Clone(entry);var project=p.Project(J.S(e,"projectId"));e["projectName"]=J.S(project,"name");e["projectCode"]=J.S(project,"code");e["customerName"]=J.S(J.A(s.Settings,"customers").FirstOrDefault(c=>J.S(c,"id")==J.S(project,"customerId")),"name");
  var links=Linked(s,e);bool had=J.A(e,"links").Any();if(had&&links.Count!=J.A(e,"links").Count()&&J.S(e,"source")=="amc"){string visit=J.S(e,"sourceKey")["amc:".Length..];var reallocated=Tasks(s).Where(t=>J.S(t,"project")==J.S(e,"projectId")).SelectMany(t=>J.A(t,"allocations").Where(a=>J.S(a,"amcVisitId")==visit).Select(a=>(t,a))).ToList();if(reallocated.Count>0){CopySchedule(e,AllocationEntry(reallocated[0].t,reallocated,J.S(e,"sourceKey")));e["links"]=Links(reallocated);links=reallocated;e["baseSignature"]=Signature(links);e["draftChanged"]=false;e["clientStatus"]="white";e["cancelled"]=false;e["deleted"]=false;}}e["cancelled"]=J.B(e,"cancelled")||had&&links.Count!=J.A(e,"links").Count();e["pushed"]=had&&!J.B(e,"cancelled");e["recorded"]=links.Any(x=>Recorded(x.Task,x.Row));if(links.Count>0){var parent=AllocationEntry(links[0].Task,links,J.S(e,"sourceKey"));foreach(string key in new[]{"taskId","companyId","module","activityId","activity","completionOnly"})e[key]=parent[key]?.DeepClone();}
  string signature=Signature(links);bool baseChanged=had&&J.S(e,"baseSignature")!=""&&signature!=J.S(e,"baseSignature");
  if(baseChanged&&!J.B(e,"draftChanged")&&links.Count==J.A(e,"links").Count()){var live=AllocationEntry(links[0].Task,links,J.S(e,"sourceKey"));bool reconfirm=new[]{"date","start","end"}.Any(k=>J.S(e,k)!=J.S(live,k))||!People(e).Order().SequenceEqual(People(live).Order());CopySchedule(e,live);if(reconfirm)e["clientStatus"]="white";e["baseSignature"]=signature;baseChanged=false;}
  e["generalActivity"]=GeneralActivity.Is(s.Settings,J.S(e,"activityId"),J.S(e,"activity"));if(J.B(e,"generalActivity"))e["activity"]=J.S(e,"notes").Trim() is {Length:>0} instructions?instructions:links.Count>0?GeneralActivity.Instructions(links[0].Task,links[0].Row):"";e["externalConflict"]=baseChanged;e["needsPush"]=!J.B(e,"cancelled")&&(!had||!Same(e,links));e["canEdit"]=Edit(p,J.S(e,"projectId"))&&!J.B(e,"cancelled")&&!J.B(e,"deleted");e["canPush"]=J.B(e,"canEdit");e["links"]??=new JsonArray();e["bookings"]=new JsonArray(links.Select(x=>(JsonNode)new JsonObject{["taskId"]=J.S(x.Task,"id"),["allocationId"]=J.S(x.Row,"id"),["employee"]=J.S(x.Row,"assignee"),["date"]=J.S(x.Row,"date"),["start"]=J.S(x.Row,"plannedStartTime"),["end"]=J.S(x.Row,"plannedEndTime"),["hours"]=Amc.Hours(x.Row,false),["activity"]=GeneralActivity.CalendarText(s.Settings,x.Task,x.Row),["module"]=J.S(x.Task,"module")}).ToArray());return e;
 }
 static List<(string Date,decimal Hours)> PlanSlots(JsonObject task,JsonObject? baseline){
  if(baseline is not null)return ImplementationPlanImports.Schedule(baseline).Select(x=>(x.Date,x.Units*4m)).ToList();
  decimal remaining=J.N(task,"plannedSessions")*4;if(remaining<=0)return [];
  var r=new JsonObject{["start"]=J.S(task,"plannedStart"),["finish"]=J.S(task,"plannedFinish"),["sessions"]=(int)Math.Ceiling(J.N(task,"plannedSessions")),["workWeek"]=J.S(task,"workWeek")==""?"all":J.S(task,"workWeek"),["explicitDates"]=true};
  var schedule=ImplementationPlanImports.Schedule(r);if(schedule.Count==0)return [(J.S(task,"plannedStart"),Math.Min(8,remaining))];
  var slots=new List<(string,decimal)>();foreach(var slot in schedule){decimal hours=Math.Min(remaining,slot.Units*4m);if(hours>0)slots.Add((slot.Date,hours));remaining-=hours;}return slots;
 }
 public static JsonObject Report(Snapshot s,Policy p,JsonObject body){
  J.Require(p.Active,"Inactive account");var from=J.Day(J.S(body,"from"));var to=J.Day(J.S(body,"to"));J.Require(to>=from&&to.DayNumber-from.DayNumber<=30,"Choose an ordered date range of at most 31 days",400);
  string selected=J.S(body,"projectId"),employee=J.S(body,"employeeId");if(selected!="")J.Require(p.Project(selected) is not null&&p.ProjectScope(selected),"Project access denied");
  bool truncatedAmc=false;var entries=new Dictionary<string,JsonObject>();var covered=new HashSet<string>();bool manager=s.Records.Where(x=>x.Key.StartsWith("project:")).Any(x=>Edit(p,J.S(x.Value,"id")));
  foreach(var project in s.Records.Where(x=>x.Key.StartsWith("project:")&&(selected==""||J.S(x.Value,"id")==selected)).Select(x=>x.Value))foreach(var stored in J.A(project,Field)){
   bool canEdit=Edit(p,J.S(project,"id"));var links=Linked(s,stored);
   if(!canEdit&&!links.Any(x=>(p.Flag("viewAllProjects")||J.S(x.Row,"assignee")==p.Actor)&&p.Read("task",x.Task)))continue;
   var entry=Decorate(s,p,stored);if(!canEdit){entry["staff"]=Staff(links.Where(x=>J.S(x.Row,"assignee")==p.Actor).Select(x=>J.S(x.Row,"assignee")));var own=links.Where(x=>p.Flag("viewAllProjects")||J.S(x.Row,"assignee")==p.Actor).ToList();entry["links"]=Links(own);entry["bookings"]=new JsonArray(J.A(entry,"bookings").Where(x=>p.Flag("viewAllProjects")||J.S(x,"employee")==p.Actor).Select(x=>(JsonNode)x.DeepClone()).ToArray());if(own.Count>0)CopySchedule(entry,AllocationEntry(own[0].Task,own,J.S(entry,"sourceKey")));entry["needsPush"]=false;entry.Remove("history");entry.Remove("baseSignature");}
   entries[J.S(entry,"id")]=entry;foreach(var l in J.A(stored,"links"))covered.Add(J.S(l,"taskId")+":"+J.S(l,"allocationId"));
  }
  var all=Tasks(s).Where(t=>(selected==""||J.S(t,"project")==selected)).SelectMany(t=>J.A(t,"allocations").Where(a=>View(p,t,a)&&!covered.Contains(J.S(t,"id")+":"+J.S(a,"id"))).Select(a=>(Task:t,Row:a))).ToList();
  foreach(var group in all.GroupBy(x=>J.S(x.Row,"amcVisitId")!=""?"amc:"+J.S(x.Row,"amcVisitId"):"daily:"+J.S(x.Task,"id")+":"+J.S(x.Row,"id"))){
   var rows=group.ToList();var e=AllocationEntry(rows[0].Task,rows,group.Key);
   if(J.S(rows[0].Row,"amcVisitId") is {Length:>0} visit){var v=visit.Split('/');if(v.Length==4){e["contractId"]=v[1];e["cycleStart"]=v[2];e["visitIndex"]=int.TryParse(v[3],out var index)?index:0;}}
   e["baseSignature"]=Signature(rows);entries[J.S(e,"id")]=Decorate(s,p,e);
  }
  foreach(var t in Tasks(s).Where(t=>Edit(p,J.S(t,"project"))&&(selected==""||J.S(t,"project")==selected)&&ProjectPlanLifecycle.Reviewed(t)&&J.S(t,"status")!="Completed"&&ActivityTypes.Id(t)!="amc"&&!ActivityTypes.OnCall(s.Settings,ActivityTypes.Id(t)))){
   var project=p.Project(J.S(t,"project"));var baseline=J.A(project,"implementationPlanRows").FirstOrDefault(r=>J.S(r,"taskId")==J.S(t,"id"));
   var slots=PlanSlots(t,baseline);
   foreach(var slot in slots.Where(x=>DateOnly.TryParseExact(x.Date,"yyyy-MM-dd",out var day)&&day>=from&&day<=to)){
    string source="plan:"+J.S(t,"id")+":"+slot.Date,id=Id(source);if(entries.ContainsKey(id))continue;
    var archived=J.A(t,"pendingPlanAllocations").Where(a=>J.S(a,"date")==slot.Date).Select(a=>J.S(a,"id")).ToHashSet();
    bool allocated=J.A(t,"allocations").Any(a=>J.S(a,"planProposalKey")==source||J.S(a,"planProposalKey")==J.S(baseline,"id")+"/"+slot.Date||archived.Contains(J.S(a,"planProposalKey"))||J.S(a,"date")==slot.Date);if(allocated)continue;
    var e=new JsonObject{["id"]=id,["sourceKey"]=source,["source"]="project",["projectId"]=J.S(t,"project"),["taskId"]=J.S(t,"id"),["companyId"]=J.S(t,"companyId"),["module"]=J.S(t,"module"),["activityId"]=J.S(t,"activityId"),["activity"]=J.S(t,"title"),["date"]=slot.Date,["proposalDate"]=slot.Date,["start"]="09:00",["end"]=$"{(540+(int)Math.Round(slot.Hours*60))/60:00}:{(540+(int)Math.Round(slot.Hours*60))%60:00}",["hours"]=slot.Hours,["staff"]=baseline?["people"]?.DeepClone()??Staff([J.S(t,"assignee")]),["mode"]=J.S(baseline,"mode")==""?"Onsite":J.S(baseline,"mode"),["charge"]=J.S(baseline,"charge")==""?"Client":J.S(baseline,"charge"),["notes"]=J.S(t,"notes"),["clientStatus"]="white",["links"]=new JsonArray()};entries[id]=Decorate(s,p,e);
   }
  }
  if(p.Flag("viewAmcCompliance")&&manager){
   var report=AmcSchedule.Report(s,p,new JsonObject{["from"]=Amc.Date(from),["to"]=Amc.Date(to),["projectId"]=selected!=""&&ActivityTypes.Id(p.Project(selected),"stageType")=="amc"?selected:""});
   truncatedAmc=J.B(report,"truncated");foreach(var slot in J.A(report,"slots").Where(x=>(selected==""||J.S(x,"projectId")==selected)&&Edit(p,J.S(x,"projectId")))){
    string source="amc:"+J.S(slot,"id"),id=Id(source);if(entries.ContainsKey(id))continue;var project=p.Project(J.S(slot,"projectId"));
    var e=new JsonObject{["id"]=id,["sourceKey"]=source,["source"]="amc",["projectId"]=J.S(slot,"projectId"),["companyId"]=PlanningCompany.Enabled(project)?"":J.S(J.A(project,"companies").FirstOrDefault(),"id"),["module"]="General",["activityId"]=J.S(project?["amc"],"activityId"),["activity"]="AMC visit",["contractId"]=J.S(slot,"contractId"),["cycleStart"]=J.S(slot,"cycleStart"),["visitIndex"]=J.N(slot,"visitIndex"),["date"]=J.S(slot,"date")==""?J.S(slot,"dueDate"):J.S(slot,"date"),["start"]=J.S(slot,"start")==""?"09:00":J.S(slot,"start"),["end"]=J.S(slot,"end"),["hours"]=J.N(slot,"hours"),["staff"]=slot["staff"]?.DeepClone()??new JsonArray(),["mode"]="Onsite",["charge"]="Client",["notes"]="",["clientStatus"]="white",["links"]=new JsonArray(),["cancelled"]=J.B(slot,"cancelled")};entries[id]=Decorate(s,p,e);
   }
  }
  var result=entries.Values.Where(e=>!J.B(e,"deleted")&&(DateOnly.TryParseExact(J.S(e,"date"),"yyyy-MM-dd",out var d)&&d>=from&&d<=to||J.A(e,"bookings").Any(a=>DateOnly.TryParseExact(J.S(a,"date"),"yyyy-MM-dd",out var bd)&&bd>=from&&bd<=to))&&(employee==""||People(e).Contains(employee)||J.A(e,"bookings").Any(b=>J.S(b,"employee")==employee))).OrderBy(e=>J.S(e,"date")).ThenBy(e=>J.S(e,"start")).ToList();J.Require(result.Count<=3000,"Too many calendar items. Narrow the date/project filters",400);
  foreach(var entry in result){entry.Remove("history");entry.Remove("baseSignature");}var employees=s.Members.Values.Where(m=>!Executive(s.Settings,m)&&(manager||p.Flag("viewAllProjects")?J.B(m,"active",true)||result.Any(e=>People(e).Contains(J.S(m,"id"))||J.A(e,"bookings").Any(b=>J.S(b,"employee")==J.S(m,"id"))):J.S(m,"id")==p.Actor)).OrderBy(EmployeeRank).ThenBy(m=>J.S(m,"name"),StringComparer.OrdinalIgnoreCase).ThenBy(m=>J.S(m,"id"),StringComparer.Ordinal).Select(m=>(JsonNode)new JsonObject{["id"]=J.S(m,"id"),["name"]=J.S(m,"name")}).ToArray();
  return new(){["revision"]=s.Revision,["entries"]=new JsonArray(result.Select(e=>(JsonNode)e).ToArray()),["employees"]=new JsonArray(employees),["canManage"]=manager,["canExport"]=p.Flag("exportReports"),["truncatedAmc"]=truncatedAmc};
 }
 static JsonObject Resolve(Snapshot s,Policy p,JsonObject body){
  string pid=J.S(body,"projectId"),id=J.S(body,"id");J.Require(Edit(p,pid),"Task allocation permission and project access required");
  var stored=J.A(p.Project(pid),Field).FirstOrDefault(e=>J.S(e,"id")==id);if(stored is not null)return Decorate(s,p,stored);
  var report=Report(s,p,new JsonObject{["from"]=J.S(body,"from"),["to"]=J.S(body,"to"),["projectId"]=pid});var found=J.A(report,"entries").FirstOrDefault(e=>J.S(e,"id")==id);J.Require(found is not null,"Calendar item changed or was cancelled. Refresh the calendar",409);var resolved=J.Clone(found!);resolved["baseSignature"]=Signature(Linked(s,resolved));return resolved;
 }
 static void Store(Snapshot s,Policy p,JsonObject entry,string action,string reason=""){
  var project=p.Project(J.S(entry,"projectId"))!;var rows=J.A(project,Field).Select(J.Clone).ToList();var old=rows.FirstOrDefault(e=>J.S(e,"id")==J.S(entry,"id"));entry=J.Clone(entry);
  foreach(string key in new[]{"projectName","projectCode","customerName","canEdit","canPush","needsPush","pushed","recorded","externalConflict","bookings","generalActivity"})entry.Remove(key);
  entry["history"]=old?["history"]?.DeepClone()??entry["history"]?.DeepClone()??new JsonArray();(entry["history"]??=new JsonArray()).AsArray().Add(new JsonObject{["action"]=action,["by"]=p.Actor,["at"]=DateTimeOffset.UtcNow.ToString("O"),["reason"]=reason,["before"]=old is null?null:J.Without(old,["history"])});
  if(old is not null)rows.Remove(old);rows.Add(entry);J.Require(rows.Count<=2000&&entry.ToJsonString().Length<=2000000,"Calendar history capacity reached; contact the workspace owner",400);var plans=new JsonArray(rows.Select(x=>(JsonNode)x).ToArray());J.Require(plans.ToJsonString().Length<=8000000,"Project calendar capacity reached; contact the workspace owner",400);project[Field]=plans;
 }
 static void Validate(Snapshot s,Policy p,JsonObject entry){
  string pid=J.S(entry,"projectId");J.Require(Edit(p,pid),"Task allocation permission and project access required");J.Require(!J.B(entry,"completionOnly"),"Use the existing completion-only activity form for this work",400);var project=p.Project(pid)!;
  J.Day(J.S(entry,"date"));int start=AmcSchedule.Minute(J.S(entry,"start")),end=AmcSchedule.Minute(J.S(entry,"end"));J.Require(start>=0&&end>start&&end<1440,"Enter valid start and finish times on the same day",400);entry["hours"]=(end-start)/60m;
  J.Require(entry["staff"] is JsonArray inputStaff&&inputStaff.All(n=>n is JsonValue sv&&sv.TryGetValue<string>(out _)),"Select employee IDs from this workspace",400);var people=People(entry).ToList();J.Require(people.Count is >0 and <=50&&people.Distinct().Count()==people.Count&&people.All(id=>s.Members.TryGetValue(id,out var m)&&J.B(m,"active",true)&&MasterData.RoleActive(s.Settings,J.S(m,"role"))),"Select distinct active employees",400);
  var linked=Linked(s,entry);J.Require(linked.All(x=>J.S(x.Task,"project")==pid),"Linked work belongs to another project. Reload the calendar",409);
  var parent=linked.FirstOrDefault().Task??s.Records.GetValueOrDefault("task:"+J.S(entry,"taskId"));
  var company=!PlanningCompany.Enabled(project)&&parent is not null&&J.S(parent,"project")==pid?J.A(project,"companies").FirstOrDefault(c=>J.S(c,"id")==J.S(parent,"companyId")):PlanningCompany.Resolve(project,J.S(entry,"companyId"));
  if(linked.Count>0){entry["companyId"]=J.S(parent,"companyId");entry["activity"]=J.S(parent,"title");}
  else{J.Require(company is not null,"Select a company from the project company master",400);entry["companyId"]=J.S(company,"id");J.Require(J.S(entry,"module")=="General"||PlanningCompany.Modules(project,company)?.ContainsKey(J.S(entry,"module"))==true,"Select a module from this project/company",400);var activity=J.A(s.Settings,"activityMaster").FirstOrDefault(a=>J.S(a,"id")==J.S(entry,"activityId")&&J.B(a,"active",true)&&ActivityTypes.Id(a)==ActivityTypes.Id(project,"stageType"));J.Require(activity is not null,"Select an active activity matching the project stage",400);entry["activity"]=J.S(activity,"name");}
  if(GeneralActivity.Is(s.Settings,J.S(entry,"activityId"),J.S(entry,"activity")))J.Require(J.S(entry,"notes").Trim()!="","Instructions are required for General activity",400);
  J.Require(new[]{"Onsite","Offsite"}.Contains(J.S(entry,"mode"))&&new[]{"Client","Internal"}.Contains(J.S(entry,"charge"))&&J.S(entry,"notes").Length<=2000,"Check work mode, hours classification and instructions",400);
  if(J.S(entry,"source")=="amc"){var contract=project["amc"] as JsonObject;J.Require(J.S(contract,"id")==J.S(entry,"contractId"),"AMC contract changed. Refresh AMC Schedule",409);var current=Linked(s,entry);J.Require((current.Count==0?J.S(entry,"mode")=="Onsite"&&J.S(entry,"charge")=="Client":current.All(x=>J.S(x.Row,"workMode")==J.S(entry,"mode")&&J.S(x.Row,"chargeType")==J.S(entry,"charge")))&&Math.Abs(J.N(entry,"hours")-J.N(contract,"hours"))<.01m&&people.All(Amc.Staff(project).Contains),"AMC staff, onsite mode and hours must match the contract",400);var period=Amc.Periods(contract!).FirstOrDefault(x=>Amc.Date(x.Start)==J.S(entry,"cycleStart"));var date=J.Day(J.S(entry,"date"));J.Require(period.Start!=default&&date>=period.Start&&date<=period.End,"Reschedule the AMC visit within its cycle; use separate follow-up work outside the cycle",400);}
 }
 static JsonObject NewTask(Policy p,JsonObject entry){
  return new(){["id"]=Guid.NewGuid().ToString(),["project"]=J.S(entry,"projectId"),["companyId"]=J.S(entry,"companyId"),["module"]=J.S(entry,"module"),["activityId"]=J.S(entry,"activityId"),["typeId"]=ActivityTypes.Id(p.Project(J.S(entry,"projectId")),"stageType"),["title"]=J.S(entry,"activity"),["assignee"]=People(entry).First(),["plannedStart"]=J.S(entry,"date"),["plannedFinish"]=J.S(entry,"date"),["due"]=J.S(entry,"date"),["plannedSessions"]=J.N(entry,"hours")/4,["status"]="To do",["completion"]=0,["sessions"]=new JsonArray(),["history"]=new JsonArray(),["allocations"]=new JsonArray()};
 }
 static string PushOne(Snapshot s,Policy p,JsonObject entry,string reason){
  J.Require(!J.B(entry,"cancelled"),"Cancelled allocations cannot be revived. Review and explicitly reallocate from the original schedule",409);
  var links=Linked(s,entry);bool had=J.A(entry,"links").Any();if(had)J.Require(links.Count==J.A(entry,"links").Count(),"Allocation was cancelled or deleted. Refresh the calendar",409);
  if(Same(entry,links)){entry["baseSignature"]=Signature(links);entry["draftChanged"]=false;return "unchanged";}
  J.Require(!J.B(entry,"externalConflict"),"Daily allocation changed outside the calendar. Use Reload from daily allocation before applying calendar changes",409);
  if(had){J.Require(p.Can("rescheduleAllocations",J.S(entry,"projectId")),"Rescheduling permission required");J.Require(links.All(x=>!Recorded(x.Task,x.Row)),"Recorded activity, actuals or billing cannot be overwritten. Create separate follow-up work",400);}
  Validate(s,p,entry);WorkDatePolicy.Date(s.Settings,J.S(entry,"date"));
  if(J.S(entry,"source")=="amc"){
   AmcSchedule.Save(s,p,new JsonObject{["expectedRevision"]=s.Revision,["projectId"]=J.S(entry,"projectId"),["contractId"]=J.S(entry,"contractId"),["cycleStart"]=J.S(entry,"cycleStart"),["visitIndex"]=J.N(entry,"visitIndex"),["date"]=J.S(entry,"date"),["start"]=J.S(entry,"start"),["end"]=J.S(entry,"end"),["activityId"]=J.S(entry,"activityId"),["companyId"]=J.S(entry,"companyId"),["staff"]=new JsonArray(People(entry).Select(id=>(JsonNode)new JsonObject{["id"]=id}).ToArray()),["notes"]=J.S(entry,"notes"),["reason"]=reason==""?"Project manager calendar review":reason});
   string visit=J.S(entry,"sourceKey")["amc:".Length..];links=Tasks(s).Where(t=>J.S(t,"project")==J.S(entry,"projectId")).SelectMany(t=>J.A(t,"allocations").Where(a=>J.S(a,"amcVisitId")==visit).Select(a=>(t,a))).ToList();
  }else{
   JsonObject task;var staff=People(entry).ToList();var changes=new Dictionary<string,JsonObject>();
   if(had){J.Require(staff.Count==links.Count,"Keep the allocated attendee count when rescheduling; plan separate additional work for extra employees",400);for(int i=0;i<links.Count;i++){var (old,a)=links[i];string tid=J.S(old,"id");if(!changes.TryGetValue(tid,out task!))changes[tid]=task=J.Clone(old);var row=J.A(task,"allocations").Single(x=>J.S(x,"id")==J.S(a,"id"));row["assignee"]=staff[i];row["date"]=J.S(entry,"date");row["plannedHours"]=J.N(entry,"hours");row["plannedStartTime"]=J.S(entry,"start");row["plannedEndTime"]=J.S(entry,"end");row["plannedBreakMinutes"]=0;row["workMode"]=J.S(entry,"mode");row["chargeType"]=J.S(entry,"charge");row["instructions"]=J.S(entry,"notes");}}
   else{task=J.S(entry,"taskId")!=""?J.Clone(s.Records.GetValueOrDefault("task:"+J.S(entry,"taskId"))??throw new ApiError(409,"Project-plan activity was removed")):NewTask(p,entry);J.Require(J.S(task,"status")!="Completed","Completed activities need separate follow-up work",400);J.Require(J.S(task,"project")==J.S(entry,"projectId")&&J.S(task,"companyId")==J.S(entry,"companyId")&&J.S(task,"module")==J.S(entry,"module")&&J.S(task,"activityId")==J.S(entry,"activityId"),"Keep the linked project-plan company/module/activity",400);string group=staff.Count>1?Guid.NewGuid().ToString():"";foreach(string id in staff)(task["allocations"]??=new JsonArray()).AsArray().Add(new JsonObject{["id"]=Guid.NewGuid().ToString(),["assignee"]=id,["date"]=J.S(entry,"date"),["plannedHours"]=J.N(entry,"hours"),["plannedStartTime"]=J.S(entry,"start"),["plannedEndTime"]=J.S(entry,"end"),["plannedBreakMinutes"]=0,["typeId"]=ActivityTypes.Id(task),["workMode"]=J.S(entry,"mode"),["chargeType"]=J.S(entry,"charge"),["instructions"]=J.S(entry,"notes"),["status"]="Planned",["actualHistory"]=new JsonArray(),["teamGroupId"]=group,["billableToClient"]=true,["billingConfirmed"]=false,["planProposalKey"]=J.S(entry,"sourceKey")});changes[J.S(task,"id")]=task;}
   foreach(var changedTask in changes.Values)if(!ProjectPlanLifecycle.Reviewed(changedTask)&&!J.A(changedTask,"allocations").Any(a=>J.S(a,"assignee")==J.S(changedTask,"assignee")))changedTask["assignee"]=J.S(J.A(changedTask,"allocations").FirstOrDefault(),"assignee");
   var priorIds=Tasks(s).SelectMany(t=>J.A(t,"allocations").Select(a=>J.S(a,"id"))).ToHashSet();p.Apply(new JsonObject{["records"]=new JsonArray(changes.Values.Select(t=>(JsonNode)new JsonObject{["kind"]="task",["id"]=J.S(t,"id"),["payload"]=t}).ToArray())});
   links=had?Linked(s,entry):Tasks(s).Where(t=>J.S(t,"project")==J.S(entry,"projectId")).SelectMany(t=>J.A(t,"allocations").Where(a=>!priorIds.Contains(J.S(a,"id"))).Select(a=>(t,a))).ToList();
  }
  entry["links"]=Links(links);entry["baseSignature"]=Signature(links);entry["draftChanged"]=false;return had?"updated":"created";
 }
 static void RemoveBookings(Snapshot s,Policy p,JsonObject entry,string reason){
  var linked=Linked(s,entry);J.Require(!J.B(entry,"recorded")&&!J.B(entry,"externalConflict"),"Recorded activity or changed allocations cannot be deleted or moved to another project. Refresh and review the existing work",409);
  foreach(var link in J.A(entry,"links").Select(J.Clone).ToList()){
   // Cancelling an AMC allocation removes the entire shared visit in the established workflow.
   if(!Linked(s,entry).Any(x=>J.S(x.Task,"id")==J.S(link,"taskId")&&J.S(x.Row,"id")==J.S(link,"allocationId")))continue;
   AllocationDeletion.Delete(s,p,new JsonObject{["expectedRevision"]=s.Revision,["taskId"]=J.S(link,"taskId"),["allocationId"]=J.S(link,"allocationId"),["confirmWholeAmcVisit"]=true,["reason"]=reason});
  }
 }
 public static JsonObject Change(Snapshot original,AppUser user,JsonObject body){
  J.Require(J.N(body,"expectedRevision",-1)>=0&&J.N(body,"expectedRevision")==decimal.Truncate(J.N(body,"expectedRevision"))&&original.Revision==(long)J.N(body,"expectedRevision",-1),"Shared schedules changed. Refresh the calendar before saving",409);
  var s=original.Copy();var p=new Policy(s,user);J.Require(p.Active,"Inactive account");string action=J.S(body,"action");var result=new JsonObject();
  if(action=="push"){
   var ids=J.A(body,"items").ToList();J.Require(ids.Count is >0 and <=500&&ids.Select(x=>J.S(x,"id")).Distinct().Count()==ids.Count,"Select distinct calendar activities to push (maximum 500)",400);
   var entries=ids.Select(x=>Resolve(s,p,new JsonObject{["projectId"]=J.S(x,"projectId"),["id"]=J.S(x,"id"),["from"]=J.S(body,"from"),["to"]=J.S(body,"to")})).ToList();var counts=new Dictionary<string,int>{{"created",0},{"updated",0},{"unchanged",0}};var beforeSchedules=Tasks(s).SelectMany(t=>J.A(t,"allocations").Select(a=>(Key:"task:"+J.S(t,"id")+":"+J.S(a,"id"),Row:J.Clone(a)))).ToDictionary(x=>x.Key,x=>x.Row);p.CalendarBatchExclusions=entries.SelectMany(e=>J.A(e,"links").Select(l=>J.S(l,"allocationId"))).ToHashSet();
   // Existing API validators recheck every employee schedule under the workspace write lock.
   try{foreach(var entry in entries){string outcome=PushOne(s,p,entry,"Evening calendar review");counts[outcome]++;if(outcome!="unchanged"||!J.A(p.Project(J.S(entry,"projectId")),Field).Any(x=>J.S(x,"id")==J.S(entry,"id")))Store(s,p,entry,"push");}
   p.CalendarBatchExclusions=null;ScheduleConflicts.ValidateChanges(s,p,beforeSchedules);}catch(ApiError error){throw new ApiError(error.Status,"No daily allocations were changed. "+error.Message);}foreach(var c in counts)result[c.Key]=c.Value;
  }else{
   var entry=J.S(body,"id")==""?new JsonObject{["id"]=Guid.NewGuid().ToString("N"),["sourceKey"]="manual:"+Guid.NewGuid(),["source"]="manual",["projectId"]=J.S(body,"projectId"),["clientStatus"]="white",["links"]=new JsonArray()}:Resolve(s,p,body);J.Require(!J.B(entry,"deleted")&&!J.B(entry,"cancelled"),"Cancelled schedule: use its original cancellation/reallocation workflow",409);string pid=J.S(entry,"projectId");J.Require(Edit(p,pid),"Task allocation permission and project access required");
   if(action=="delete"){
    string reason=J.S(body,"reason").Trim();J.Require(reason.Length is >0 and <=1000,"Enter a deletion reason (maximum 1000 characters)",400);
    RemoveBookings(s,p,entry,reason);entry["deleted"]=true;entry["cancelled"]=true;Store(s,p,entry,"delete",reason);
   }
   else if(action=="status"){string status=J.S(body,"clientStatus");J.Require(new[]{"white","yellow","green"}.Contains(status),"Select a valid client confirmation status",400);entry["clientStatus"]=status;Store(s,p,entry,"client-"+status);}
   else if(action=="adopt"){var rows=Linked(s,entry);J.Require(rows.Count>0,"No current daily allocation to reload",409);CopySchedule(entry,AllocationEntry(rows[0].Task,rows,J.S(entry,"sourceKey")));entry["baseSignature"]=Signature(rows);entry["draftChanged"]=false;entry["clientStatus"]="white";Store(s,p,entry,"reload-daily");}
   else {J.Require(action is "save" or "postpone","Unknown calendar action",400);var before=J.Clone(entry);
    string destination=J.S(body,"destinationProjectId");bool moved=destination!=""&&destination!=pid;bool hadBookings=J.A(entry,"links").Any();
    if(moved){
     J.Require(Edit(p,destination),"Task allocation permission and access to the destination project required");
     J.Require(J.S(body,"reason").Trim().Length is >0 and <=1000,"Enter a reason for changing the project (maximum 1000 characters)",400);
     RemoveBookings(s,p,entry,J.S(body,"reason"));var retired=J.Clone(entry);retired["deleted"]=true;retired["cancelled"]=true;Store(s,p,retired,"move-project",J.S(body,"reason"));
     entry=new JsonObject{["id"]=Guid.NewGuid().ToString("N"),["sourceKey"]="manual:"+Guid.NewGuid(),["source"]="manual",["projectId"]=destination,["clientStatus"]="white",["links"]=new JsonArray(),["movedFromProjectId"]=pid,["movedFromId"]=J.S(before,"id"),["history"]=before["history"]?.DeepClone()};
    }
    foreach(string key in new[]{"date","start","end","staff","mode","charge","notes"})entry[key]=body[key]?.DeepClone();if(J.A(entry,"links").Any())foreach(string key in new[]{"companyId","module","activityId"})if(body[key] is not null)J.Require(J.S(body,key)==J.S(entry,key),"Keep the linked allocation company, module and activity; create separate work for another activity",400);if(J.S(entry,"source")=="manual"&&!J.A(entry,"links").Any())foreach(string key in new[]{"companyId","module","activityId"})entry[key]=body[key]?.DeepClone();else if(!J.A(entry,"links").Any()&&J.S(entry,"source")=="amc"){entry["activityId"]=J.S(body,"activityId");entry["companyId"]=J.S(body,"companyId");}
    Validate(s,p,entry);if(J.A(entry,"links").Any())J.Require(People(entry).Count()==J.A(entry,"links").Count(),"Keep the allocated attendee count; use separate additional work for extra employees",400);entry["draftChanged"]=true;bool changed=!Same(entry,Linked(s,before));entry["draftChanged"]=changed;string reason=J.S(body,"reason").Trim();if(action=="postpone")J.Require(reason.Length is >0 and <=1000,"Enter the client request / postponement reason (maximum 1000 characters)",400);
    if(new[]{"date","start","end","staff"}.Any(k=>!JsonNode.DeepEquals(entry[k],before[k])))entry["clientStatus"]=J.B(body,"clientConfirmed")?"green":"white";
    if(action=="postpone"&&J.A(entry,"links").Any()||moved&&hadBookings){PushOne(s,p,entry,reason);entry["draftChanged"]=false;}
    Store(s,p,entry,action,reason);
   }
  }
  Workforce.SyncCalendar(s);original.Records=s.Records;original.Settings=s.Settings;return result;
 }
 public static JsonObject PublicRecord(string kind,JsonObject row,bool owner=false){var clone=J.Clone(row);if(kind=="project"&&!owner)clone.Remove(Field);return clone;}
 public static void Protect(JsonObject row,JsonObject? old,bool initialOwnerRestore=false){if(old is null&&initialOwnerRestore&&row[Field] is JsonArray restored){J.Require(restored.Count<=2000&&restored.ToJsonString().Length<=8000000&&restored.OfType<JsonObject>().Count()==restored.Count&&restored.OfType<JsonObject>().All(e=>J.S(e,"projectId")==J.S(row,"id")&&J.S(e,"id").Length is >0 and <=100&&new[]{"white","yellow","green"}.Contains(J.S(e,"clientStatus")))&&restored.OfType<JsonObject>().Select(e=>J.S(e,"id")).Distinct().Count()==restored.Count,"Invalid calendar backup metadata",400);return;}if(row[Field] is null&&old?[Field] is not null)row[Field]=old[Field]!.DeepClone();J.Require(JsonNode.DeepEquals(row[Field],old?[Field]),"Use Employee calendar to change calendar plans and client confirmation history",409);}
 public static void Map(WebApplication app,Func<HttpContext,Db,Task<AppUser>> current){
  foreach(string op in new[]{"report","change"})app.MapPost("/api/employee-calendar/"+op,async(HttpContext ctx,Db db)=>{var user=await current(ctx,db);var body=(await JsonNode.ParseAsync(ctx.Request.Body))?.AsObject()??new JsonObject();await using var c=await db.Open();if(op=="report"){var read=await db.Load(user.Workspace,c);return Results.Json(Report(read,new Policy(read,user),body));}await using var tx=(SqlTransaction)await c.BeginTransactionAsync();var before=await db.Load(user.Workspace,c,tx);var after=before.Copy();var result=Change(after,user,body);await db.Save(before,after,c,tx);result["revision"]=after.Revision;await tx.CommitAsync();return Results.Json(result);}).RequireAuthorization();
 }
}
