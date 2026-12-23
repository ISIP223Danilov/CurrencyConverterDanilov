using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CurrencyConverterDanilov.Models;
using CurrencyConverterDanilov.Services;

namespace CurrencyConverterDanilov.Tests;

public class FakeRatesService : IRatesService
{
    public RatesResponse? Response { get; set; }
    public bool IsOffline { get; set; }
    public DateTime? LastUpdated { get; set; }

    public IReadOnlyList<string> Sources { get; } = new[]
    {
        "Open ER API (агрегатор)",
        "ЦБ РФ (cbr-xml-daily.ru)",
        "Frankfurter (ЕЦБ / Европа)"
    };

    public Task<RatesResponse> GetRatesAsync(string baseCurrency, string sourceId, bool forceRefresh = false)
    {
        if (Response == null) throw new Exception("No data");
        return Task.FromResult(Response);
    }

    public double Convert(RatesResponse rates, string? from, string? to, double amount)
    {
        if (rates == null || rates.Rates == null || rates.Rates.Count == 0 || amount <= 0) return 0;
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return 0;

        double Find(string code)
        {
            if (rates.Rates.TryGetValue(code, out var v) && v > 0) return v;
            foreach (var kv in rates.Rates)
                if (string.Equals(kv.Key, code, StringComparison.OrdinalIgnoreCase) && kv.Value > 0)
                    return kv.Value;
            return 1;
        }

        var fromRate = Find(from);
        var toRate = Find(to);
        return amount / fromRate * toRate;
    }

    public static RatesResponse Sample() => new()
    {
        Base = "USD",
        Date = "2026-12-24",
        Rates = new Dictionary<string, double>
        {
            ["USD"] = 1,
            ["EUR"] = 0.92,
            ["RUB"] = 82.67,
            ["GBP"] = 0.79,
            ["JPY"] = 149.5,
            ["CNY"] = 7.2
        }
    };
}