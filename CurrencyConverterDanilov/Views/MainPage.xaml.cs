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
        Loaded += async (_, _) => await _vm.InitializeAsync();
    }
}