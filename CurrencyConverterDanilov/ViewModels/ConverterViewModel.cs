using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CurrencyConverterDanilov.Models;
using CurrencyConverterDanilov.Services;

namespace CurrencyConverterDanilov.ViewModels;

public class RateItem
{
    public string Currency { get; set; } = "";
    public string Name { get; set; } = "";
    public string Rate { get; set; } = "";
    public double RateValue { get; set; }
}

public class ConverterViewModel : INotifyPropertyChanged
{
    private readonly IRatesService _ratesService;
    private RatesResponse? _currentRates;
    private List<RateItem> _allRates = new();

    public ObservableCollection<string> Currencies { get; } = new()
    {
        "USD", "EUR", "RUB", "GBP", "JPY", "CNY", "KZT", "BYN", "CHF", "AUD"
    };

    public ObservableCollection<RateItem> FilteredRates { get; } = new();

    public IReadOnlyList<string> Sources => _ratesService.Sources;

    private string _selectedSource = "Open ER API (агрегатор)";
    public string SelectedSource
    {
        get => _selectedSource;
        set
        {
            if (_selectedSource == value) return;
            _selectedSource = value;
            OnPropertyChanged();
            _ = LoadRatesAsync(true);
        }
    }

    private string _searchQuery = "";
    public string SearchQuery
    {
        get => _searchQuery;
        set { _searchQuery = value; OnPropertyChanged(); ApplyFilterAndSort(); }
    }

    private string _tableBaseCurrency = "USD";
    public string TableBaseCurrency
    {
        get => _tableBaseCurrency;
        set
        {
            if (_tableBaseCurrency == value) return;
            _tableBaseCurrency = value;
            OnPropertyChanged();
            RebuildTable();
        }
    }

