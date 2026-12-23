using System.Text.Json;
using CurrencyConverterDanilov.Models;

namespace CurrencyConverterDanilov.Services;

public class RatesService : IRatesService
{
    private readonly HttpClient _http;
    private readonly string _cachePath;
    private RatesResponse? _cached;

    public bool IsOffline { get; private set; }
    public DateTime? LastUpdated { get; private set; }

    public RatesService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("https://open.er-api.com/v6/latest/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        _cachePath = Path.Combine(FileSystem.AppDataDirectory, "rates_cache.json");
    }

    public async Task<RatesResponse> GetRatesAsync(string baseCurrency, bool forceRefresh = false)
    {
        if (!forceRefresh && _cached != null && _cached.Base == baseCurrency)
        {
            IsOffline = false;
            return _cached;
        }

        try
        {
            var response = await _http.GetStringAsync(baseCurrency);
            var parsed = JsonSerializer.Deserialize<RatesResponse>(response);
            if (parsed != null)
            {
                parsed.CachedAt = DateTime.Now;
                _cached = parsed;
                LastUpdated = parsed.CachedAt;
                IsOffline = false;

                var json = JsonSerializer.Serialize(parsed);
                await File.WriteAllTextAsync(_cachePath, json);
                return parsed;
            }
        }
        catch
        {
            IsOffline = true;
        }

        if (File.Exists(_cachePath))
        {
            var json = await File.ReadAllTextAsync(_cachePath);
            var fromDisk = JsonSerializer.Deserialize<RatesResponse>(json);
            if (fromDisk != null)
            {
                _cached = fromDisk;
                LastUpdated = fromDisk.CachedAt == default
                    ? File.GetLastWriteTime(_cachePath)
                    : fromDisk.CachedAt;
                IsOffline = true;
                return fromDisk;
            }
        }

        throw new Exception("Нет сети и нет кэша. Обновите курсы, когда появится интернет.");
    }

    public double Convert(RatesResponse rates, string? from, string? to, double amount)
    {
        if (rates.Rates.Count == 0 || amount <= 0) return 0;
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return 0;

        if (!rates.Rates.TryGetValue(from, out var fromRate) || fromRate <= 0) fromRate = 1;
        if (!rates.Rates.TryGetValue(to, out var toRate) || toRate <= 0) toRate = 1;

        var inUsd = amount / fromRate;
        return inUsd * toRate;
    }
}