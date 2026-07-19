using CryptoExchange.Models;
using CryptoExchange.Services;
using Polly;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

#region PrivatBank Currency Service
builder.Services.AddHttpClient<ICurrencyRateService, PrivatBankCurrencyService>(client =>
{
    client.BaseAddress = new Uri("https://api.privatbank.ua/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
#endregion

#region Polly Policy
builder.Services.AddHttpClient<ICoinGeckoService, CoinGeckoService>(client =>
{
    client.BaseAddress = new Uri("https://api.coingecko.com/api/v3/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("User-Agent", "CryptoExchangeApp");
})
.AddResilienceHandler("coingecko-pipeline", pipelineBuilder =>
{
    //Fallback strategy
    pipelineBuilder.AddFallback(new Polly.Fallback.FallbackStrategyOptions<HttpResponseMessage>
    {
        FallbackAction = _ =>
            ValueTask.FromResult(Outcome.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new List<CoinDto>
                {
                    new CoinDto { Name = "Сервіс тимчасово недоступний", Symbol = "N/A" , CurrentPrice = 0}
                })
            })),
        ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
            .Handle<Exception>()
            .HandleResult(r => !r.IsSuccessStatusCode)
    });
    //Retry strategy
    pipelineBuilder.AddRetry(new Polly.Retry.RetryStrategyOptions<HttpResponseMessage>
    {
        ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
            .Handle<HttpRequestException>()
            .HandleResult(r => (int)r.StatusCode >= 500 || r.StatusCode == System.Net.HttpStatusCode.RequestTimeout),
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromSeconds(new Random().Next(1, 6)),
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true
    });
    //Circuit breaker strategy
    pipelineBuilder.AddCircuitBreaker(new Polly.CircuitBreaker.CircuitBreakerStrategyOptions<HttpResponseMessage>
    {
        ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
            .Handle<Exception>()
            .HandleResult(r => (int)r.StatusCode >= 500),
        FailureRatio = 0.5, //50% error
        SamplingDuration = TimeSpan.FromSeconds(15),
        MinimumThroughput = 4,
        BreakDuration = TimeSpan.FromSeconds(30)
    });
});
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
