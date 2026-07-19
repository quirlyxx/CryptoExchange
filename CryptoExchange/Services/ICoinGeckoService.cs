using CryptoExchange.Models;

namespace CryptoExchange.Services
{
    public interface ICoinGeckoService
    {
        Task<IEnumerable<CoinDto>> GetCoinsAsync(string? query = null);
    }
}
