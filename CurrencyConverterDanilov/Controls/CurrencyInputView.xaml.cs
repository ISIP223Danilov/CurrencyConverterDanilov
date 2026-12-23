namespace CurrencyConverterDanilov.Controls;

public partial class CurrencyInputView : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(CurrencyInputView), "Валюта");

    public static readonly BindableProperty AmountProperty =
        BindableProperty.Create(nameof(Amount), typeof(string), typeof(CurrencyInputView), "1", BindingMode.TwoWay);

    public static readonly BindableProperty CurrenciesProperty =
        BindableProperty.Create(nameof(Currencies), typeof(IList<string>), typeof(CurrencyInputView), new List<string>());

    public static readonly BindableProperty SelectedCurrencyProperty =
        BindableProperty.Create(nameof(SelectedCurrency), typeof(string), typeof(CurrencyInputView), "USD", BindingMode.TwoWay);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Amount
    {
        get => (string)GetValue(AmountProperty);
        set => SetValue(AmountProperty, value);
    }

    public IList<string> Currencies
    {
        get => (IList<string>)GetValue(CurrenciesProperty);
        set => SetValue(CurrenciesProperty, value);
    }

    public string SelectedCurrency
    {
        get => (string)GetValue(SelectedCurrencyProperty);
        set => SetValue(SelectedCurrencyProperty, value);
    }

    public CurrencyInputView()
    {
        InitializeComponent();
        if (string.IsNullOrEmpty(SelectedCurrency))
            SelectedCurrency = "USD";
    }
}