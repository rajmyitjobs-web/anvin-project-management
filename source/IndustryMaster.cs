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
 // Legacy industryId remains the first tag for compatibility with older clients.
 public static List<string> Ids(JsonNode? row)=>row?["industryIds"] is JsonArray ids?ids.Select(i=>i?.ToString()??"").Where(i=>i!="").Distinct().ToList():J.S(row,"industryId") is var id&&id!=""?[id]:[];
 public static void Customers(JsonArray next,JsonArray before,JsonArray industries){foreach(var row in next.OfType<JsonObject>()){
  var old=before.OfType<JsonObject>().FirstOrDefault(c=>J.S(c,"id")==J.S(row,"id"));var previous=Ids(old);List<string> ids;
  if(row.ContainsKey("industryIds")){
   J.Require(row["industryIds"] is JsonArray,"Customer industries must be a list",400);var tags=row["industryIds"]!.AsArray();
   J.Require(tags.Count<=5000&&tags.All(i=>i is JsonValue v&&v.TryGetValue<string>(out var text)&&!string.IsNullOrWhiteSpace(text)),"Invalid customer industries",400);
   ids=tags.Select(i=>i!.GetValue<string>()).ToList();J.Require(ids.Distinct().Count()==ids.Count,"Select each industry only once",400);
  }else{
   J.Require(row["industryId"] is null||row["industryId"] is JsonValue value&&value.TryGetValue<string>(out _),"Invalid customer industry",400);
   ids=!row.ContainsKey("industryId")||J.S(row,"industryId")==J.S(old,"industryId")?previous:J.S(row,"industryId")==""?[]:[J.S(row,"industryId")];
  }
  foreach(string id in ids)J.Require(previous.Contains(id)||industries.OfType<JsonObject>().Any(i=>J.S(i,"id")==id&&J.B(i,"active",true)),"Select active industries from Industry master",400);
  row["industryIds"]=new JsonArray(ids.Select(id=>(JsonNode)JsonValue.Create(id)!).ToArray());row["industryId"]=ids.FirstOrDefault()??"";
 }}
 public static string CustomerName(Snapshot state,string customerId){var customer=J.A(state.Settings,"customers").FirstOrDefault(c=>J.S(c,"id")==customerId);return string.Join(", ",Ids(customer).Select(id=>J.S(J.A(state.Settings,"industryMaster").FirstOrDefault(i=>J.S(i,"id")==id),"name")).Where(name=>name!=""));}
 public static void Project(Snapshot state,JsonObject row,JsonObject? old){var customer=J.A(state.Settings,"customers").FirstOrDefault(c=>J.S(c,"id")==J.S(row,"customerId"));var ids=Ids(customer);
  if(ids.Count>0){row["industry"]=CustomerName(state,J.S(row,"customerId"));row["industryId"]=ids[0];row["industryIds"]=new JsonArray(ids.Select(id=>(JsonNode)JsonValue.Create(id)!).ToArray());}
  else if(old is null||J.S(row,"customerId")!=J.S(old,"customerId")||Ids(old).Count>0){row["industry"]="";row["industryId"]="";row["industryIds"]=new JsonArray();}
  else{row["industry"]=old["industry"]?.DeepClone()??JsonValue.Create("");if(old["industryId"] is null)row.Remove("industryId");else row["industryId"]=old["industryId"]!.DeepClone();if(old["industryIds"] is null)row.Remove("industryIds");else row["industryIds"]=old["industryIds"]!.DeepClone();}
 }
 public static void Settings(JsonObject before,JsonObject after){if(after["industryMaster"] is null)after["industryMaster"]=before["industryMaster"]?.DeepClone()??new JsonArray();J.Require(after["industryMaster"] is JsonArray,"Invalid industry catalog",400);Catalog(after["industryMaster"]!.AsArray(),before["industryMaster"] as JsonArray??new JsonArray());Customers(after["customers"] as JsonArray??new JsonArray(),before["customers"] as JsonArray??new JsonArray(),after["industryMaster"]!.AsArray());}
}
