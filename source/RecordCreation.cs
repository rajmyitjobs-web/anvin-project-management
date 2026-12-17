using System.Text.Json.Nodes;
namespace MyProjectManagement;
// Persist creation order in existing JSON payloads; never guess dates for historical rows.
public static class RecordCreation {
 static readonly string[] Children=["allocations","companies","businessUnits","implementationPlanRows"];
 static string Key(JsonObject row)=>J.S(row,"id") is string id&&id!=""?id:J.S(row,"name");
 static void Row(JsonObject? before,JsonObject after,ref long sequence){
 if(before is null)after["createdAt"]=new DateTimeOffset(sequence++,TimeSpan.Zero).ToString("O");
 else if(before["createdAt"] is not null)after["createdAt"]=before["createdAt"]!.DeepClone();
 else after.Remove("createdAt");
 foreach(string key in Children)Rows(before?[key] as JsonArray,after[key] as JsonArray,ref sequence);
 }
 static void Rows(JsonArray? before,JsonArray? after,ref long sequence){if(after is null)return;var old=(before??new JsonArray()).OfType<JsonObject>().Where(r=>Key(r)!="").GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First());foreach(var row in after.OfType<JsonObject>()){string id=Key(row);if(id!="")Row(old.GetValueOrDefault(id),row,ref sequence);}}
 public static void Stamp(Snapshot before,Snapshot after,DateTimeOffset? now=null){long sequence=(now??DateTimeOffset.UtcNow).UtcTicks;foreach(var (key,row) in after.Records)Row(before.Records.GetValueOrDefault(key),row,ref sequence);foreach(var (key,row) in after.Members)Row(before.Members.GetValueOrDefault(key),row,ref sequence);foreach(string key in new[]{"moduleMaster","activityMaster","activityTypes","customers","roleMaster","industryMaster","publicHolidays"})Rows(before.Settings[key] as JsonArray,after.Settings[key] as JsonArray,ref sequence);}
}
