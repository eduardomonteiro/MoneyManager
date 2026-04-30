using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace DigitalWallet.Infrastructure.Services;

public class CurrencyExchangeService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;

    public CurrencyExchangeService(HttpClient http, IMemoryCache cache)
    {
        _http = http;
        _cache = cache;
    }

    public async Task<decimal> ConvertAsync(decimal amount, string from, string to)
    {
        if (from == to) return amount;
        var rate = await GetRateAsync(from, to);
        return Math.Round(amount * rate, 4);
    }

    private async Task<decimal> GetRateAsync(string from, string to)
    {
        var cacheKey = $"fx_{from}_{to}";
        if (_cache.TryGetValue(cacheKey, out decimal cached)) return cached;

        var url = $"https://api.frankfurter.app/latest?from={from}&to={to}";
        var response = await _http.GetStringAsync(url);
        using var doc = JsonDocument.Parse(response);
        var rate = doc.RootElement.GetProperty("rates").GetProperty(to).GetDecimal();

        _cache.Set(cacheKey, rate, TimeSpan.FromHours(4));
        return rate;
    }
}
