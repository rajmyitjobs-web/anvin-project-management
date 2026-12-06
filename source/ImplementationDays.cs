using System.Text.Json.Nodes;
using System.Text.Json;
using System.Globalization;
namespace MyProjectManagement;
public static class ImplementationDays {
 public static bool Required(JsonObject row,JsonObject? old)=>ActivityTypes.Id(row,"stageType")=="implementation"&&(old is null||ActivityTypes.Id(old,"stageType")!="implementation"||old["clientMandays"] is not null&&!string.IsNullOrWhiteSpace(old["clientMandays"]!.ToString())||new[]{"name","code","customerId","projectManager","lead","start","due","industry","client","companyCount","businessUnitCount"}.Any(key=>!JsonNode.DeepEquals(row[key],old[key])));

 public static void Validate(JsonObject row,JsonObject? old){if(Required(row,old))J.Require(row["clientMandays"] is not null&&!string.IsNullOrWhiteSpace(row["clientMandays"]!.ToString()),"Implementation days is required for New Implementation projects",400);if(row["clientMandays"] is null||old is not null&&JsonNode.DeepEquals(row["clientMandays"],old["clientMandays"]))return;J.Require(row["clientMandays"] is JsonValue value&&value.GetValueKind()==JsonValueKind.Number&&decimal.TryParse(value.ToJsonString(),NumberStyles.Float,CultureInfo.InvariantCulture,out var days)&&days>=0&&days<=100000&&decimal.Round(days,2)==days,"Implementation days must be a number from 0 to 100000, with at most two decimal places",400);}
}
