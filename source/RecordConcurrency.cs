using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Text;
namespace MyProjectManagement;
// Compare only touched records; never retry a stale whole-workspace snapshot.
public static class RecordConcurrency {
 public static string Version(JsonNode? value){
  JsonNode? Canonical(JsonNode? n)=>n switch {JsonObject o=>new JsonObject(o.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>new KeyValuePair<string,JsonNode?>(x.Key,Canonical(x.Value)))),JsonArray a=>new JsonArray(a.Select(Canonical).ToArray()),_=>n?.DeepClone()};
  return value is null?"":Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical(value)!.ToJsonString())));
 }
 public static JsonObject Versions(Snapshot s,IEnumerable<string> keys){var result=new JsonObject();foreach(string key in keys.Distinct())result[key]=Version(s.Records.GetValueOrDefault(key));return result;}
 public static void Check(Snapshot s,JsonObject args,string method){
  if(s.Revision==(long)J.N(args,"expected_revision",-1))return;
  var changes=args["changes"] as JsonObject;
  J.Require(method=="erp_commit"&&changes is not null&&changes["settings"] is null&&!J.A(changes,"members").Any()&&args["expectedRecordVersions"] is JsonObject,"CONFLICT: shared records changed. Reload before saving",409);
  var versions=args["expectedRecordVersions"]!.AsObject();
  foreach(var row in J.A(changes!,"records")){
   string kind=J.S(row,"kind"),key=kind+":"+J.S(row,"id");
   J.Require(new[]{"task","meeting","activity"}.Contains(kind)&&versions.ContainsKey(key)&&J.S(versions,key)==Version(s.Records.GetValueOrDefault(key)),"CONFLICT: this work record changed. Reload and review it before saving; your entered values have been kept",409);
  }
 }
}
