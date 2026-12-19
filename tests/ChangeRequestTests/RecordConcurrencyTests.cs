using MyProjectManagement;
using System.Text.Json.Nodes;
public static class RecordConcurrencyTests {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Deny(Action action){try{action();}catch(ApiError e)when(e.Status==409){return;}throw new Exception("Expected record conflict");}
 public static void Run(){
  var s=EmployeeLeaveTests.Setup();var owner=EmployeeLeaveTests.Owner(s);var policy=new Policy(s,owner);var view=policy.Visible();string original=J.S(view["recordVersions"],"task:t");Check(original!="","Load supplies original task version");
  var t=J.Clone(s.Records["task:t"]);var row=J.A(t,"allocations").First();row["actualSavedBy"]=policy.Actor;row["actualHours"]=1m;row["actualWorkDate"]=Amc.Date(J.Today);row["completionRemarks"]="Support delivered";row["status"]="In progress";t["followupNote"]="Support delivered";
  var body=new JsonObject{["expected_revision"]=s.Revision,["expectedRecordVersions"]=new JsonObject{["task:t"]=original,["activity:new-log"]=""},["changes"]=new JsonObject{["records"]=new JsonArray(new JsonObject{["kind"]="task",["id"]="t",["payload"]=t},new JsonObject{["kind"]="activity",["id"]="new-log",["payload"]=new JsonObject{["id"]="new-log",["who"]=policy.Actor,["project"]="p",["text"]="Updated actuals"}})}};
  s.Revision++;s.Records["activity:other-team"]=new JsonObject{["id"]="other-team",["text"]="Another project saved"};RecordConcurrency.Check(s,body,"erp_commit");policy.Apply(body["changes"]!.AsObject());Check(J.N(J.A(s.Records["task:t"],"allocations").First(),"actualHours")==1&&s.Records.ContainsKey("activity:other-team"),"Actual save accepts unrelated revision and preserves other team's records");
  Deny(()=>RecordConcurrency.Check(s,body,"erp_commit"));
  var missing=J.Clone(body);missing.Remove("expectedRecordVersions");Deny(()=>RecordConcurrency.Check(s,missing,"erp_commit"));
  var deleted=s.Copy();deleted.Records.Remove("task:t");Deny(()=>RecordConcurrency.Check(deleted,body,"erp_commit"));
  var settings=J.Clone(body);settings["changes"]!["settings"]=new JsonObject();Deny(()=>RecordConcurrency.Check(s,settings,"erp_commit"));Deny(()=>RecordConcurrency.Check(s,body,"erp_update_activity_master"));
  var members=J.Clone(body);members["changes"]!["members"]=new JsonArray(new JsonObject{["id"]="one"});Deny(()=>RecordConcurrency.Check(s,members,"erp_commit"));
  var unrelated=s.Copy();var versions=RecordConcurrency.Versions(unrelated,["task:t","activity:collision"]);var create=new JsonObject{["expected_revision"]=s.Revision-1,["expectedRecordVersions"]=versions,["changes"]=new JsonObject{["records"]=new JsonArray(new JsonObject{["kind"]="activity",["id"]="collision",["payload"]=new JsonObject()})}};RecordConcurrency.Check(unrelated,create,"erp_commit");unrelated.Records["activity:collision"]=new JsonObject{["id"]="collision"};Deny(()=>RecordConcurrency.Check(unrelated,create,"erp_commit"));
  Check(RecordConcurrency.Version(JsonNode.Parse("{\"a\":1,\"b\":2}"))==RecordConcurrency.Version(JsonNode.Parse("{\"b\":2,\"a\":1}")),"Version stable across JSON object ordering");
  var unauthorized=s.Copy();var outsider=new AppUser(Guid.NewGuid(),s.Id,"","",false,"third",false,false,0,null,"");var changed=J.Clone(unauthorized.Records["task:t"]);changed["followupNote"]="Unauthorized";try{new Policy(unauthorized,outsider).Apply(new JsonObject{["records"]=new JsonArray(new JsonObject{["kind"]="task",["id"]="t",["payload"]=changed})});throw new Exception("Expected permission denial");}catch(ApiError){}
  Console.WriteLine("PASS record concurrency: actual save across unrelated revisions, preserved other records, same-task/deletion/create collision rejection, missing versions and stale master/member rejection, stable JSON order and current permission checks.");
 }
}