    private bool _sortAscending = true;
    public bool SortAscending
    {
        get => _sortAscending;
        set
        {
            _sortAscending = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SortButtonText));
            ApplyFilterAndSort();
        }
    }

    public string SortButtonText => SortAscending ? "↑ по возрастанию" : "↓ по убыванию";
    public string TableRateHeader => $"Курс (1 {TableBaseCurrency})";

    private string _amountFrom = "1";
    public string AmountFrom
    {
        get => _amountFrom;
        set { _amountFrom = value; OnPropertyChanged(); Recalculate(); }
    }

    private string _amountTo = "";
    public string AmountTo
    {
        get => _amountTo;
        set { _amountTo = value; OnPropertyChanged(); }
    }

    private string? _fromCurrency = "USD";
    public string? FromCurrency
    {
        get => _fromCurrency;
        set { _fromCurrency = value; OnPropertyChanged(); Recalculate(); }
    }

    private string? _toCurrency = "RUB";
    public string? ToCurrency
    {
        get => _toCurrency;
        set { _toCurrency = value; OnPropertyChanged(); Recalculate(); }
    }

    private string _statusText = "Загрузка курсов...";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }

    public ICommand RefreshCommand { get; }
    public ICommand ConvertCommand { get; }
    public ICommand SwapCommand { get; }

    public ConverterViewModel(IRatesService ratesService)
    {
        _ratesService = ratesService;
        RefreshCommand = new Command(async () => await LoadRatesAsync(true));
        ConvertCommand = new Command(ForceConvert);
        SwapCommand = new Command(ForceSwap);
    }

    public async Task InitializeAsync() => await LoadRatesAsync(false);

    public async Task LoadRatesAsync(bool forceRefresh)
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            _currentRates = await _ratesService.GetRatesAsync("USD", SelectedSource, forceRefresh);
            if (_ratesService.IsOffline)
            {
                var dt = _ratesService.LastUpdated?.ToString("dd.MM.yyyy HH:mm") ?? "неизвестно";
                StatusText = $"Офлайн-режим ({SelectedSource}). Кэш от {dt}";
            }
            else
            {
                var apiDate = string.IsNullOrWhiteSpace(_currentRates.Date) ? "" : $" · курс от {_currentRates.Date}";
                StatusText = $"Онлайн ({SelectedSource}). Обновлено {_ratesService.LastUpdated:HH:mm:ss}{apiDate}";
            }
            RebuildTable();
            Recalculate();
        }
        catch (Exception ex)
        {
            StatusText = $"Ошибка: {ex.Message}";
            await ShowAlert("Ошибка загрузки курсов", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static readonly Dictionary<string, string> CurrencyNames = new()
    {
        ["USD"] = "Доллар США",
        ["EUR"] = "Евро",
        ["RUB"] = "Российский рубль",
        ["GBP"] = "Фунт стерлингов",
        ["JPY"] = "Японская иена",
        ["CNY"] = "Китайский юань",
        ["KZT"] = "Казахстанский тенге",
        ["BYN"] = "Белорусский рубль",
        ["CHF"] = "Швейцарский франк",
        ["AUD"] = "Австралийский доллар",
        ["CAD"] = "Канадский доллар",
        ["AED"] = "Дирхам ОАЭ",
        ["AMD"] = "Армянский драм",
        ["AZN"] = "Азербайджанский манат",
        ["BDT"] = "Бангладешская така",
        ["BHD"] = "Бахрейнский динар",
        ["BOB"] = "Боливийский боливиано",
        ["BRL"] = "Бразильский реал",
        ["SEK"] = "Шведская крона",
        ["NOK"] = "Норвежская крона",
        ["DKK"] = "Датская крона",
        ["PLN"] = "Польский злотый",
        ["CZK"] = "Чешская крона",
        ["HUF"] = "Венгерский форинт",
        ["TRY"] = "Турецкая лира",
        ["INR"] = "Индийская рупия",
        ["KRW"] = "Южнокорейская вона",
        ["SGD"] = "Сингапурский доллар",
        ["HKD"] = "Гонконгский доллар",
        ["MXN"] = "Мексиканское песо",
        ["ZAR"] = "Южноафриканский рэнд",
        ["NZD"] = "Новозеландский доллар",
        ["UAH"] = "Украинская гривна",
        ["GEL"] = "Грузинский лари",
        ["ILS"] = "Израильский шекель",
        ["THB"] = "Тайский бат",
        ["IDR"] = "Индонезийская рупия",
        ["MYR"] = "Малайзийский ринггит",
        ["PHP"] = "Филиппинское песо",
        ["VND"] = "Вьетнамский донг",
    };

    private static string GetName(string code)
    {
        if (CurrencyNames.TryGetValue(code, out var name)) return name;
        return "—";
    }

    private void RebuildTable()
    {
        _allRates = new List<RateItem>();
        if (_currentRates == null) { ApplyFilterAndSort(); return; }

        var baseCode = TableBaseCurrency ?? "USD";
        if (!_currentRates.Rates.TryGetValue(baseCode, out var baseRate) || baseRate <= 0)
            baseRate = 1;

        foreach (var kv in _currentRates.Rates)
        {
            var relative = kv.Value / baseRate; // сколько единиц валюты за 1 baseCode
            _allRates.Add(new RateItem
            {
                Currency = kv.Key,
                Name = GetName(kv.Key),
                RateValue = relative,
                Rate = relative.ToString("0.0000", CultureInfo.InvariantCulture)
            });
        }

        OnPropertyChanged(nameof(TableRateHeader));
        ApplyFilterAndSort();
    }

    private void ApplyFilterAndSort()
    {
        IEnumerable<RateItem> query = _allRates;

        var q = (SearchQuery ?? "").Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(x =>
                x.Currency.ToLowerInvariant().Contains(q) ||
                x.Name.ToLowerInvariant().Contains(q));
        }

        query = SortAscending
            ? query.OrderBy(x => x.RateValue)
            : query.OrderByDescending(x => x.RateValue);

        FilteredRates.Clear();
        foreach (var item in query)
            FilteredRates.Add(item);
    }

    public void ToggleSort()
    {
        SortAscending = !SortAscending;
    }

    public void ForceConvert()
    {
        if (_currentRates == null)
        {
            _ = ShowAlert("Нет данных", "Курсы ещё не загружены. Нажмите «Обновить курсы».");
            return;
        }

        var raw = (AmountFrom ?? "").Trim().Replace(',', '.');
        if (!double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            _ = ShowAlert("Некорректная сумма", "Введите число больше 0.");
            return;
        }

        if (string.IsNullOrWhiteSpace(FromCurrency) || string.IsNullOrWhiteSpace(ToCurrency))
        {
            _ = ShowAlert("Валюты не выбраны", "Выберите валюты в обоих полях.");
            return;
        }

        var result = _ratesService.Convert(_currentRates, FromCurrency, ToCurrency, amount);
        AmountTo = result.ToString("0.00");
        OnPropertyChanged(nameof(AmountTo));
    }

    public void ForceSwap()
    {
        var tmp = FromCurrency;
        FromCurrency = ToCurrency;
        ToCurrency = tmp;
        ForceConvert();
    }

    private void Recalculate()
    {
        if (_currentRates == null) { AmountTo = "0"; return; }
        if (string.IsNullOrWhiteSpace(FromCurrency) || string.IsNullOrWhiteSpace(ToCurrency)) { AmountTo = "0"; return; }

        var raw = (AmountFrom ?? "").Trim().Replace(',', '.');
        if (!double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            AmountTo = "0";
            return;
        }

        var result = _ratesService.Convert(_currentRates, FromCurrency, ToCurrency, amount);
        AmountTo = result.ToString("0.00");
        OnPropertyChanged(nameof(AmountTo));
    }

    private async Task ShowAlert(string title, string message)
    {
        try
        {
            var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
            if (page != null)
                await page.DisplayAlert(title, message, "OK");
        }
        catch { }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}