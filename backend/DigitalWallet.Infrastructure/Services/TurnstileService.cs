using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace DigitalWallet.Infrastructure.Services;

public class TurnstileService
{
    private readonly HttpClient _http;
    private readonly string _secretKey;

    public TurnstileService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _secretKey = config["Turnstile:SecretKey"] ?? "1x0000000000000000000000000000000AA";
    }

    public async Task<bool> ValidateAsync(string token)
    {
        if (string.IsNullOrEmpty(token)) return false;
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string,string>("secret", _secretKey),
            new KeyValuePair<string,string>("response", token)
        });
        var res = await _http.PostAsync("https://challenges.cloudflare.com/turnstile/v0/siteverify", content);
        var body = await res.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("success").GetBoolean();
    }
}
