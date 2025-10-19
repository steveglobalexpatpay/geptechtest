using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Services
{
    public sealed class FxService : IFxService
    {
        private static readonly Dictionary<string, decimal> _baseRates = new Dictionary<string, decimal>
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

        public Task<decimal> GetExchangeRateAsync(string sourceCurrency, string targetCurrency, DateTime rateDate)
        {
            if (string.Equals(sourceCurrency, targetCurrency, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(1.0m);
            }

            if (_baseRates.TryGetValue(sourceCurrency, out decimal sourceRate) == false)
            {
                throw new ArgumentException($"Unsupported source currency: {sourceCurrency}");
            }

            if (_baseRates.TryGetValue(targetCurrency, out decimal targetRate) == false)
            {
                throw new ArgumentException($"Unsupported target currency: {targetCurrency}");
            }

            if (sourceRate == 0m)
            {
                throw new DivideByZeroException("Source currency rate is zero, cannot compute exchange rate.");
            }

            decimal exchangeRate = targetRate / sourceRate;
            return Task.FromResult(Math.Round(exchangeRate, 4));
        }
    }
}