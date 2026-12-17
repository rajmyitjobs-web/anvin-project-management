using MyProjectManagement;
using System.Text.Json.Nodes;
public static class WeekendScheduleTests {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Deny(Action action){try{action();}catch(ApiError e){Check(e.Message.Contains("weekend"),"Weekend error explains the date rule: "+e.Message);return;}throw new Exception("Weekend scheduling was accepted");}
 static JsonObject Record(JsonObject row,string kind)=>new(){["records"]=new JsonArray(new JsonObject{["kind"]=kind,["id"]=J.S(row,"id"),["payload"]=row})};
 public static void Run(){
  foreach(string testDate in new[]{"2027-01-01","2027-01-09","2027-01-23"})Deny(()=>WorkingCalendar.ScheduleDate(testDate));
  foreach(string testDate in new[]{"2027-01-02","2027-01-16","2027-01-30","2027-01-03"})WorkingCalendar.ScheduleDate(testDate);
  WorkingCalendar.ScheduleSpan("2027-01-07",1380,1440);Deny(()=>WorkingCalendar.ScheduleSpan("2027-01-07",1380,1470));
  var s=EmployeeLeaveTests.Setup();var owner=EmployeeLeaveTests.Owner(s);var old=s.Records["task:t"];var friday=J.Day(J.S(J.A(old,"allocations").First(),"date")).AddDays(1);string date=Amc.Date(friday);
  var task=J.Clone(old);J.A(task,"allocations").First()["date"]=date;Deny(()=>new Policy(s,owner).Apply(Record(task,"task")));
  // Existing weekend work remains editable without reserving a new slot.
  J.A(old,"allocations").First()["date"]=date;task=J.Clone(old);J.A(task,"allocations").First()["instructions"]="Historical clarification";new Policy(s,owner).Apply(Record(task,"task"));
  var historical=J.Clone(task);J.A(historical,"allocations").First()["actualHours"]=1m;WorkingCalendar.Task(historical,task);
  task=J.Clone(s.Records["task:t"]);J.A(task,"allocations").First()["assignee"]="two";Deny(()=>new Policy(s,owner).Apply(Record(task,"task")));
  var meeting=new JsonObject{["id"]="weekend-meeting",["project"]="p",["assignee"]="two",["date"]=date,["time"]="13:00",["duration"]=60};Deny(()=>new Policy(s,owner).Apply(Record(meeting,"meeting")));
  var calendar=new JsonObject{["action"]="save",["expectedRevision"]=s.Revision,["projectId"]="p",["companyId"]="",["module"]="General",["activityId"]="work",["date"]=date,["start"]="13:00",["end"]="14:00",["staff"]=new JsonArray("two"),["mode"]="Offsite",["charge"]="Internal",["notes"]="Support"};Deny(()=>EmployeeCalendar.Change(s.Copy(),owner,calendar));
  var report=EmployeeCalendar.Report(s,new Policy(s,owner),new JsonObject{["from"]=date,["to"]=date});var entry=J.A(report,"entries").First();Deny(()=>EmployeeCalendar.Change(s.Copy(),owner,new JsonObject{["action"]="move",["expectedRevision"]=s.Revision,["projectId"]="p",["id"]=J.S(entry,"id"),["targetDate"]=date,["from"]=date,["to"]=date}));
  s=EmployeeLeaveTests.Setup(false,true);owner=EmployeeLeaveTests.Owner(s);var project=s.Records["project:p"];var c=project["amc"]!;Deny(()=>AmcSchedule.Save(s,new Policy(s,owner),new JsonObject{["expectedRevision"]=s.Revision,["projectId"]="p",["contractId"]=J.S(c,"id"),["cycleStart"]=J.S(c,"start"),["visitIndex"]=0,["date"]=date,["start"]="09:00",["end"]="11:00",["staff"]=new JsonArray(new JsonObject{["id"]="one"}),["reason"]="Client request"}));
  Console.WriteLine("PASS weekend scheduling: ordinal Saturdays, overnight boundary, task/employee changes, meetings, calendar creation/moves and AMC save blocked; legacy work retained.");
 }
}
