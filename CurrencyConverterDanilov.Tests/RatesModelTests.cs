using System.Text.Json;
using CurrencyConverterDanilov.Models;
using Xunit;

namespace CurrencyConverterDanilov.Tests;

public class RatesModelTests
{
    [Fact]
    public void Test21_Deserialize_Basic()
    {
        var json = "{\"base\":\"USD\",\"date\":\"2026-12-24\",\"rates\":{\"USD\":1,\"RUB\":82.67}}";
        var r = JsonSerializer.Deserialize<RatesResponse>(json);
        Assert.NotNull(r);
        Assert.Equal("USD", r!.Base);
        Assert.Equal(82.67, r.Rates["RUB"]);
    }

    [Fact]
    public void Test22_Serialize_Roundtrip()
    {
        var r = new RatesResponse { Base = "USD", Date = "2026-12-24", Rates = new() { ["USD"] = 1, ["EUR"] = 0.92 } };
        var json = JsonSerializer.Serialize(r);
        var back = JsonSerializer.Deserialize<RatesResponse>(json)!;
        Assert.Equal(r.Base, back.Base);
        Assert.Equal(r.Rates["EUR"], back.Rates["EUR"]);
    }

    [Fact]
    public void Test23_CachedAt_JsonIgnored()
    {
        var r = new RatesResponse { Base = "USD", CachedAt = DateTime.Now, Rates = new() { ["USD"] = 1 } };
        var json = JsonSerializer.Serialize(r);
        Assert.DoesNotContain("cachedAt", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Test24_SourceName_JsonIgnored()
    {
        var r = new RatesResponse { Base = "USD", SourceName = "Open ER", Rates = new() { ["USD"] = 1 } };
        var json = JsonSerializer.Serialize(r);
        Assert.DoesNotContain("sourceName", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Test25_Default_Base_Is_USD() => Assert.Equal("USD", new RatesResponse().Base);

    [Fact]
    public void Test26_Default_Rates_NotNull() => Assert.NotNull(new RatesResponse().Rates);

    [Fact]
    public void Test27_Empty_Json_Deserializes_Nulls()
    {
        var r = JsonSerializer.Deserialize<RatesResponse>("{}")!;
        Assert.NotNull(r);
        Assert.Equal("USD", r.Base);
    }

    [Fact]
    public void Test28_Missing_Rates_Is_Empty_Dictionary()
    {
        var r = JsonSerializer.Deserialize<RatesResponse>("{\"base\":\"USD\"}")!;
        Assert.NotNull(r.Rates);
        Assert.Empty(r.Rates);
    }

    [Fact]
    public void Test29_Extra_Fields_Ignored()
    {
        var json = "{\"base\":\"USD\",\"rates\":{\"USD\":1},\"unknown\":123}";
        var r = JsonSerializer.Deserialize<RatesResponse>(json)!;
        Assert.Equal(1, r.Rates["USD"]);
    }

    [Fact]
    public void Test30_Invalid_Json_Throws()
    {
        Assert.ThrowsAny<JsonException>(() => JsonSerializer.Deserialize<RatesResponse>("not a json"));
    }
}