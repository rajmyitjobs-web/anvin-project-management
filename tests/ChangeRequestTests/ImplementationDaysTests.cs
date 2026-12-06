using MyProjectManagement;
using System.Text.Json.Nodes;
public static class ImplementationDaysTests {
 static void Deny(JsonObject row){try{ImplementationDays.Validate(row,null);}catch(ApiError){return;}throw new Exception("Invalid implementation days accepted");}
 public static void Run(){foreach(decimal days in new[]{0m,.5m,21.25m,100000m})ImplementationDays.Validate(new JsonObject{["clientMandays"]=days},null);ImplementationDays.Validate(new JsonObject{["clientMandays"]=21},null);ImplementationDays.Validate(new JsonObject{["clientMandays"]=21.5d},null);ImplementationDays.Validate(new JsonObject(),null);Deny(new JsonObject{["clientMandays"]=-1});Deny(new JsonObject{["clientMandays"]=100001});Deny(new JsonObject{["clientMandays"]=1.234m});Deny(new JsonObject{["clientMandays"]="bad"});Deny(new JsonObject{["clientMandays"]=true});var legacy=new JsonObject{["clientMandays"]=1.234m};ImplementationDays.Validate(J.Clone(legacy),legacy);ImplementationDays.Validate(new JsonObject(),legacy);Console.WriteLine("PASS v83 implementation days: numeric/range/precision validation, optional/clear and unchanged legacy compatibility.");}
}
