using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;
namespace MyProjectManagement;
public static class WorkspacePasswordPolicy {
 public const int DefaultMinimum=15,Maximum=128;
 public static int Minimum(JsonObject? settings)=>settings?["passwordPolicy"] is JsonObject p&&p["minimumLength"] is JsonValue v&&v.TryGetValue<int>(out var n)&&n>=6&&n<=Maximum?n:DefaultMinimum;
 public static JsonObject Public(JsonObject? settings)=>new(){["minimumLength"]=Minimum(settings),["maximumLength"]=Maximum};
 public static bool Change(Snapshot s,AppUser user,int minimum,long expectedRevision){var policy=new Policy(s,user);J.Require(policy.Active&&policy.Owner,"Only the workspace owner can change password policy");J.Require(minimum>=6&&minimum<=Maximum,"Minimum password length must be a whole number from 6 to 128",400);J.Require(s.Revision==expectedRevision,"CONFLICT: workspace changed. Reopen password policy before saving",409);int before=Minimum(s.Settings);if(before==minimum&&s.Settings["passwordPolicy"] is null)return false;if(before==minimum&&s.Settings["passwordPolicy"] is JsonObject stored&&stored["minimumLength"] is JsonValue v&&v.TryGetValue<int>(out var n)&&n==minimum)return false;var at=DateTimeOffset.UtcNow.ToString("O");s.Settings["passwordPolicy"]=new JsonObject{["minimumLength"]=minimum,["updatedBy"]=policy.Actor,["updatedAt"]=at};string id=Guid.NewGuid().ToString();s.Records["activity:"+id]=new JsonObject{["id"]=id,["who"]=policy.Actor,["project"]="",["at"]=at,["text"]=$"changed workspace minimum password length from {before} to {minimum}"};return true;}
}
public interface IWorkspacePasswordPolicyStore {Task<Snapshot> Change(AppUser user,int minimum,long expectedRevision);}
public sealed class SqlWorkspacePasswordPolicyStore(Db db):IWorkspacePasswordPolicyStore {
 public async Task<Snapshot> Change(AppUser user,int minimum,long expectedRevision){await using var c=await db.Open();await using var tx=(SqlTransaction)await c.BeginTransactionAsync();var before=await db.Load(user.Workspace,c,tx);var after=before.Copy();if(WorkspacePasswordPolicy.Change(after,user,minimum,expectedRevision))await db.Save(before,after,c,tx);await tx.CommitAsync();return after;}
}
