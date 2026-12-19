using MyProjectManagement;
using System.Text.Json.Nodes;
public static class CentralCalendarTests {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static AppUser User(Snapshot s,string id)=>new(Guid.NewGuid(),s.Id,id+"@test.invalid","",false,id,false,false,0,null,"");
 static JsonObject Query()=>new(){["from"]=Amc.Date(J.Today),["to"]=Amc.Date(J.Today.AddDays(25)),["projectId"]="p"};
 static List<JsonObject> Entries(Snapshot s,AppUser u)=>J.A(EmployeeCalendar.Report(s,new Policy(s,u),Query(),displayActualDates:true),"entries").ToList();
 static JsonObject One(Snapshot s,AppUser u)=>Entries(s,u).First(e=>e["staff"]!.AsArray().Any(id=>id!.ToString()=="one"));
 static JsonObject Edit(Snapshot s,JsonObject e){var body=new JsonObject{["action"]="save",["expectedRevision"]=s.Revision,["id"]=J.S(e,"id"),["projectId"]="p",["from"]=Query()["from"]!.DeepClone(),["to"]=Query()["to"]!.DeepClone()};foreach(string key in new[]{"companyId","module","activityId","date","start","end","staff","mode","charge","notes"})body[key]=e[key]?.DeepClone();return body;}
 public static void Run(){
  var s=EmployeeLeaveTests.Setup();var owner=EmployeeLeaveTests.Owner(s);var employee=User(s,"one");var e=One(s,owner);s.Records["project:p"][EmployeeCalendar.Field]=new JsonArray(e.DeepClone());
  var body=Edit(s,e);body["start"]="13:00";body["end"]="15:00";body["notes"]="Revised instructions";EmployeeCalendar.Change(s,owner,body);
  var row=J.A(s.Records["task:t"],"allocations").First();Check(J.S(row,"plannedStartTime")=="13:00"&&J.S(row,"instructions")=="Revised instructions","Any pushed time/instructions edit immediately updates daily task");
  var managerView=One(s,owner);var ownView=One(s,employee);foreach(string key in new[]{"date","start","end","notes","mode","charge"})Check(J.S(managerView,key)==J.S(ownView,key),"Manager/employee parity: "+key);Check(!J.B(managerView,"needsPush")&&!J.B(ownView,"needsPush"),"Both calendars show synchronized work");
  var stored=J.A(s.Records["project:p"],EmployeeCalendar.Field).First();stored["date"]=Amc.Date(J.Today.AddDays(20));stored["notes"]="Legacy unpushed draft";stored["draftChanged"]=true;row["instructions"]="Employee updated remarks";
  managerView=One(s,owner);ownView=One(s,employee);Check(J.S(managerView,"notes")=="Employee updated remarks"&&J.S(managerView,"date")==J.S(ownView,"date")&&J.S(ownView,"notes")==J.S(managerView,"notes"),"Legacy draft cannot make manager calendar differ from saved employee work");Check(J.S(stored,"notes")=="Legacy unpushed draft","Read projection preserves legacy draft history");
  row["status"]="In progress";Check(J.S(One(s,owner),"allocationStatus")=="In progress"&&J.S(One(s,employee),"allocationStatus")=="In progress","Both viewers show current activity status");row["status"]="Planned";
  AllocationDeletion.Delete(s,new Policy(s,owner),new JsonObject{["expectedRevision"]=s.Revision,["taskId"]="t",["allocationId"]=J.S(row,"id"),["reason"]="Client cancelled"});Check(J.B(One(s,owner),"cancelled")&&J.B(One(s,employee),"cancelled"),"Cancellation reflected in manager and former employee calendar");try{Entries(s,User(s,"third"));throw new Exception("Unrelated employee gained project access");}catch(ApiError error)when(error.Status==403){}
  var shared=EmployeeLeaveTests.Setup(true);var sharedOwner=EmployeeLeaveTests.Owner(shared);var first=One(shared,sharedOwner);var task=shared.Records["task:t"];var one=J.A(task,"allocations").First(a=>J.S(a,"assignee")=="one");var two=J.A(task,"allocations").First(a=>J.S(a,"assignee")=="two");first["links"]=new JsonArray(J.A(task,"allocations").Select(a=>(JsonNode)new JsonObject{["taskId"]="t",["allocationId"]=J.S(a,"id")}).ToArray());first["staff"]=new JsonArray("one","two");shared.Records["project:p"][EmployeeCalendar.Field]=new JsonArray(first.DeepClone());
  task["allocations"]=new JsonArray(two.DeepClone());var survivors=Entries(shared,sharedOwner);Check(survivors.Any(x=>!J.B(x,"cancelled")&&x["staff"]!.AsArray().Any(id=>id!.ToString()=="two"))&&!survivors.Any(x=>x["staff"]!.AsArray().Any(id=>id!.ToString()=="one")),"Partial cancellation retains colleague without stale cancelled team card");
  Console.WriteLine("PASS central calendar: immediate pushed time/instruction saves, manager/employee parity, legacy-draft isolation, live status, shared cancellation and unrelated-employee privacy.");
 }
}
