using CurrencyConverterDanilov.Models;

namespace CurrencyConverterDanilov.Services;

public interface IRatesService
{
    Task<RatesResponse> GetRatesAsync(string baseCurrency, bool forceRefresh = false);
    double Convert(RatesResponse rates, string? from, string? to, double amount);
    bool IsOffline { get; }
    DateTime? LastUpdated { get; }
}