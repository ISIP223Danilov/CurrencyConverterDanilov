using System.Text.Json.Serialization;

namespace CurrencyConverterDanilov.Models;

public class RatesResponse
{
    [JsonPropertyName("base")]
    public string Base { get; set; } = "USD";

    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("rates")]
    public Dictionary<string, double> Rates { get; set; } = new();

    [JsonIgnore]
    public DateTime CachedAt { get; set; }

    [JsonIgnore]
    public string SourceName { get; set; } = string.Empty;
}