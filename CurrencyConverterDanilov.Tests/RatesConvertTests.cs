using CurrencyConverterDanilov.Models;
using Xunit;

namespace CurrencyConverterDanilov.Tests;
//
public class RatesConvertTests
{
    private static RatesResponse Sample() => FakeRatesService.Sample();

    private static double Convert(string? from, string? to, double amount) =>
        new FakeRatesService().Convert(Sample(), from, to, amount);

    [Fact] public void T01_USD_RUB() => Assert.Equal(82.67, Convert("USD", "RUB", 1), 2);
    [Fact] public void T02_RUB_USD() => Assert.Equal(1.0 / 82.67, Convert("RUB", "USD", 1), 4);
    [Fact] public void T03_USD_USD() => Assert.Equal(100, Convert("USD", "USD", 100), 2);
    [Fact] public void T04_RUB_RUB() => Assert.Equal(100, Convert("RUB", "RUB", 100), 2);
    [Fact] public void T05_EUR_USD() => Assert.Equal(1 / 0.92, Convert("EUR", "USD", 1), 4);
    [Fact] public void T06_JPY_CNY() => Assert.Equal(7.2 / 149.5, Convert("JPY", "CNY", 1), 6);
    [Fact] public void T07_CNY_RUB() => Assert.Equal(82.67 / 7.2, Convert("CNY", "RUB", 1), 2);
    [Fact] public void T08_Zero() => Assert.Equal(0, Convert("USD", "RUB", 0));
    [Fact] public void T09_Negative() => Assert.Equal(0, Convert("USD", "RUB", -10));
    [Fact] public void T10_FromNull() => Assert.Equal(0, Convert(null, "RUB", 10));
    [Fact] public void T11_ToNull() => Assert.Equal(0, Convert("USD", null, 10));
    [Fact] public void T12_FromEmpty() => Assert.Equal(0, Convert("", "RUB", 10));
    [Fact] public void T13_UnknownFallback() => Assert.Equal(10, Convert("XXX", "USD", 10), 2);
    [Fact] public void T14_CaseInsensitive() => Assert.Equal(82.67, Convert("usd", "rub", 1), 2);
    [Fact] public void T15_SmallAmount() => Assert.True(Convert("USD", "RUB", 0.0001) > 0);
    [Fact] public void T16_LargeAmount() => Assert.True(Convert("USD", "RUB", 1_000_000) > 0);
    [Fact] public void T17_NotNaN() => Assert.False(double.IsNaN(Convert("USD", "RUB", 1)));
    [Fact] public void T18_NotInf() => Assert.False(double.IsInfinity(Convert("USD", "RUB", 1)));
    [Fact] public void T19_RatesNull() => Assert.Equal(0, new FakeRatesService().Convert(new RatesResponse { Base = "USD", Rates = null! }, "USD", "RUB", 10));
    [Fact] public void T20_RatesEmpty() => Assert.Equal(0, new FakeRatesService().Convert(new RatesResponse { Base = "USD", Rates = new() }, "USD", "RUB", 10));
    [Fact] public void T21_GBP_RUB() => Assert.Equal(82.67 / 0.79, Convert("GBP", "RUB", 1), 2);
    [Fact] public void T22_RUB_GBP() => Assert.Equal(0.79 / 82.67, Convert("RUB", "GBP", 1), 6);
    [Fact] public void T23_EUR_RUB() => Assert.Equal(82.67 / 0.92, Convert("EUR", "RUB", 1), 2);
    [Fact] public void T24_JPY_RUB() => Assert.Equal(82.67 / 149.5, Convert("JPY", "RUB", 1), 6);
    [Fact] public void T25_RUB_JPY() => Assert.Equal(149.5 / 82.67, Convert("RUB", "JPY", 1), 4);
    [Fact] public void T26_GBP_USD() => Assert.Equal(1 / 0.79, Convert("GBP", "USD", 1), 4);
    [Fact] public void T27_USD_EUR() => Assert.Equal(0.92, Convert("USD", "EUR", 1), 2);
    [Fact] public void T28_EUR_GBP() => Assert.Equal(0.79 / 0.92, Convert("EUR", "GBP", 1), 4);
    [Fact] public void T29_GBP_EUR() => Assert.Equal(0.92 / 0.79, Convert("GBP", "EUR", 1), 4);
    [Fact] public void T30_JPY_EUR() => Assert.Equal(0.92 / 149.5, Convert("JPY", "EUR", 1), 6);
    [Fact] public void T31_EUR_JPY() => Assert.Equal(149.5 / 0.92, Convert("EUR", "JPY", 1), 2);
    [Fact] public void T32_USD_CNY() => Assert.Equal(7.2, Convert("USD", "CNY", 1), 2);
    [Fact] public void T33_CNY_USD() => Assert.Equal(1 / 7.2, Convert("CNY", "USD", 1), 4);
    [Fact] public void T34_CNY_EUR() => Assert.Equal(0.92 / 7.2, Convert("CNY", "EUR", 1), 4);
    [Fact] public void T35_EUR_CNY() => Assert.Equal(7.2 / 0.92, Convert("EUR", "CNY", 1), 2);
    [Fact] public void T36_GBP_CNY() => Assert.Equal(7.2 / 0.79, Convert("GBP", "CNY", 1), 2);
    [Fact] public void T37_CNY_GBP() => Assert.Equal(0.79 / 7.2, Convert("CNY", "GBP", 1), 4);
    [Fact] public void T38_JPY_USD() => Assert.Equal(1 / 149.5, Convert("JPY", "USD", 1), 6);
    [Fact] public void T39_USD_JPY() => Assert.Equal(149.5, Convert("USD", "JPY", 1), 2);
    [Fact] public void T40_HalfAmount() => Assert.Equal(41.335, Convert("USD", "RUB", 0.5), 3);
}