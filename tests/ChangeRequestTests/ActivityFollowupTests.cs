using MyProjectManagement;
using System.Text.Json.Nodes;
public static class ActivityFollowupTests {
 static void Deny(Action a){try{a();}catch(ApiError e)when(e.Status==400){return;}throw new Exception("Expected next-session validation error");}
 public static void Run(){
  string next=J.Today.AddDays(1).ToString("yyyy-MM-dd");
  var row=new JsonObject{["status"]="In progress",["nextSessionDate"]=next,["nextTime"]="00:00",["nextUnits"]=0.625m,["actualWorkDate"]=J.Today.ToString("yyyy-MM-dd")};
  ActivityFollowup.Validate(row,null); // 2.5 hours, fractional legacy storage unit.
  var invalid=J.Clone(row);invalid["nextUnits"]=0;Deny(()=>ActivityFollowup.Validate(invalid,row));invalid["nextUnits"]=2.01;Deny(()=>ActivityFollowup.Validate(invalid,row));
  invalid=J.Clone(row);invalid["nextSessionDate"]=J.Today.AddDays(-1).ToString("yyyy-MM-dd");Deny(()=>ActivityFollowup.Validate(invalid,row));
  invalid=J.Clone(row);invalid["nextTime"]="bad";Deny(()=>ActivityFollowup.Validate(invalid,row));
  invalid=J.Clone(row);invalid["status"]="Awaiting client confirmation";invalid["nextUnits"]=1;Deny(()=>ActivityFollowup.Validate(invalid,row));
  invalid["nextSessionDate"]="";ActivityFollowup.Validate(invalid,row);
  var legacy=J.Clone(row);legacy["nextSessionDate"]="2020-01-01";ActivityFollowup.Validate(J.Clone(legacy),legacy); // Unchanged historical reminders are retained.
  invalid=J.Clone(row);invalid["followupDate"]="not-a-date";Deny(()=>ActivityFollowup.Validate(invalid,row));
  var aggregate=J.Clone(row);aggregate["status"]="Awaiting client confirmation";aggregate["allocations"]=new JsonArray(new JsonObject());ActivityFollowup.Validate(aggregate,null,true); // Other employee's reminder remains on task summary.
  Console.WriteLine("PASS v61 follow-up validation: fractional hours, date/range/status checks, reminders, aggregate team scope and legacy preservation.");
 }
}
