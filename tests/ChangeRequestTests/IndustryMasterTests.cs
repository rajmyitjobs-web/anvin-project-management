using MyProjectManagement;
using System.Text.Json.Nodes;
public static class IndustryMasterTests {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Deny(Action action){try{action();}catch(ApiError){return;}throw new Exception("Expected industry validation denial");}
 public static void Run(){var s=EmployeeLeaveTests.Setup();var owner=EmployeeLeaveTests.Owner(s);var p=new Policy(s,owner);s.Settings["customers"]=new JsonArray(new JsonObject{["id"]="customer",["code"]="C",["name"]="Client",["active"]=true});
 JsonArray Catalog(bool active=true)=>new(new JsonObject{["id"]="industry",["code"]="TRD",["name"]="Trading",["active"]=active});
 p.UpdateIndustries(Catalog());var customers=(JsonArray)s.Settings["customers"]!.DeepClone();customers[0]!["industryId"]="industry";p.UpdateCustomers(customers);Check(J.S(J.A(s.Settings,"customers").First(),"industryId")=="industry","Customer stores stable industry ID");Check(J.A(p.Visible()["data"],"industryMaster").Count()==1,"Snapshot publishes industry catalog");
 p.UpdateIndustries(Catalog(false));customers=(JsonArray)s.Settings["customers"]!.DeepClone();customers[0]!["name"]="Renamed customer";p.UpdateCustomers(customers);Check(J.S(J.A(s.Settings,"customers").First(),"industryId")=="industry","Inactive industry retained on existing customer");
 var oldClient=(JsonArray)customers.DeepClone();oldClient[0]!.AsObject().Remove("industryId");p.UpdateCustomers(oldClient);Check(J.S(J.A(s.Settings,"customers").First(),"industryId")=="industry","Legacy customer saves preserve omitted industry tag");
 var added=(JsonArray)customers.DeepClone();added.Add(new JsonObject{["id"]="other",["code"]="OTHER",["name"]="Other",["active"]=true,["industryId"]="industry"});Deny(()=>p.UpdateCustomers(added));customers[0]!["industryId"]="missing";Deny(()=>p.UpdateCustomers(customers));Deny(()=>p.UpdateIndustries(new JsonArray()));
 var duplicate=Catalog();duplicate.Add(new JsonObject{["id"]="another",["code"]="trd",["name"]="Another",["active"]=true});Deny(()=>p.UpdateIndustries(duplicate));duplicate=Catalog();duplicate.Add(new JsonObject{["id"]="another",["code"]="OTHER",["name"]="trading",["active"]=true});Deny(()=>p.UpdateIndustries(duplicate));
 var staff=new AppUser(Guid.NewGuid(),s.Id,"staff@test.invalid","",false,"one",false,false,0,null,"");Deny(()=>new Policy(s,staff).UpdateIndustries(Catalog()));
 var settings=J.Clone(s.Settings);settings.Remove("industryMaster");p.Apply(new JsonObject{["settings"]=settings});Check(J.A(s.Settings,"industryMaster").Count()==1,"Older settings saves preserve industries");
 p.UpdateIndustries(Catalog());var input=new JsonObject{["headers"]=new JsonArray("Customer Code","Customer Name","Industry","Status"),["rows"]=new JsonArray(new JsonArray("NEW","New customer","TRD","Active"))};var preview=MasterSpreadsheetImports.Validate(s,p,"customer-master",input);Check(J.N(preview,"invalidCount")==0,"Customer import accepts optional industry code");MasterSpreadsheetImports.Apply(s,p,"customer-master",input);Check(J.A(s.Settings,"customers").Any(c=>J.S(c,"code")=="NEW"&&J.S(c,"industryId")=="industry"),"Imported customer links to existing industry");
 input["rows"]=new JsonArray(new JsonArray("BAD","Bad customer","Unknown","Active"));Check(J.N(MasterSpreadsheetImports.Validate(s,p,"customer-master",input),"invalidCount")>0,"Unknown industry blocks import");
 Console.WriteLine("PASS industry master: permissions, unique catalog, retained IDs/tags, inactive assignment rules, legacy settings/customer compatibility and customer imports.");
 }
}
