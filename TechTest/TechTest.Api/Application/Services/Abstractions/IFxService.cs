namespace TechTest.Api.Application.Services.Abstractions
{
    public interface IFxService
    {
        Task<decimal> GetExchangeRateAsync(string sourceCurrency, string targetCurrency, DateTime rateDate);
    }
}