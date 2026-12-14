using MyProjectManagement;
using System.Text.Json.Nodes;
public static class OnCallProjectTests {
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 public static void Run(){
  var s=new Snapshot{Id=Guid.NewGuid(),Owner=Guid.NewGuid(),Revision=1};Authority.Seed(s.Settings);
  s.Settings["activityTypes"]=new JsonArray(new JsonObject{["id"]="implementation",["name"]="New Implementation",["active"]=true},new JsonObject{["id"]="office",["name"]="Office",["active"]=false},new JsonObject{["id"]="custom",["name"]="Custom",["active"]=true});
  string before=s.Settings.ToJsonString();var catalog=ActivityTypes.Catalog(s.Settings);Check(catalog.OfType<JsonObject>().Count(t=>J.S(t,"id")=="oncall")==1,"Legacy workspace exposes On call once");Check(s.Settings.ToJsonString()==before,"Reading upgraded types does not change stored settings");Check(!ActivityTypes.Exists(s.Settings,"office",true)&&ActivityTypes.Exists(s.Settings,"custom",true),"Existing custom and inactive types preserved");
  s.Settings["activityTypes"]=catalog;var disabled=J.Clone(s.Settings);J.A(disabled,"activityTypes").First(t=>J.S(t,"id")=="oncall")["active"]=false;ActivityTypes.ValidateSettings(s.Settings,disabled);Check(!ActivityTypes.Exists(disabled,"oncall",true),"On call deactivation respected");
  s.Members["one"]=new JsonObject{["id"]="one",["name"]="Employee",["role"]="ERP consultant",["active"]=true};s.Settings["customers"]=new JsonArray(new JsonObject{["id"]="c",["code"]="C",["name"]="Customer",["active"]=true});
  var user=new AppUser(s.Owner,s.Id,"owner@test.invalid","",true,null,false,false,0,null,"");var p=new Policy(s,user);
  var project=new JsonObject{["id"]="p",["name"]="On call support",["code"]="ONCALL",["stageType"]="oncall",["customerId"]="c",["projectManager"]="one",["lead"]="one",["start"]="",["due"]="",["modules"]=new JsonObject{["General"]="one"},["companies"]=new JsonArray(new JsonObject{["id"]="company",["name"]="Customer",["modules"]=new JsonObject()})};
  p.Apply(new JsonObject{["records"]=new JsonArray(new JsonObject{["kind"]="project",["id"]="p",["payload"]=project})});Check(s.Records.ContainsKey("project:p")&&!s.Records.Keys.Any(k=>k.StartsWith("task:")||k.StartsWith("meeting:")),"Module-only project saves without creating schedules");
  var cols=MasterSpreadsheetImports.ProjectColumns;var values=new Dictionary<string,string>{{"Project Code","ONCALL-IMPORT"},{"Project Name","Imported support"},{"Project Type","On call"},{"Customer Code","C"},{"Project Manager","one"},{"Project In-charge","one"},{"Module","General"},{"Primary Consultant","one"}};
  var input=new JsonObject{["headers"]=new JsonArray(cols.Select(c=>(JsonNode?)JsonValue.Create(c)).ToArray()),["rows"]=new JsonArray(new JsonArray(cols.Select(c=>(JsonNode?)JsonValue.Create(values.GetValueOrDefault(c,""))).ToArray()))};
  var preview=MasterSpreadsheetImports.Validate(s,p,"project-master",input);Check(J.N(preview,"invalidCount")==0,preview.ToJsonString());var imported=J.A(preview,"projects").First();Check(J.S(imported,"start")==""&&J.S(imported,"due")==""&&imported["amc"] is null,"Import leaves dates and contract unset");MasterSpreadsheetImports.Apply(s,p,"project-master",input);
  var query=new JsonObject{["from"]=Amc.Date(J.Today),["to"]=Amc.Date(J.Today.AddDays(30))};Check(!J.A(EmployeeCalendar.Report(s,p,query),"entries").Any()&&!J.A(AmcSchedule.Report(s,p,query),"slots").Any(),"On call projects produce no calendar or AMC proposals");
  Console.WriteLine("PASS On call: existing catalogs/custom roles retained, active state respected, date-free module-only creation/import, no generated tasks or AMC/calendar proposals.");
 }
}
