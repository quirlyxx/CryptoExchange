using CryptoExchange.Models;
using CryptoExchange.Services;
using Microsoft.AspNetCore.Mvc;

namespace CryptoExchange.Controllers
{
    public class MarketController : Controller
    {
        private readonly ICoinGeckoService _coinGeckoService;
        private readonly ICurrencyRateService _currencyRateService;
        private readonly ILogger<MarketController> _logger;

        public MarketController(ICoinGeckoService coinGeckoService, ICurrencyRateService currencyRateService, ILogger<MarketController> logger)
        {
            this._coinGeckoService = coinGeckoService;
            this._currencyRateService = currencyRateService;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var dtos = await _coinGeckoService.GetCoinsAsync();
                var usdToUahRate = await _currencyRateService.GetUsdToUahRateAsync();
                ViewBag.UsdToUahRate = usdToUahRate;

                var viewModel = dtos.Select(d => new CoinViewModel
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
                _logger.LogInformation($"Запит успішний отримано: {viewModel.Count()} записів");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching coin data.");
                ViewBag.ErrorMessage = "An error occurred while fetching coin data. Please try again later.";
                return View(new List<CoinViewModel>());
            }
        }
    }
}
