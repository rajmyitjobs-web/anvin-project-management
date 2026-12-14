using System.Text.Json.Nodes;
namespace MyProjectManagement;
// Shared confirmed-schedule checks. Baseline tasks and retained proposals never reserve time.
public static class ScheduleConflicts {
 public sealed record Hit(JsonObject Task,JsonObject Row,bool Meeting);
 public static Hit? First(Snapshot s,string employee,string date,int from,int to,HashSet<string>? except=null){
  var leave=EmployeeLeave.At(s,employee,date);if(leave is not null)return new(leave,leave,true);
  foreach(var task in s.Records.Where(x=>x.Key.StartsWith("task:")).Select(x=>x.Value))foreach(var a in J.A(task,"allocations")){
   if(J.S(a,"assignee")!=employee||J.S(a,"date")!=date||except?.Contains(J.S(a,"id"))==true||J.B(a,"completionOnly")||Amc.Hours(a,false)<=0)continue;
   int start=AmcSchedule.Minute(J.S(a,"plannedStartTime")),end=AmcSchedule.Minute(J.S(a,"plannedEndTime"));if(start<0||end<=start||from<end&&start<to)return new(task,a,false);
  }
  var day=J.Day(date).ToDateTime(TimeOnly.MinValue);var begin=day.AddMinutes(from);var finish=day.AddMinutes(to);
  foreach(var m in s.Records.Where(x=>x.Key.StartsWith("meeting:")).Select(x=>x.Value)){
   if(J.S(m,"calendarSource")=="daily-allocation"||J.S(m,"assignee")!=employee||except?.Contains(J.S(m,"id"))==true||!DateOnly.TryParseExact(J.S(m,"date"),"yyyy-MM-dd",out var md))continue;
   if(J.B(m,"hoursOnly")||J.B(m,"allDay")){if(md==J.Day(date))return new(m,m,true);continue;}
   int minute=AmcSchedule.Minute(J.S(m,"time"));if(minute<0)continue;var other=md.ToDateTime(TimeOnly.MinValue).AddMinutes(minute);if(other<finish&&other.AddMinutes((double)J.N(m,"duration"))>begin)return new(m,m,true);
  }return null;
 }
 public static string Message(Snapshot s,Policy policy,Hit hit){var a=hit.Row;if(EmployeeLeave.Is(a))return J.S(s.Members.GetValueOrDefault(J.S(a,"assignee")),"name")+" is on "+J.S(a,"title")+" on "+J.S(a,"date")+". Choose another date or employee.";string pid=J.S(hit.Task,"project");var project=s.Records.GetValueOrDefault("project:"+pid);bool readable=policy.Read(hit.Meeting?"meeting":"task",hit.Task)||policy.Can("assignTasks",pid)&&policy.ProjectScope(pid);string employee=J.S(s.Members.GetValueOrDefault(J.S(a,"assignee")),"name");string projectName=readable?string.Join(" · ",new[]{J.S(project,"code"),J.S(project,"name")}.Where(x=>x!="")):"Another project";string work=readable?(J.S(a,"subject")!=""?J.S(a,"subject"):J.S(hit.Task,"title")):"Allocated work";string date=J.S(a,"date"),start=J.S(a,hit.Meeting?"time":"plannedStartTime"),end=J.S(a,"plannedEndTime");string timing="Untimed work — reserves this day";
  if(hit.Meeting&&AmcSchedule.Minute(start)>=0&&!J.B(a,"hoursOnly")&&!J.B(a,"allDay")){var dt=J.Day(date).ToDateTime(TimeOnly.MinValue).AddMinutes(AmcSchedule.Minute(start));timing=$"{start} – {dt.AddMinutes((double)J.N(a,"duration")):HH:mm}";}
  else if(!hit.Meeting&&AmcSchedule.Minute(start)>=0&&AmcSchedule.Minute(end)>AmcSchedule.Minute(start))timing=$"{start} – {end}";
  return $"Employee is already scheduled: {employee} | {projectName} | {work} | {date} | {timing} (Qatar). Choose another date, time or employee.";
 }
 public static void ValidateChanges(Snapshot s,Policy policy,Dictionary<string,JsonObject> before){foreach(var task in s.Records.Where(x=>x.Key.StartsWith("task:")).Select(x=>x.Value))foreach(var a in J.A(task,"allocations")){
  string key="task:"+J.S(task,"id")+":"+J.S(a,"id");if(before.TryGetValue(key,out var old)&&new[]{"assignee","date","plannedHours","plannedStartTime","plannedEndTime","plannedBreakMinutes"}.All(k=>JsonNode.DeepEquals(old[k],a[k])))continue;
  var leave=EmployeeLeave.At(s,J.S(a,"assignee"),J.S(a,"date"));if(leave is not null)throw new ApiError(409,Message(s,policy,new Hit(leave,leave,true)));
  if(J.B(a,"completionOnly")||Amc.Hours(a,false)<=0)continue;
  int start=AmcSchedule.Minute(J.S(a,"plannedStartTime")),end=AmcSchedule.Minute(J.S(a,"plannedEndTime"));if(start<0||end<=start){start=0;end=1440;}
  var hit=First(s,J.S(a,"assignee"),J.S(a,"date"),start,end,new HashSet<string>((policy.CalendarBatchExclusions??[]).Append(J.S(a,"id"))));if(hit is not null)throw new ApiError(409,Message(s,policy,hit));
 }}
}
