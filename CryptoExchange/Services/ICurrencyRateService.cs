namespace CryptoExchange.Services
{
    public interface ICurrencyRateService
    {
        /// <summary>
        /// Повертає актуальний курс продажу долара США до гривні (USD/UAH),
        /// отриманий через публічне API ПриватБанку.
        /// </summary>
        Task<decimal> GetUsdToUahRateAsync();
    }
}
