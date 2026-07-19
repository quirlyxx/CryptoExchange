using CryptoExchange.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CryptoExchange.Services
{
    public class PrivatBankCurrencyService : ICurrencyRateService
    {
        private const string CacheKey = "UsdToUahRate";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        // Запасний (fallback) курс, який використовується, якщо API ПриватБанку недоступне
        // і в кеші ще немає жодного отриманого значення.
        private const decimal FallbackRate = 41.5m;

        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PrivatBankCurrencyService> _logger;

        public PrivatBankCurrencyService(HttpClient httpClient, IMemoryCache cache, ILogger<PrivatBankCurrencyService> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<decimal> GetUsdToUahRateAsync()
        {
            if (_cache.TryGetValue(CacheKey, out decimal cachedRate))
            {
                return cachedRate;
            }

            try
            {
                // coursid=5 — курс безготівкового обміну (курс карток) ПриватБанку
                var rates = await _httpClient.GetFromJsonAsync<List<ExchangeRateDto>>(
                    "p24api/pubinfo?json&exchange&coursid=5");

                var usdRate = rates?.FirstOrDefault(r =>
                    string.Equals(r.Ccy, "USD", StringComparison.OrdinalIgnoreCase));

                if (usdRate != null && usdRate.Sale > 0)
                {
                    _cache.Set(CacheKey, usdRate.Sale, CacheDuration);
                    _cache.Set(CacheKey + "_last", usdRate.Sale, TimeSpan.FromHours(24));
                    return usdRate.Sale;
                }

                _logger.LogWarning("Курс USD не знайдено у відповіді API ПриватБанку.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка під час отримання курсу валют з API ПриватБанку.");
            }

            // Якщо в кеші вже було якесь попереднє значення (навіть протерміноване) — краще
            // повернути його, ніж жорстко зашитий fallback.
            if (_cache.TryGetValue(CacheKey + "_last", out decimal lastKnownRate))
            {
                return lastKnownRate;
            }

            return FallbackRate;
        }
    }
}
