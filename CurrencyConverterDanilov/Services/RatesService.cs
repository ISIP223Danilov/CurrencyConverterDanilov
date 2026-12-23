using System.Text.Json;
using CurrencyConverterDanilov.Models;

namespace CurrencyConverterDanilov.Services;

public class RatesService : IRatesService
{
    private readonly HttpClient _http;
    private readonly Dictionary<string, RatesResponse> _memCache = new();

    public bool IsOffline { get; private set; }
    public DateTime? LastUpdated { get; private set; }

    public IReadOnlyList<string> Sources { get; } = new[]
    {
        "Open ER API (агрегатор)",
        "ЦБ РФ (cbr-xml-daily.ru)",
        "Frankfurter (ЕЦБ / Европа)",
        "Frankfurter (Банк Англии / GBP)",
        "Frankfurter (Швейцария / CHF)",
        "Frankfurter (Япония / JPY)",
        "Frankfurter (Китай / CNY)",
        "Frankfurter (Австралия / AUD)"
    };

    public RatesService()
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
    }

    private string CachePath(string sourceId)
    {
        var safe = sourceId.Replace(" ", "_").Replace("(", "").Replace(")", "").Replace("/", "");
        return Path.Combine(FileSystem.AppDataDirectory, $"rates_cache_{safe}.json");
    }

    public async Task<RatesResponse> GetRatesAsync(string baseCurrency, string sourceId, bool forceRefresh = false)
    {
        var key = $"{sourceId}:{baseCurrency}";

        if (!forceRefresh && _memCache.TryGetValue(key, out var mem) && mem.Base == baseCurrency)
        {
            IsOffline = false;
            return mem;
        }

        try
        {
            var parsed = await FetchFromSourceAsync(sourceId, baseCurrency);
            if (parsed != null)
            {
                parsed.CachedAt = DateTime.Now;
                parsed.SourceName = sourceId;
                _memCache[key] = parsed;
                LastUpdated = parsed.CachedAt;
                IsOffline = false;

                var json = JsonSerializer.Serialize(parsed);
                await File.WriteAllTextAsync(CachePath(sourceId), json);
                return parsed;
            }
        }
        catch
        {
            IsOffline = true;
        }

        var path = CachePath(sourceId);
        if (File.Exists(path))
        {
            var json = await File.ReadAllTextAsync(path);
            var fromDisk = JsonSerializer.Deserialize<RatesResponse>(json);
            if (fromDisk != null)
            {
                _memCache[key] = fromDisk;
                LastUpdated = fromDisk.CachedAt == default
                    ? File.GetLastWriteTime(path)
                    : fromDisk.CachedAt;
                IsOffline = true;
                return fromDisk;
            }
        }

        throw new Exception("Нет сети и нет кэша для выбранного источника. Обновите курсы, когда появится интернет.");
    }

    private async Task<RatesResponse?> FetchFromSourceAsync(string sourceId, string baseCurrency)
    {
        if (sourceId.StartsWith("ЦБ РФ"))
            return await FetchCbrAsync(baseCurrency);

        if (sourceId.StartsWith("Frankfurter"))
            return await FetchFrankfurterAsync(baseCurrency, sourceId);

        return await FetchOpenErApiAsync(baseCurrency);
    }

    private async Task<RatesResponse?> FetchOpenErApiAsync(string baseCurrency)
    {
        var url = $"https://open.er-api.com/v6/latest/{baseCurrency}";
        var response = await _http.GetStringAsync(url);
        return JsonSerializer.Deserialize<RatesResponse>(response);
    }

    private async Task<RatesResponse?> FetchFrankfurterAsync(string baseCurrency, string sourceId)
    {
        var bankBase = "EUR";
        if (sourceId.Contains("Англии")) bankBase = "GBP";
        else if (sourceId.Contains("Швейцария")) bankBase = "CHF";
        else if (sourceId.Contains("Япония")) bankBase = "JPY";
        else if (sourceId.Contains("Китай")) bankBase = "CNY";
        else if (sourceId.Contains("Австралия")) bankBase = "AUD";

        var url = $"https://api.frankfurter.app/latest?from={bankBase}";
        var response = await _http.GetStringAsync(url);
        var parsed = JsonSerializer.Deserialize<RatesResponse>(response);
        if (parsed == null) return null;

        if (!parsed.Rates.ContainsKey(bankBase))
            parsed.Rates[bankBase] = 1;

        // Дозаправка недостающих валют (RUB, KZT, BYN, UAH и т.п.) из Open ER API
        try
        {
            var openUrl = $"https://open.er-api.com/v6/latest/{bankBase}";
            var openResp = await _http.GetStringAsync(openUrl);
            var openParsed = JsonSerializer.Deserialize<RatesResponse>(openResp);
            if (openParsed?.Rates != null)
            {
                foreach (var kv in openParsed.Rates)
                {
                    if (!parsed.Rates.ContainsKey(kv.Key))
                        parsed.Rates[kv.Key] = kv.Value;
                }
                if (!parsed.Rates.ContainsKey(bankBase))
                    parsed.Rates[bankBase] = 1;
            }
        }
        catch { /* если Open ER недоступен — работаем с Frankfurter */ }

        // Гарантируем наличие baseCurrency (обычно USD)
        if (!parsed.Rates.ContainsKey(baseCurrency))
        {
            try
            {
                return await FetchOpenErApiAsync(baseCurrency);
            }
            catch
            {
                parsed.Base = bankBase;
                return parsed;
            }
        }

        // Пересчёт относительно baseCurrency
        if (!string.Equals(bankBase, baseCurrency, StringComparison.OrdinalIgnoreCase))
        {
            var baseRate = parsed.Rates[baseCurrency];
            if (baseRate > 0)
            {
                foreach (var k in parsed.Rates.Keys.ToList())
                    parsed.Rates[k] = parsed.Rates[k] / baseRate;
                parsed.Rates[baseCurrency] = 1;
                parsed.Base = baseCurrency;
            }
        }
        else
        {
            parsed.Base = bankBase;
        }

        return parsed;
    }

    private async Task<RatesResponse?> FetchCbrAsync(string baseCurrency)
    {
        var url = "https://www.cbr-xml-daily.ru/daily_json.js";
        var response = await _http.GetStringAsync(url);

        using var doc = JsonDocument.Parse(response);
        var root = doc.RootElement;
        var valute = root.GetProperty("Valute");

        var toRub = new Dictionary<string, double> { ["RUB"] = 1 };
        foreach (var prop in valute.EnumerateObject())
        {
            var nominal = prop.Value.GetProperty("Nominal").GetDouble();
            var value = prop.Value.GetProperty("Value").GetDouble();
            var code = prop.Value.GetProperty("CharCode").GetString();
            if (!string.IsNullOrEmpty(code) && nominal > 0)
                toRub[code] = value / nominal;
        }

        if (!toRub.TryGetValue(baseCurrency, out var baseToRub) || baseToRub <= 0)
            throw new Exception($"ЦБ РФ не содержит курс для {baseCurrency}");

        var rates = new Dictionary<string, double>();
        foreach (var kv in toRub)
        {
            if (kv.Value > 0)
                rates[kv.Key] = baseToRub / kv.Value;
        }
        rates[baseCurrency] = 1;

        var date = root.TryGetProperty("Date", out var dateEl) ? dateEl.GetString() : DateTime.Now.ToString("yyyy-MM-dd");

        return new RatesResponse
        {
            Base = baseCurrency,
            Date = date ?? string.Empty,
            Rates = rates
        };
    }

    public double Convert(RatesResponse rates, string? from, string? to, double amount)
    {
        if (rates == null || rates.Rates == null || rates.Rates.Count == 0 || amount <= 0) return 0;
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return 0;

        var fromRate = FindRate(rates.Rates, from);
        var toRate = FindRate(rates.Rates, to);

        if (fromRate <= 0) fromRate = 1;
        if (toRate <= 0) toRate = 1;

        var inBase = amount / fromRate;
        return inBase * toRate;
    }

    private static double FindRate(Dictionary<string, double> dict, string currency)
    {
        if (dict.TryGetValue(currency, out var exact) && exact > 0)
            return exact;

        foreach (var kv in dict)
        {
            if (string.Equals(kv.Key, currency, StringComparison.OrdinalIgnoreCase) && kv.Value > 0)
                return kv.Value;
        }

        return -1;
    }
}