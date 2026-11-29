using System.Text.Json.Nodes;
namespace MyProjectManagement;
// Existing next-session fields store half-day units; the shared editor presents hours.
public static class ActivityFollowup {
 public static void Validate(JsonObject row,JsonObject? old,bool aggregate=false) {
  bool changed=new[]{"nextSessionDate","nextUnits","nextTime"}.Any(k=>!JsonNode.DeepEquals(row[k],old?[k]));
  if(changed&&J.S(row,"nextSessionDate")!="") {
   var date=J.Day(J.S(row,"nextSessionDate"));
   J.Require(date>=J.Today,"Confirmed next session cannot be in the past",400);
   if(J.S(row,"actualWorkDate")!="")J.Require(date>=J.Day(J.S(row,"actualWorkDate")),"Next session must follow the activity date",400);
   J.Require(J.N(row,"nextUnits") is >=0.0025m and <=2m,"Next session hours must be between 0.01 and 8",400);
   J.Minute(J.S(row,"nextTime"));
   J.Require(aggregate&&J.A(row,"allocations").Any()||!new[]{"Completed","Awaiting client confirmation","Open — update manager later"}.Contains(J.S(row,"status")),"Clear the confirmed next session for this status",400);
  }
  if(J.S(row,"followupDate")!=""&&J.S(row,"followupDate")!=J.S(old,"followupDate"))J.Day(J.S(row,"followupDate"));
 }
}
