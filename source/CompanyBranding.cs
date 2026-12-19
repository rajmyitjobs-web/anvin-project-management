using System.Buffers.Binary;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;
namespace MyProjectManagement;

public sealed record CompanyLogo(byte[] Bytes);
public interface ICompanyBrandingStore {
 Task<CompanyLogo?> Public(Guid? workspace);
 Task<Snapshot> Read(AppUser user);
 Task<Snapshot> Save(AppUser user,long revision,JsonObject body);
}
public static class CompanyBranding {
 public const string Field="companyBranding";
 public const int MaxBytes=512*1024;
 public static bool CanManage(Snapshot s,AppUser u){
  if(u.Workspace!=s.Id||u.Disabled||u.MustChange)return false;var p=new Policy(s,u);if(!p.Active)return false;
  string bound=J.S(s.Settings[Field],"authorizedUserId");
  if(bound!="")return bound==u.Id.ToString();
  // Bootstrap from Rajesh's existing employee-linked login, then pin the immutable account ID.
  var matches=s.Members.Where(m=>string.Equals(J.S(m.Value,"name").Trim(),"Rajesh Viswanathan",StringComparison.OrdinalIgnoreCase)).ToList();
  return matches.Count==1&&p.Actor==matches[0].Key&&J.S(matches[0].Value,"email").Trim()!=""&&string.Equals(J.S(matches[0].Value,"email").Trim(),u.Email.Trim(),StringComparison.OrdinalIgnoreCase);
 }
 public static void Protect(JsonObject before,JsonObject next){J.Require(next[Field] is null||JsonNode.DeepEquals(next[Field],before[Field]),"Use Company logo to change login branding");if(before[Field] is {} value)next[Field]=value.DeepClone();else next.Remove(Field);}
 public static CompanyLogo Validate(string encoded){
  J.Require(encoded.Length is >0 and <=700000,"Choose a logo up to 512 KB after resizing",400);
  byte[] bytes;try{bytes=Convert.FromBase64String(encoded);}catch(FormatException){throw new ApiError(400,"Choose a valid PNG logo");}
  J.Require(bytes.Length is >=57 and <=MaxBytes&&bytes.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}),"Choose a valid PNG logo up to 512 KB",400);
  int offset=8,count=0;bool data=false,end=false;
  while(offset+12<=bytes.Length){uint n=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset,4));J.Require(n<=MaxBytes&&offset+12L+n<=bytes.Length,"Invalid PNG logo",400);string type=System.Text.Encoding.ASCII.GetString(bytes,offset+4,4);
   if(count++==0){J.Require(type=="IHDR"&&n==13,"Invalid PNG header",400);uint width=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset+8,4)),height=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset+12,4));J.Require(width is >0 and <=2048&&height is >0 and <=2048,"Logo dimensions must be at most 2048 × 2048",400);}
   else J.Require(type!="IHDR","Invalid PNG logo",400);
   if(type=="IDAT")data=true;
   offset+=12+(int)n;
   if(type=="IEND"){J.Require(n==0&&offset==bytes.Length,"Invalid PNG ending",400);end=true;break;}
  }
  J.Require(data&&end,"Incomplete PNG logo",400);return new(bytes);
 }
 public static CompanyLogo? Logo(JsonObject? branding){string raw=J.S(branding,"png");return raw==""?null:Validate(raw);}
 public static void Apply(Snapshot s,AppUser user,long revision,JsonObject body){
  J.Require(CanManage(s,user),"Only Rajesh Viswanathan's login can change the company logo");
  J.Require(s.Revision==revision,"Shared records changed. Reopen Company logo and try again",409);
  bool remove=J.B(body,"remove");var logo=remove?null:Validate(J.S(body,"png"));
  var before=s.Settings[Field];s.Settings[Field]=new JsonObject{["authorizedUserId"]=J.S(before,"authorizedUserId")==""?user.Id.ToString():J.S(before,"authorizedUserId"),["png"]=logo is null?"":Convert.ToBase64String(logo.Bytes),["updatedAt"]=DateTimeOffset.UtcNow.ToString("O")};
  string id=Guid.NewGuid().ToString();s.Records["activity:"+id]=new JsonObject{["id"]=id,["project"]="",["who"]=new Policy(s,user).Actor,["at"]=DateTimeOffset.UtcNow.ToString("O"),["action"]="company-logo",["text"]=remove?"removed company login logo":"updated company login logo"};
 }
 public static void Map(WebApplication app,Func<HttpContext,Db,Task<AppUser>> current){
  app.MapGet("/api/company-logo",async(HttpContext ctx,ICompanyBrandingStore store)=>{Guid? workspace=null;string requested=ctx.Request.Query["workspace"].ToString();if(requested!=""){if(!Guid.TryParse(requested,out var id))return Results.NotFound();workspace=id;}var logo=await store.Public(workspace);return logo is null?Results.NotFound():Results.File(logo.Bytes,"image/png");}).AllowAnonymous();
  app.MapGet("/api/company-logo/manage",async(HttpContext ctx,Db db,ICompanyBrandingStore store)=>{var user=await current(ctx,db);var s=await store.Read(user);J.Require(CanManage(s,user),"Only Rajesh Viswanathan's login can change the company logo");return Results.Json(new{revision=s.Revision,workspace=s.Id,hasLogo=J.S(s.Settings[Field],"png")!=""});}).RequireAuthorization();
  app.MapPost("/api/company-logo",async(HttpContext ctx,Db db,ICompanyBrandingStore store)=>{var user=await current(ctx,db);var body=(await JsonNode.ParseAsync(ctx.Request.Body))?.AsObject()??throw new ApiError(400,"Logo required");var s=await store.Save(user,(long)J.N(body,"expectedRevision",-1),body);return Results.Json(new{revision=s.Revision,workspace=s.Id});}).RequireAuthorization();
 }
}
public sealed class SqlCompanyBrandingStore(Db db,IConfiguration config):ICompanyBrandingStore {
 public async Task<Snapshot> Read(AppUser user){await using var c=await db.Open();return await db.Load(user.Workspace,c);}
 public async Task<Snapshot> Save(AppUser user,long revision,JsonObject body){await using var c=await db.Open();await using var tx=(SqlTransaction)await c.BeginTransactionAsync();var before=await db.Load(user.Workspace,c,tx);var after=before.Copy();CompanyBranding.Apply(after,user,revision,body);await db.Save(before,after,c,tx);await tx.CommitAsync();return after;}
 public async Task<CompanyLogo?> Public(Guid? workspace){
  string configured=config["Branding:WorkspaceId"]??"";if(configured!=""){if(!Guid.TryParse(configured,out var id))return null;if(workspace is not null&&workspace!=id)return null;workspace=id;}
  await using var c=await db.Open();await using var q=new SqlCommand("SELECT TOP (2) JSON_QUERY(SettingsJson,'$.companyBranding') FROM dbo.Workspaces"+(workspace is null?"":" WHERE Id=@id"),c);if(workspace is not null)q.Parameters.AddWithValue("@id",workspace.Value);
  await using var r=await q.ExecuteReaderAsync();var rows=new List<JsonObject?>();while(await r.ReadAsync())rows.Add(r.IsDBNull(0)?null:JsonNode.Parse(r.GetString(0))?.AsObject());return rows.Count==1?CompanyBranding.Logo(rows[0]):null;
 }
}
