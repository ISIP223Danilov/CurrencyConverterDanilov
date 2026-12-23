using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CurrencyConverterDanilov.Models;

namespace CurrencyConverterDanilov.Services;

public interface IRatesService
{
    Task<RatesResponse> GetRatesAsync(string baseCurrency, bool forceRefresh = false);
    double Convert(RatesResponse rates, string from, string to, double amount);
    bool IsOffline { get; }
    DateTime? LastUpdated { get; }
}