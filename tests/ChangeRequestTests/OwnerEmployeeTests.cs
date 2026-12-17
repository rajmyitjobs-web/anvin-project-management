using MyProjectManagement;
using System.Text.Json.Nodes;
public static class OwnerEmployeeTests {
 static void Check(bool b,string message){if(!b)throw new Exception(message);}
 public static void Run(){
  var s=EmployeeLeaveTests.Setup();s.Members["one"]["email"]="rajesh@test.invalid";s.Members["one"]["role"]="Project manager";
  var owner=new AppUser(s.Owner,s.Id," RAJESH@test.invalid ","",true,null,false,false,0,null,"");var p=new Policy(s,owner);
  Check(p.Owner&&p.Actor=="one"&&p.Flag("createOwnWork")&&p.Flag("updateTasks"),"Owner resolves exact unique employee email while retaining administration");
  Check(J.S(p.Visible()["viewer"],"memberId")=="one","Snapshot publishes resolved employee identity");
  var work=J.Clone(s.Records["task:t"]);work["id"]="owner-self-work";work["selfCreated"]=true;work["selfCreatedAt"]=DateTimeOffset.UtcNow.ToString("O");work["plannedSessions"]=0.5m;Check(SelfWork.Creation(s,p,work)&&J.S(work,"selfCreatedBy")=="one","Owner self work records the linked employee identity");
  var wrong=J.Clone(work);wrong["assignee"]="two";J.A(wrong,"allocations").First()["assignee"]="two";bool denied=false;try{SelfWork.Creation(s,p,wrong);}catch(ApiError){denied=true;}Check(denied,"Quick work still restricts allocation to signed-in employee");
  var ordinary=owner with {Id=Guid.NewGuid(),IsOwner=false,MemberId="two"};Check(new Policy(s,ordinary).Actor=="two","Staff cannot adopt owner identity by matching email");
  string selected=OwnerEmployee.Select(s,owner,new JsonObject{["expectedRevision"]=s.Revision,["memberId"]="one"});Check(selected=="one","Owner may explicitly link their own active profile without changing its email or role");
  void DenyLink(AppUser actor,JsonObject body){try{OwnerEmployee.Select(s,actor,body);}catch(ApiError){return;}throw new Exception("Unauthorized or stale owner profile link accepted");}
  DenyLink(owner with {Id=Guid.NewGuid()},new JsonObject{["expectedRevision"]=s.Revision,["memberId"]="one"});DenyLink(ordinary,new JsonObject{["expectedRevision"]=s.Revision,["memberId"]="one"});DenyLink(owner,new JsonObject{["expectedRevision"]=s.Revision-1,["memberId"]="one"});DenyLink(owner,new JsonObject{["expectedRevision"]=s.Revision,["memberId"]="missing"});
  var legacySettings=J.Clone(s.Settings);legacySettings.Remove("ownerEmployeeProfile");new Policy(s,owner).Apply(new JsonObject{["settings"]=legacySettings});Check(new Policy(s,owner).Actor=="one","Ordinary settings saves preserve the protected owner link");
  var forged=J.Clone(s.Settings);forged["ownerEmployeeProfile"]!["memberId"]="two";bool forgedDenied=false;try{new Policy(s.Copy(),owner).Apply(new JsonObject{["settings"]=forged});}catch(ApiError){forgedDenied=true;}Check(forgedDenied,"Generic settings writes cannot bypass explicit profile linking");
  s.Settings.Remove("ownerEmployeeProfile");s.Members["two"]["email"]="rajesh@test.invalid";Check(new Policy(s,owner).Actor=="workspace-owner","Duplicate email matches must fail closed");
  Check(new Policy(s,owner with {MemberId="one"}).Actor=="one","Existing explicit owner employee link takes precedence");
  s.Members["two"]["email"]="other@test.invalid";s.Members["one"]["active"]=false;Check(new Policy(s,owner).Actor=="workspace-owner","Inactive employee cannot perform self work");DenyLink(owner,new JsonObject{["expectedRevision"]=s.Revision,["memberId"]="one"});
  Check(new Policy(s,owner with {MemberId="missing"}).Actor=="workspace-owner","Missing explicit link does not guess another identity");
  Check(new Policy(s,owner with {Email=""}).Actor=="workspace-owner","Empty owner email cannot match unconfigured profiles");
  Console.WriteLine("PASS owner employee identity: unique exact email, explicit link, owner rights, staff isolation and inactive/duplicate/missing guards.");
 }
}
