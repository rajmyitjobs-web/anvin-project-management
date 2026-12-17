using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
namespace MyProjectManagement;
public static class IndustryMaster {
 public static void Catalog(JsonArray next,JsonArray before){
  var rows=next.OfType<JsonObject>().ToList();J.Require(rows.Count==next.Count&&rows.Count<=5000,"Invalid industry catalog",400);
  foreach(var row in rows)foreach(var key in new[]{"id","code","name"})J.Require(row[key] is JsonValue text&&text.TryGetValue<string>(out _),"Industry ID, code and name are required text",400);
  foreach(var key in new[]{"id","code","name"})J.Require(rows.Select(r=>J.S(r,key).Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count()==rows.Count,"Industry IDs, codes and names must be unique",400);
  foreach(var row in rows)J.Require(Regex.IsMatch(J.S(row,"id"),"^[A-Za-z0-9_-]{1,100}$")&&Regex.IsMatch(J.S(row,"code"),"^[A-Za-z0-9_-]{1,50}$")&&J.S(row,"name")==J.S(row,"name").Trim()&&J.S(row,"name").Length is >0 and <=100&&row["active"] is JsonValue v&&v.TryGetValue<bool>(out _),"Enter industry code (letters/numbers/underscore/hyphen, 50 max), name (100 max) and status",400);
  foreach(var row in before.OfType<JsonObject>())J.Require(rows.Any(r=>J.S(r,"id")==J.S(row,"id")),"Deactivate industries instead of deleting them; customer links must be retained",400);
 }
 public static void Customers(JsonArray next,JsonArray before,JsonArray industries){foreach(var row in next.OfType<JsonObject>()){
  var old=before.OfType<JsonObject>().FirstOrDefault(c=>J.S(c,"id")==J.S(row,"id"));if(!row.ContainsKey("industryId")&&old?["industryId"] is {} previous)row["industryId"]=previous.DeepClone();
  J.Require(row["industryId"] is null||row["industryId"] is JsonValue value&&value.TryGetValue<string>(out _),"Invalid customer industry",400);
  string id=J.S(row,"industryId");if(id==""||id==J.S(before.OfType<JsonObject>().FirstOrDefault(c=>J.S(c,"id")==J.S(row,"id")),"industryId"))continue;
  J.Require(industries.OfType<JsonObject>().Any(i=>J.S(i,"id")==id&&J.B(i,"active",true)),"Select an active industry from Industry master",400);
 }}
 public static string CustomerName(Snapshot state,string customerId){string id=J.S(J.A(state.Settings,"customers").FirstOrDefault(c=>J.S(c,"id")==customerId),"industryId");return J.S(J.A(state.Settings,"industryMaster").FirstOrDefault(i=>J.S(i,"id")==id),"name");}
 public static void Project(Snapshot state,JsonObject row,JsonObject? old){var customer=J.A(state.Settings,"customers").FirstOrDefault(c=>J.S(c,"id")==J.S(row,"customerId"));string id=J.S(customer,"industryId");var industry=J.A(state.Settings,"industryMaster").FirstOrDefault(i=>J.S(i,"id")==id);if(industry is not null){row["industry"]=J.S(industry,"name");row["industryId"]=id;}else if(old is null||J.S(row,"customerId")!=J.S(old,"customerId")||J.S(old,"industryId")!=""){row["industry"]="";row["industryId"]="";}else{row["industry"]=old["industry"]?.DeepClone()??JsonValue.Create("");if(old["industryId"] is null)row.Remove("industryId");else row["industryId"]=old["industryId"]!.DeepClone();}}
 public static void Settings(JsonObject before,JsonObject after){if(after["industryMaster"] is null)after["industryMaster"]=before["industryMaster"]?.DeepClone()??new JsonArray();J.Require(after["industryMaster"] is JsonArray,"Invalid industry catalog",400);Catalog(after["industryMaster"]!.AsArray(),before["industryMaster"] as JsonArray??new JsonArray());Customers(after["customers"] as JsonArray??new JsonArray(),before["customers"] as JsonArray??new JsonArray(),after["industryMaster"]!.AsArray());}
}
