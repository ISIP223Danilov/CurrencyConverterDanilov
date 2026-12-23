using CurrencyConverterDanilov.Models;

namespace CurrencyConverterDanilov.Services;

public interface IRatesService
{
    Task<RatesResponse> GetRatesAsync(string baseCurrency, string sourceId, bool forceRefresh = false);
    double Convert(RatesResponse rates, string? from, string? to, double amount);
    bool IsOffline { get; }
    DateTime? LastUpdated { get; }
    IReadOnlyList<string> Sources { get; }
}