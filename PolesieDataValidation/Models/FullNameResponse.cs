using System.Text.Json.Serialization;

namespace PolesieDataValidation.Models;

public class FullNameResponse
{
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}