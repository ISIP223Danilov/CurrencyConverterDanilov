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

    public static readonly BindableProperty IsReadOnlyProperty =
        BindableProperty.Create(nameof(IsReadOnly), typeof(bool), typeof(CurrencyInputView), false);

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Amount { get => (string)GetValue(AmountProperty); set => SetValue(AmountProperty, value); }
    public IList<string> Currencies { get => (IList<string>)GetValue(CurrenciesProperty); set => SetValue(CurrenciesProperty, value); }
    public string SelectedCurrency { get => (string)GetValue(SelectedCurrencyProperty); set => SetValue(SelectedCurrencyProperty, value); }
    public bool IsReadOnly { get => (bool)GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    public CurrencyInputView()
    {
        InitializeComponent();
    }

    private async void OnCurrencyButtonClicked(object? sender, EventArgs e)
    {
        if (Currencies == null || Currencies.Count == 0) return;

        var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
        if (page == null) return;

        var chosen = await page.DisplayActionSheet(
            "Выберите валюту",
            "Отмена",
            null,
            Currencies.ToArray());

        if (!string.IsNullOrEmpty(chosen) && chosen != "Отмена")
        {
            SelectedCurrency = chosen;
        }
    }
}