using MyProjectManagement;
using System.Text.Json.Nodes;
public static class HoursMinutesTests {
 public static void Run(){
  var old=new JsonObject{["actualHours"]=0.5m,["plannedHours"]=1.5m};var snapshot=old.ToJsonString();
  if(Amc.Hours(old,true)!=0.5m||Amc.Hours(old,false)!=1.5m||old.ToJsonString()!=snapshot)throw new Exception("Legacy decimal-hour durations must retain their actual amount and records");
  var shortRow=new JsonObject{["actualHours"]=0.33m};if(Math.Round(Amc.Hours(shortRow,true)*60)!=20)throw new Exception("Legacy 0.33 decimal hours must represent 20 whole minutes");
  var clock=new JsonObject{["actualStartTime"]="09:00",["actualEndTime"]="09:30",["actualBreakMinutes"]=0};if(Amc.Hours(clock,true)!=0.5m)throw new Exception("Thirty minute clock duration");
  if(Amc.MinuteHours(Enumerable.Range(0,3).Sum(_=>Amc.Hours(shortRow,true)))!=1m)throw new Exception("Three twenty minute entries must total one hour");
  Console.WriteLine("PASS H.MM storage compatibility: existing decimals unchanged, whole-minute readings, clock durations and minute carry totals.");
 }
}
