using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing;
using MyProjectManagement;
public sealed class MemoryPasswordPolicyStore(MemoryAccounts accounts):IWorkspacePasswordPolicyStore {
 public async Task<Snapshot> Change(AppUser user,int minimum,long expectedRevision){var s=await accounts.Workspace(user);if(WorkspacePasswordPolicy.Change(s,user,minimum,expectedRevision)){accounts.Settings=s.Settings;accounts.Records=s.Records;s.Revision=++accounts.Revision;}return s;}
}
public static class PasswordPolicyHttpTests {
 const string Password="An existing long policy test passphrase!";
 static void Check(bool b,string m){if(!b)throw new Exception(m);}
 static HttpClient Client(SecurityFactory f)=>f.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://app.example.test"),AllowAutoRedirect=false,HandleCookies=true});
 static async Task<HttpResponseMessage> Post(HttpClient c,string path,object body,bool csrf=true){using var request=new HttpRequestMessage(HttpMethod.Post,path){Content=JsonContent.Create(body)};if(csrf){var session=await c.GetFromJsonAsync<JsonObject>("/api/session");request.Headers.Add("X-CSRF-Token",session!["csrf"]!.GetValue<string>());}return await c.SendAsync(request);}
 public static async Task Run(){
  using(var f=new SecurityFactory()){f.Accounts.Seed(Password);using var c=Client(f);Check((await c.GetAsync("/api/auth/password-policy")).StatusCode==HttpStatusCode.Unauthorized,"Policy read requires sign-in");Check((await Post(c,"/api/auth/login",new{email="test@example.test",password=Password})).IsSuccessStatusCode,"Owner login");
   var read=await c.GetFromJsonAsync<JsonObject>("/api/auth/password-policy");Check(read!["canManage"]!.GetValue<bool>()&&read["passwordPolicy"]!["minimumLength"]!.GetValue<int>()==15,"Default policy is 15 and owner may manage");
   Check((await Post(c,"/api/auth/password-policy",new{minimumLength=6,expectedRevision=0},false)).StatusCode==HttpStatusCode.BadRequest,"Policy change requires CSRF");
   foreach(var n in new[]{5,129})Check((await Post(c,"/api/auth/password-policy",new{minimumLength=n,expectedRevision=0})).StatusCode==HttpStatusCode.BadRequest,"Out-of-range minimum rejected");
   Check((await Post(c,"/api/auth/password-policy",new{minimumLength=6.5,expectedRevision=0})).StatusCode==HttpStatusCode.BadRequest,"Fractional minimum rejected");
   Check((await Post(c,"/api/auth/password-policy",new{minimumLength=6,expectedRevision=0})).IsSuccessStatusCode,"Owner can select six characters");Check(f.Accounts.Revision==1&&f.Accounts.Records.Count==1,"Policy update persists with revision and one audit event");
   var session=await c.GetFromJsonAsync<JsonObject>("/api/session");Check(session!["passwordPolicy"]!["minimumLength"]!.GetValue<int>()==6,"Session carries the current policy for cold-start forms");
   using(var isolated=new SecurityFactory()){isolated.Accounts.Seed(Password);using var other=Client(isolated);await Post(other,"/api/auth/login",new{email="test@example.test",password=Password});var otherPolicy=await other.GetFromJsonAsync<JsonObject>("/api/auth/password-policy");Check(otherPolicy!["passwordPolicy"]!["minimumLength"]!.GetValue<int>()==15&&f.Accounts.Settings["passwordPolicy"]!["minimumLength"]!.GetValue<int>()==6,"Separate workspace retains 15 while this workspace uses 6");}
   Check((await Post(c,"/api/auth/password-policy",new{minimumLength=7,expectedRevision=0})).StatusCode==HttpStatusCode.Conflict,"Stale policy saves rejected");
   Check((await Post(c,"/api/auth/password",new{currentPassword=Password,password="Ab!12"})).StatusCode==HttpStatusCode.BadRequest,"Five-character password rejected at six minimum");
   Check((await Post(c,"/api/auth/password",new{currentPassword=Password,password="123456"})).StatusCode==HttpStatusCode.BadRequest,"Common six-character password blocked");
   const string Short="X6!abQ";Check((await Post(c,"/api/auth/password",new{currentPassword=Password,password=Short})).IsSuccessStatusCode,"Six-character change accepted when configured");
   Check((await Post(c,"/api/auth/password-policy",new{minimumLength=15,expectedRevision=1})).IsSuccessStatusCode,"Owner can restore 15 minimum");
   Check((await Post(c,"/api/auth/logout",new{})).IsSuccessStatusCode,"Logout after policy update");Check((await Post(c,"/api/auth/login",new{email="test@example.test",password=Short})).IsSuccessStatusCode,"Existing short password still logs in after policy raised");
   Check((await Post(c,"/api/auth/password",new{currentPassword=Short,password="Y6!cdR"})).StatusCode==HttpStatusCode.BadRequest,"New password follows raised minimum");
  }
  using(var f=new SecurityFactory()){f.Accounts.Seed(Password);f.Accounts.Account=f.Accounts.Account! with{IsOwner=false,MemberId="staff"};using var c=Client(f);Check((await Post(c,"/api/auth/login",new{email="test@example.test",password=Password})).IsSuccessStatusCode,"Staff login");var read=await c.GetFromJsonAsync<JsonObject>("/api/auth/password-policy");Check(read!["canManage"]!.GetValue<bool>()==false,"Staff sees read-only policy");Check((await Post(c,"/api/auth/password-policy",new{minimumLength=6,expectedRevision=0})).StatusCode==HttpStatusCode.Forbidden,"Staff cannot lower workspace policy");Check(f.Accounts.Revision==0,"Denied policy change performs no writes");}
  using(var f=new SecurityFactory()){f.Accounts.Seed(Password,mustChange:true);f.Accounts.Settings["passwordPolicy"]=new JsonObject{["minimumLength"]=6};using var c=Client(f);await Post(c,"/api/auth/login",new{email="test@example.test",password=Password});Check((await c.GetFromJsonAsync<JsonObject>("/api/session"))!["passwordPolicy"]!["minimumLength"]!.GetValue<int>()==6,"Required-password-change session receives configured minimum");Check((await Post(c,"/api/auth/password",new{currentPassword=Password,password="Z7!efS"})).IsSuccessStatusCode,"Required first password change accepts configured six minimum");}
  using(var f=new SecurityFactory()){f.Accounts.Seed(Password);using var c=Client(f);await Post(c,"/api/auth/login",new{email="test@example.test",password=Password});var read=await c.GetFromJsonAsync<JsonObject>("/api/auth/password-policy");Check(read!["passwordPolicy"]!["minimumLength"]!.GetValue<int>()==15,"A different workspace retains its own default");}
  Console.WriteLine("PASS v60 password policy HTTP: owner/CSRF/range/revision enforcement, session policy, six-character changes, blocklist, raising minimum, existing login compatibility, required change and workspace isolation.");
 }
}
