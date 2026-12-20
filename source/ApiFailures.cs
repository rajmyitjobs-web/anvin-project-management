using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;
namespace MyProjectManagement;
// Run before authentication too: account-store failures must not turn into HTML API responses.
public static class ApiFailures {
 public static async Task Handle(HttpContext ctx,Func<Task> next,ILogger logger){
  try{await next();}
  catch(Exception error)when(ctx.Request.Path.StartsWithSegments("/api")&&!ctx.Response.HasStarted){
   string reference=ctx.TraceIdentifier;int status=error is ApiError api?api.Status:error is SqlException?503:error is BadHttpRequestException bad?bad.StatusCode:500;
   logger.LogError(error,"API request failed: {Path}; reference {Reference}",ctx.Request.Path,reference);
   string message=error is ApiError known?known.Message:error is SqlException?"The database is temporarily unavailable. The request was not confirmed. Keep your entries and check the saved activity before retrying.":error is BadHttpRequestException?"The server could not accept this request. Your entries are retained.":"The server could not complete this request. The save was not confirmed; your entries are retained. Check the saved activity before retrying.";
   ctx.Response.Clear();ctx.Response.StatusCode=status;ctx.Response.Headers.CacheControl="no-store";await ctx.Response.WriteAsJsonAsync(new{message=message+" Reference: "+reference,reference});
  }
 }
}
