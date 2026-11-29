using MyProjectManagement;
using System.Text.Json.Nodes;
public static class TimesheetPermissionTests {
 static void Check(bool value,string label){if(!value)throw new Exception(label);}
 static void Deny(Action a){try{a();}catch(ApiError e)when(e.Status==403){return;}throw new Exception("Expected timesheet access denial");}
 public static void Run(){var s=new Snapshot{Id=Guid.NewGuid(),Owner=Guid.NewGuid()};Authority.Seed(s.Settings);s.Settings["rolePermissions"]=new JsonObject();
 foreach(var (id,role) in new[]{("pm","Project manager"),("cto","CTO"),("ceo","CEO"),("lead","Project lead"),("worker","ERP consultant")}){s.Members[id]=new JsonObject{["id"]=id,["name"]=id,["role"]=role,["active"]=true};s.Settings["rolePermissions"]![role]=new JsonObject{["viewAllProjects"]=true,["assignTasks"]=true};}
 s.Records["project:p"]=new JsonObject{["id"]="p",["code"]="PRJ1",["name"]="Test project"};s.Records["task:t"]=new JsonObject{["id"]="t",["project"]="p",["title"]="Test work",["allocations"]=new JsonArray(s.Members.Keys.Select(id=>(JsonNode)new JsonObject{["id"]="a-"+id,["assignee"]=id,["date"]=J.Today.ToString("yyyy-MM-dd"),["actualWorkDate"]=J.Today.ToString("yyyy-MM-dd"),["actualHours"]=2,["completionRemarks"]="Work done",["chargeType"]="Client"}).ToArray())};
 Policy User(string id)=>new(s,new AppUser(Guid.NewGuid(),s.Id,id+"@test.invalid","",false,id,false,false,0,null,""));
 var args=new JsonObject{["from"]=J.Today.ToString("yyyy-MM-dd"),["to"]=J.Today.ToString("yyyy-MM-dd"),["employee"]="all",["export"]=true};
 foreach(var id in new[]{"pm","cto","ceo"})Check(Timesheets.Report(s,User(id),args).Count==5,id+" sees all employees regardless of project ownership");
 foreach(var id in new[]{"lead","worker"}){Check(Timesheets.Report(s,User(id),args).Count==1,id+" sees only own work despite project/allocation rights");s.Settings["rolePermissions"]![User(id).Role]!["viewAllTimesheets"]=true;Check(Timesheets.Report(s,User(id),args).Count==1,"Forged all-timesheet role flag cannot broaden other roles");var forged=J.Clone(args);forged["employee"]="pm";Deny(()=>Timesheets.Report(s,User(id),forged));}
 s.Settings["rolePermissions"]!["ERP consultant"]!["exportTimesheets"]=false;Deny(()=>Timesheets.Report(s,User("worker"),args));Check(Timesheets.Rows(s,User("worker")).Count==1,"Export denial preserves own view");
 s.Settings["rolePermissions"]!["ERP consultant"]!["viewOwnTimesheets"]=false;Deny(()=>Timesheets.Report(s,User("worker"),args));Check(Timesheets.Rows(s,User("worker")).Count==0,"View denial removes projected timesheets");
 s.Settings["rolePermissions"]!["Project manager"]!["viewAllTimesheets"]=false;Check(Timesheets.Rows(s,User("pm")).Count==1,"All permission can be disabled for manager");
 s.Members["cto"]["active"]=false;Check(Timesheets.Rows(s,User("cto")).Count==0,"Inactive executive blocked");
 var owner=new Policy(s,new AppUser(s.Owner,s.Id,"owner@test.invalid","",true,null,false,false,0,null,""));Check(Timesheets.Report(s,owner,args).Count==5,"Owner retained");
 Console.WriteLine("PASS v62 timesheet permissions: own-only staff/lead, all PM/CTO/CEO, owner, permission revocation, inactive accounts, forged employee/role flags and independent export denial.");
 }
}
