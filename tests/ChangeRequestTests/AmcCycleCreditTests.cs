using MyProjectManagement;
using System.Text.Json.Nodes;
public static class AmcCycleCreditTests{
 static void Check(bool b,string m){if(!b)throw new Exception(m);}
 static void Deny(Action a){try{a();}catch(ApiError){return;}throw new Exception("Expected AMC credit rejection");}
 public static void Run(){
 var s=EmployeeLeaveTests.Setup(false,true);var user=EmployeeLeaveTests.Owner(s);var project=s.Records["project:p"];var row=s.Records.Where(x=>x.Key.StartsWith("task:")).SelectMany(x=>J.A(x.Value,"allocations")).Single();string id=J.S(row,"id"),date=J.S(row,"date");
 var leave=new JsonObject{["action"]="leave",["expectedRevision"]=s.Revision,["employeeId"]="one",["leaveFrom"]=date,["leaveTo"]=date,["leaveType"]="Annual Leave"};
 var result=EmployeeCalendar.Change(s,user,leave);
 row=s.Records.Where(x=>x.Key.StartsWith("task:")).SelectMany(x=>J.A(x.Value,"allocations")).Single();
 Check(J.S(row,"assignee")=="two"&&J.S(row,"id")==id&&J.S(row,"date")==date,"Available AMC secondary receives same schedule and ID");
 Check(J.S(J.A(result,"moves").Single(),"action")=="covered"&&EmployeeLeave.At(s,"one",date)!=null,"Leave and secondary cover saved together");
 var unavailable=EmployeeLeaveTests.Setup(false,true);var booked=unavailable.Records.Where(x=>x.Key.StartsWith("task:")).SelectMany(x=>J.A(x.Value,"allocations")).Single();string bookedDate=J.S(booked,"date");unavailable.Records["meeting:busy"]=new JsonObject{["id"]="busy",["project"]="p",["assignee"]="two",["date"]=bookedDate,["time"]="09:00",["duration"]=120,["type"]="Meeting",["title"]="Existing client visit"};
 var busyLeave=J.Clone(leave);busyLeave["leaveFrom"]=bookedDate;busyLeave["leaveTo"]=bookedDate;EmployeeCalendar.Change(unavailable,EmployeeLeaveTests.Owner(unavailable),busyLeave);
 var fallback=unavailable.Records.Where(x=>x.Key.StartsWith("task:")).SelectMany(x=>J.A(x.Value,"allocations")).Single();Check(J.S(fallback,"assignee")=="one"&&J.S(fallback,"date")!=bookedDate,"Busy secondary is not double booked; original employee moves after leave");
 var start=new DateOnly(J.Today.Year,J.Today.Month,1).AddMonths(-2);var middle=start.AddMonths(1);project["amc"]=new JsonObject{["id"]="c",["start"]=Amc.Date(start),["end"]=Amc.Date(start.AddMonths(4).AddDays(-1)),["cycle"]="monthly",["visits"]=1,["hours"]=2m,["staff"]=new JsonArray("one")};
 s.Records.Clear();s.Records["project:p"]=project;
 row=new JsonObject{["id"]="a",["assignee"]="one",["date"]=Amc.Date(middle),["actualWorkDate"]=Amc.Date(middle),["actualHours"]=3m,["plannedHours"]=3m,["workMode"]="Onsite",["amcContractId"]="c"};
 s.Records["task:actual"]=new JsonObject{["id"]="actual",["project"]="p",["typeId"]="amc",["title"]="Support",["allocations"]=new JsonArray(row)};
 var source=AmcCycleCredit.Sources(s,project).Single();var body=new JsonObject{["expectedRevision"]=s.Revision,["projectId"]="p",["contractId"]="c",["sourceKey"]=source.Key,["reason"]="Client requested missed visit coverage",["allocations"]=new JsonArray(new JsonObject{["cycleStart"]=Amc.Date(start),["visits"]=1,["hours"]=2m})};
 var stale=J.Clone(body);stale["expectedRevision"]=s.Revision-1;Deny(()=>AmcCycleCredit.Change(s.Copy(),user,stale));
 var noAccess=new AppUser(Guid.NewGuid(),s.Id,"one@test.invalid","",false,"one",false,false,0,null,"");Deny(()=>AmcCycleCredit.Report(s,noAccess,new JsonObject{["projectId"]="p"}));
 AmcCycleCredit.Change(s,user,body);var credits=AmcCycleCredit.Credits(s,project);
 Check(credits.Sum(x=>x.Hours)==3m&&credits.Sum(x=>x.Visits)==1,"Transfer conserves hours and visits");
 Check(credits.Single(x=>x.Cycle==Amc.Date(start)).Hours==2m&&credits.Single(x=>x.Cycle==Amc.Date(middle)).Hours==1m,"Previous cycle credited and residual remains source");
 Check(J.N(row,"actualHours")==3m&&J.S(row,"actualWorkDate")==Amc.Date(middle),"Actuals remain unchanged");
 var bad=J.Clone(body);J.A(bad,"allocations").First()["hours"]=4m;Deny(()=>AmcCycleCredit.Change(s.Copy(),user,bad));
 bad=J.Clone(body);J.A(bad,"allocations").First()["cycleStart"]=Amc.Date(start.AddMonths(3));Deny(()=>AmcCycleCredit.Change(s.Copy(),user,bad));
 var reduced=s.Copy();J.A(reduced.Records["task:actual"],"allocations").First()["actualHours"]=1m;Deny(()=>AmcCycleCredit.ValidateState(reduced,"p"));
 body["allocations"]=new JsonArray();AmcCycleCredit.Change(s,user,body);Check(AmcCycleCredit.Credits(s,project).Single().Hours==3m,"Clearing adjustment restores default credit");
 Check(AmcCycleCredit.AllowedDate(project,Amc.Date(middle),Amc.Date(start))&&!AmcCycleCredit.AllowedDate(project,Amc.Date(start),Amc.Date(start.AddMonths(3))),"Make-up stays in adjacent contract cycles");
 row["amcVisitId"]="makeup";row["amcCycleStart"]=Amc.Date(start);row["amcScheduledStaff"]=new JsonArray("one");
 AmcCycleCredit.ApproveCarryover(project,"makeup",Amc.Date(start),Amc.Date(middle),"workspace-owner","Client requested next cycle");
 Check(AmcCycleCredit.Sources(s,project).Single().Cycle==Amc.Date(start)&&AmcCycleCredit.Sources(s,project).Single().BaseVisits==1,"Approved adjacent-cycle make-up fulfills original obligation");
 var moved=EmployeeLeaveTests.Setup(false,true);var mc=moved.Records["project:p"]["amc"]!.AsObject();string original=J.S(mc,"start");var next=Amc.Periods(mc).Skip(1).First();var moveLeave=new JsonObject{["action"]="leave",["expectedRevision"]=moved.Revision,["employeeId"]="one",["leaveFrom"]=original,["leaveTo"]=Amc.Date(next.Start.AddDays(-1)),["leaveType"]="Annual Leave",["amcCoverMode"]="none"};
 EmployeeCalendar.Change(moved,EmployeeLeaveTests.Owner(moved),moveLeave);var movedRow=moved.Records.Where(x=>x.Key.StartsWith("task:")).SelectMany(x=>J.A(x.Value,"allocations")).Single();
 Check(J.S(movedRow,"date")!=original&&AmcCycleCredit.Approved(moved.Records["project:p"],movedRow)&&J.S(movedRow,"amcCycleStart")==original,"Leave moves single AMC visit to adjacent cycle and preserves original cycle credit");
 Console.WriteLine("PASS AMC secondary leave cover and cycle-credit transfer: stable IDs, conservation, unchanged actuals, capacity/adjacency guards, reset and actual-reduction protection.");
 }
}
