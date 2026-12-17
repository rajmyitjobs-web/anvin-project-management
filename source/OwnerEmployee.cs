using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;
namespace MyProjectManagement;
public static class OwnerEmployee {
 public static string Select(Snapshot s,AppUser user,JsonObject body){
  var policy=new Policy(s,user);J.Require(policy.Owner,"Only the workspace owner can link their employee profile");
  J.Require(s.Revision==(long)J.N(body,"expectedRevision",-1),"Shared records changed. Refresh before linking your employee profile",409);
  string id=J.S(body,"memberId");J.Require(s.Members.TryGetValue(id,out var member)&&J.B(member,"active",true)&&MasterData.RoleActive(s.Settings,J.S(member,"role")),"Select an active employee profile",400);
  string actor=policy.Actor; s.Settings["ownerEmployeeProfile"]=new JsonObject{["ownerId"]=user.Id.ToString(),["memberId"]=id,["linkedAt"]=DateTimeOffset.UtcNow.ToString("O")};
  string audit=Guid.NewGuid().ToString();s.Records["activity:"+audit]=new JsonObject{["id"]=audit,["who"]=actor,["text"]="linked own workspace-owner login to employee profile: "+id,["project"]="",["date"]=DateTimeOffset.UtcNow.ToString("O")};return id;
 }
 public static void Map(WebApplication app,Func<HttpContext,Db,Task<AppUser>> current){
  app.MapPost("/api/owner/employee-profile",async(HttpContext ctx,Db db)=>{
   var user=await current(ctx,db);J.Require(user.IsOwner,"Only the workspace owner can link their employee profile");
   var body=(await ctx.Request.ReadFromJsonAsync<JsonObject>())??throw new ApiError(400,"Employee profile required");
   await using var c=await db.Open();await using var tx=(SqlTransaction)await c.BeginTransactionAsync();var before=await db.Load(user.Workspace,c,tx);var after=before.Copy();string member=Select(after,user,body);

   await db.Save(before,after,c,tx);await tx.CommitAsync();return Results.Json(new{memberId=member,revision=after.Revision});
  }).RequireAuthorization();
 }
}
