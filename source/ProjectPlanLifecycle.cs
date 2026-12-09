using System.Text.Json.Nodes;
namespace MyProjectManagement;
// Convert only untouched, provably generated import schedules to retained proposals.
// Actuals, billing, manual schedules, changed rows and baseline effort are preserved.
public static class ProjectPlanLifecycle {
 public static bool Reviewed(JsonObject task)=>J.S(task,"planAllocationMode")=="review";
 public static void Recover(Snapshot s){foreach(var task in s.Records.Where(x=>x.Key.StartsWith("task:")).Select(x=>x.Value)){
  if(task["planAllocationMode"] is not null)continue;
  string rowId=J.S(task,"implementationPlanRowId");
  bool emptyBaseline=!J.A(task,"allocations").Any()&&J.S(task,"typeId")=="implementation"&&J.S(task,"plannedStart")!=""&&J.S(task,"plannedFinish")!=""&&J.S(task,"status")=="To do"&&J.N(task,"completion")==0&&!J.A(task,"history").Any()&&!J.B(task,"selfCreated")&&!J.A(task,"allocationCancellations").Any();
  if(rowId==""&&!J.B(task,"templateGenerated")&&J.S(task,"planImportReference")==""&&!emptyBaseline)continue;
  if(!J.A(task,"allocations").Any()&&(J.S(task,"status")!="To do"||J.N(task,"completion")!=0||J.A(task,"history").Any()||J.B(task,"legacyActualUnknown")))continue;
  // Legacy session-only outcomes retain their employee visibility.
  if(J.A(task,"sessions").Any()||J.S(task,"actualStart")!=""||J.S(task,"actualFinish")!="")continue;
  task["planAllocationMode"]="review";
  if(rowId==""||J.S(task,"status")!="To do"||J.N(task,"completion")!=0||J.A(task,"history").Any())continue;
  var project=s.Records.GetValueOrDefault("project:"+J.S(task,"project"));var baseline=J.A(project,"implementationPlanRows").FirstOrDefault(x=>J.S(x,"id")==rowId&&J.S(x,"taskId")==J.S(task,"id"));
  if(baseline is null)continue;
  var slots=ImplementationPlanImports.Schedule(baseline);var people=(baseline["people"] as JsonArray)?.Select(x=>x?.ToString()??"").ToHashSet()??[];
  var proposals=new JsonArray();var retained=new JsonArray();foreach(var a in J.A(task,"allocations")){
   bool untouched=J.S(a,"implementationPlanRowId")==rowId&&J.S(a,"weeklyPlanId")==rowId&&people.Contains(J.S(a,"assignee"))&&slots.Any(x=>x.Date==J.S(a,"date")&&x.Units*4==J.N(a,"plannedHours"))&&J.S(a,"plannedStartTime")==""&&J.S(a,"plannedEndTime")==""&&J.S(a,"status")=="Planned"&&!Workforce.HasActual(a)&&J.S(a,"actualSavedAt")==""&&J.S(a,"actualWorkDate")==""&&J.S(a,"completionRemarks")==""&&!J.A(a,"actualHistory").Any()&&!J.A(a,"billingHistory").Any()&&!J.B(a,"billingConfirmed")&&J.B(a,"billableToClient",true)&&J.S(a,"billingUpdatedAt")==""&&J.S(a,"billingUpdatedBy")==""&&J.S(a,"nextSessionDate")==""&&J.S(a,"followupDate")==""&&J.S(a,"instructions")==J.S(baseline,"notes")&&J.S(a,"workMode")==J.S(baseline,"mode")&&J.S(a,"chargeType")==J.S(baseline,"charge");
   (untouched?proposals:retained).Add(a.DeepClone());
  }
  if(proposals.Count>0){task["pendingPlanAllocations"]=proposals;task["allocations"]=retained;task["planAllocationUpgrade"]="v99-generated-proposals";}
 }}
 public static void Validate(JsonObject task,JsonObject? old){if(old is null)return;foreach(string key in new[]{"planAllocationMode","pendingPlanAllocations","planAllocationUpgrade"})J.Require(JsonNode.DeepEquals(task[key],old[key]),"Project plan allocation state changed. Reload shared records",409);var archived=J.A(old,"pendingPlanAllocations").Select(a=>J.S(a,"id")).ToHashSet();J.Require(!J.A(task,"allocations").Any(a=>archived.Contains(J.S(a,"id"))),"This row is an unallocated plan proposal. Allocate it after reviewing the employee, date and time",409);}
}
