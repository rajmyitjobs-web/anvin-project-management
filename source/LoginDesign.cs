using System.Text.Json.Nodes;
using System.Globalization;
namespace MyProjectManagement;

public static class LoginDesign {
 // Option 3 starts in the current Qatar week; the first Sunday change is 20 December 2026.
 public static readonly DateOnly Anchor=new(2026,12,13);
 public static JsonObject State(DateTimeOffset now){
  var day=DateOnly.FromDateTime(now.ToOffset(TimeSpan.FromHours(3)).DateTime);
  var week=day.AddDays(-(int)day.DayOfWeek);int index=((week.DayNumber-Anchor.DayNumber)/7%3+3)%3;
  int option=new[]{3,1,2}[index];string design=new[]{"minimal","unified","immersive"}[index];
  var next=new DateTimeOffset(week.AddDays(7).ToDateTime(TimeOnly.MinValue),TimeSpan.FromHours(3)).ToUniversalTime();
  return new(){["option"]=option,["design"]=design,["weekStart"]=week.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),["timeZone"]="Asia/Qatar",["serverNow"]=now.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ",CultureInfo.InvariantCulture),["nextChangeAt"]=next.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ",CultureInfo.InvariantCulture)};
 }
 public static void Map(WebApplication app)=>app.MapGet("/api/login-design",()=>Results.Json(State(DateTimeOffset.UtcNow))).AllowAnonymous();
}
