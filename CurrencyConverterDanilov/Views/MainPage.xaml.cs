using System.ComponentModel;
using CurrencyConverterDanilov.ViewModels;

namespace CurrencyConverterDanilov.Views;

public partial class MainPage : ContentPage
{
    private readonly ConverterViewModel _vm;

    public MainPage(ConverterViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        _vm.PropertyChanged += OnVmPropertyChanged;

        Loaded += async (_, _) => await _vm.InitializeAsync();
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ConverterViewModel.AmountTo))
            ToInput.Amount = _vm.AmountTo;
        else if (e.PropertyName == nameof(ConverterViewModel.FromCurrency))
        {
            if (!string.IsNullOrEmpty(_vm.FromCurrency))
                FromInput.SelectedCurrency = _vm.FromCurrency;
        }
        else if (e.PropertyName == nameof(ConverterViewModel.ToCurrency))
        {
            if (!string.IsNullOrEmpty(_vm.ToCurrency))
                ToInput.SelectedCurrency = _vm.ToCurrency;
        }
    }

    private void OnConvertClicked(object? sender, EventArgs e)
    {
        _vm.FromCurrency = FromInput.SelectedCurrency;
        _vm.ToCurrency = ToInput.SelectedCurrency;
        _vm.ForceConvert();
        ToInput.Amount = _vm.AmountTo;
    }

    private void OnSwapClicked(object? sender, EventArgs e)
    {
        _vm.ForceSwap();
        FromInput.SelectedCurrency = _vm.FromCurrency ?? "USD";
        ToInput.SelectedCurrency = _vm.ToCurrency ?? "RUB";
        _vm.ForceConvert();
        ToInput.Amount = _vm.AmountTo;
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await _vm.LoadRatesAsync(true);
        ToInput.Amount = _vm.AmountTo;
    }

    private void OnSortClicked(object? sender, EventArgs e)
    {
        _vm.ToggleSort();
    }
}