using System.Collections.Generic;

namespace TechTest.Api.Services
{
    public static class MockFxService
    {
        // Mock exchange rates data (base rates against USD)
        private static readonly Dictionary<string, decimal> _baseRates = new()
        {
            { "USD", 1.0000m },
            { "EUR", 0.8500m },
            { "GBP", 0.7500m },
            { "JPY", 150.0000m },
            { "CAD", 1.3500m },
            { "AUD", 1.5000m },
            { "CHF", 0.9000m },
            { "CNY", 7.2000m },
            { "INR", 83.0000m },
            { "SGD", 1.3500m },
            { "KRW", 1320.0000m },
            { "MXN", 17.5000m },
            { "BRL", 5.0000m },
            { "ZAR", 18.5000m },
            { "SEK", 10.5000m },
            { "NOK", 10.8000m },
            { "DKK", 6.8000m },
            { "PLN", 4.2000m },
            { "CZK", 22.5000m },
            { "HUF", 360.0000m }
        };

        public static Task<decimal> GetExchangeRateAsync(string sourceCurrency, string targetCurrency, DateTime rateDate)
        {
            if (sourceCurrency == targetCurrency)
                return Task.FromResult(1.0m);

            if (!_baseRates.TryGetValue(sourceCurrency, out var sourceRate))
                throw new ArgumentException($"Unsupported source currency: {sourceCurrency}");

            if (!_baseRates.TryGetValue(targetCurrency, out var targetRate))
                throw new ArgumentException($"Unsupported target currency: {targetCurrency}");

            var exchangeRate = targetRate / sourceRate;

            return Task.FromResult(Math.Round(exchangeRate, 4));
        }
    }
}