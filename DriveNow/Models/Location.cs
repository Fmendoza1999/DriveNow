using System.Text.Json.Serialization;

namespace DriveNow.Models;

// The real Locations API sends: id, branchName, city, county
// (not Name/Address/Phone as in the brief), so the model maps to the real JSON.
public class Location
{
    public int Id { get; set; }

    // JSON "branchName" -> C# Name (keeps the brief's property name in our code)
    [JsonPropertyName("branchName")]
    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string County { get; set; } = string.Empty;

    // Built from City + County, because the API has no address field.
    [JsonIgnore]
    public string Address => $"{City}, Co. {County}";
}