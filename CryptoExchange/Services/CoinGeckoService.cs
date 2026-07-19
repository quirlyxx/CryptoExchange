using CryptoExchange.Models;

namespace CryptoExchange.Services
{
    public class CoinGeckoService : ICoinGeckoService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CoinGeckoService> _logger;

        public CoinGeckoService(HttpClient httpClient, ILogger<CoinGeckoService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IEnumerable<CoinDto>> GetCoinsAsync(string? query = null)
        {
            try 
            {
                var response = await _httpClient.GetAsync("coins/markets?vs_currency=usd&order=market_cap_desc&per_page=100&page=1&sparkline=false");
                if (response.IsSuccessStatusCode)
                { 
                    var coins = await response.Content.ReadFromJsonAsync<IEnumerable<CoinDto>>();
                    if (coins == null)
                    {
                        return Enumerable.Empty<CoinDto>();
                    }
                    if (string.IsNullOrWhiteSpace(query))
                    {
                        return coins;
                    }
                    return coins.Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || c.Symbol.Contains(query, StringComparison.OrdinalIgnoreCase));
                }
                _logger.LogWarning($"API return error: {response.StatusCode}");
                return Enumerable.Empty<CoinDto>();
            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, "Error fetch data from CoinGecko API");
                throw; //Polly обробить помилку
            }
        }
    }
}
