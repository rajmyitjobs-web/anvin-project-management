using System.Text.Json.Nodes;
namespace MyProjectManagement;
// Explicit calendar plans reserve tentative time; untouched project/AMC proposals do not.
public static class CalendarBookingSlots {
 public static ScheduleConflicts.Hit? First(Snapshot s,string employee,string date,int start,int end,HashSet<string>? except=null,string project="",string entryId=""){
  var confirmed=ScheduleConflicts.First(s,employee,date,start,end,except);if(confirmed is not null)return confirmed;
  foreach(var pair in s.Records.Where(x=>x.Key.StartsWith("project:")))foreach(var e in J.A(pair.Value,EmployeeCalendar.Field)){
   string pid=J.S(pair.Value,"id");if(pid==project&&J.S(e,"id")==entryId||J.B(e,"deleted")||J.B(e,"cancelled")||J.A(e,"links").Any()||!J.A(e,"history").Any(h=>J.S(h,"action") is "save" or "postpone")||J.S(e,"source") is not ("manual" or "project")||J.S(e,"date")!=date||e["staff"] is not JsonArray staff||!staff.Any(id=>id?.ToString()==employee))continue;
   int from=AmcSchedule.Minute(J.S(e,"start")),to=AmcSchedule.Minute(J.S(e,"end"));if(from<0||to<=from||!(start<to&&from<end))continue;
   return new(new JsonObject{["project"]=pid,["title"]="Calendar plan · "+J.S(e,"activity")},new JsonObject{["assignee"]=employee,["date"]=date,["plannedStartTime"]=J.S(e,"start"),["plannedEndTime"]=J.S(e,"end")},false);
  }return null;
 }
 public static JsonObject? Suggest(Snapshot s,IEnumerable<string> employees,string date,int duration,HashSet<string>? except=null,string project="",string entryId=""){
  var people=employees.Distinct().ToArray();if(people.Length==0||duration<=0||duration>570||WorkingCalendar.Weekend(J.Day(date)))return null;
  int cursor=510;while(cursor+duration<=1080){int next=cursor;foreach(string employee in people){var hit=First(s,employee,date,cursor,cursor+duration,except,project,entryId);if(hit is null)continue;var row=hit.Row;if(EmployeeLeave.Is(row)||J.B(row,"hoursOnly")||J.B(row,"allDay"))return null;int finish=hit.Meeting?(J.Day(J.S(row,"date")).DayNumber-J.Day(date).DayNumber)*1440+AmcSchedule.Minute(J.S(row,"time"))+(int)Math.Ceiling(J.N(row,"duration")):AmcSchedule.Minute(J.S(row,"plannedEndTime"));if(finish<=cursor)return null;next=Math.Max(next,finish);}
   if(next==cursor)return new(){["start"]=$"{cursor/60:00}:{cursor%60:00}",["end"]=$"{(cursor+duration)/60:00}:{(cursor+duration)%60:00}",["hours"]=duration/60m};cursor=next;
  }return null;
 }
}
