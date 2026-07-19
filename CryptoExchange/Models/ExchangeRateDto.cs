using System.Text.Json.Serialization;

namespace CryptoExchange.Models
{
    public class ExchangeRateDto
    {
        [JsonPropertyName("ccy")]
        public string Ccy { get; set; } = string.Empty;

        [JsonPropertyName("base_ccy")]
        public string BaseCcy { get; set; } = string.Empty;

        [JsonPropertyName("buy")]
        public decimal Buy { get; set; }

        [JsonPropertyName("sale")]
        public decimal Sale { get; set; }
    }
}
