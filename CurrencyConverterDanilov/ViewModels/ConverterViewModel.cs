using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CurrencyConverterDanilov.Models;
using CurrencyConverterDanilov.Services;

namespace CurrencyConverterDanilov.ViewModels;

public class ConverterViewModel : INotifyPropertyChanged
{
    private readonly IRatesService _ratesService;
    private RatesResponse? _currentRates;

    public ObservableCollection<string> Currencies { get; } = new()
    {
        "USD", "EUR", "RUB", "GBP", "JPY", "CNY", "KZT", "BYN"
    };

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

    public ConverterViewModel(IRatesService ratesService)
    {
        _ratesService = ratesService;
        RefreshCommand = new Command(async () => await LoadRatesAsync(true));
        ConvertCommand = new Command(Recalculate);
    }

    public async Task InitializeAsync()
    {
        await LoadRatesAsync(false);
    }

    public async Task LoadRatesAsync(bool forceRefresh)
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            _currentRates = await _ratesService.GetRatesAsync("USD", forceRefresh);
            if (_ratesService.IsOffline)
            {
                var dt = _ratesService.LastUpdated?.ToString("dd.MM.yyyy HH:mm") ?? "неизвестно";
                StatusText = $"Офлайн-режим. Кэш от {dt}";
            }
            else
            {
                StatusText = $"Онлайн. Обновлено {_ratesService.LastUpdated:HH:mm:ss}";
            }
            Recalculate();
        }
        catch (Exception ex)
        {
            StatusText = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Recalculate()
    {
        if (_currentRates == null) return;

        if (string.IsNullOrWhiteSpace(FromCurrency) || string.IsNullOrWhiteSpace(ToCurrency))
        {
            AmountTo = "0";
            return;
        }

        if (!double.TryParse(AmountFrom.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            AmountTo = "0";
            return;
        }

        var result = _ratesService.Convert(_currentRates, FromCurrency, ToCurrency, amount);
        AmountTo = result.ToString("0.00");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}