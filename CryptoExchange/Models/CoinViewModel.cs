using System.Text.Json.Serialization;

namespace CryptoExchange.Models
{
    public class CoinViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public decimal CurrentPrice { get; set; }

        /// <summary>
        /// Ціна монети в гривнях, розрахована за курсом USD/UAH з API ПриватБанку.
        /// </summary>
        public decimal CurrentPriceUah { get; set; }

        public long MarketCap { get; set; }
        
        public int MarketCapRank { get; set; }

        public int MarketPrice { get; set; }

        public double PriceChangePercentage24h { get; set; }
    }

    public class CoinSearchViewModel
    { 
        public string SearchQuery { get; set; } = string.Empty;
        public List<CoinViewModel> Results { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
}
