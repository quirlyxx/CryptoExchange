using CryptoExchange.Models;
using CryptoExchange.Services;
using Microsoft.AspNetCore.Mvc;

namespace CryptoExchange.Controllers
{
    public class CoinController : Controller
    {
        private readonly ICoinGeckoService _coinGeckoService;
        private readonly ICurrencyRateService _currencyRateService;
        private readonly ILogger<MarketController> _logger;

        public CoinController(ICoinGeckoService coinGeckoService, ICurrencyRateService currencyRateService, ILogger<MarketController> logger)
        {
            _coinGeckoService = coinGeckoService;
            _currencyRateService = currencyRateService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CoinSearchViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Search(CoinSearchViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.SearchQuery))
            { 
                return View("Index", model);
            }
            try
            {
                var dtos = await _coinGeckoService.GetCoinsAsync(model.SearchQuery.Trim());
                var usdToUahRate = await _currencyRateService.GetUsdToUahRateAsync();
                ViewBag.UsdToUahRate = usdToUahRate;

                model.Results = dtos.Select(d => new CoinViewModel
                {
                    Id = d.Id,
                    Symbol = d.Symbol,
                    Name = d.Name,
                    Image = d.Image,
                    CurrentPrice = d.CurrentPrice ?? 0,
                    CurrentPriceUah = (d.CurrentPrice ?? 0) * usdToUahRate,
                    MarketCap = d.MarketCap ?? 0,
                    MarketCapRank = d.MarketCapRank ?? 0,
                    PriceChangePercentage24h = d.PriceChangePercentage24h ?? 0
                }).ToList();
                _logger.LogInformation($"Запит {model.SearchQuery.Trim()} успішний отримано: {model.Results.Count()} записів");
                if (!model.Results.Any())
                {
                    model.ErrorMessage = $"Нічого не знайдено за вашим запитом {model.SearchQuery.Trim()} .";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Помилка під час обробки запиту {model.SearchQuery.Trim()}");
                model.ErrorMessage = $"Помилка під час обробки запиту {model.SearchQuery.Trim()}. Будь ласка, спробуйте ще раз пізніше.";
            }
            return View("Index", model);
        }
    }
}
