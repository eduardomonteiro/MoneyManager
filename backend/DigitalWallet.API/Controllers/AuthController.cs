using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Auth;
using DigitalWallet.Domain.Entities;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly TokenService _tokenService;
    private readonly TurnstileService _turnstile;
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(UserManager<AppUser> um, TokenService ts, TurnstileService tv, AppDbContext db, IConfiguration cfg)
    { _userManager = um; _tokenService = ts; _turnstile = tv; _db = db; _config = cfg; }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!await _turnstile.ValidateAsync(dto.TurnstileToken))
            return BadRequest(ApiResponse<string>.Fail("Bot verification failed."));

        if (!Enum.TryParse<CurrencyCode>(dto.PrimaryCurrency, out var currency))
            return BadRequest(ApiResponse<string>.Fail("Invalid currency."));

        if (!Enum.TryParse<AppLanguage>(dto.PreferredLanguage, out var language))
            language = AppLanguage.en;

        var user = new AppUser
        {
            UserName = dto.Email, Email = dto.Email,
            FirstName = dto.FirstName, LastName = dto.LastName,
            PrimaryCurrency = currency, PreferredLanguage = language
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(ApiResponse<string>.Fail("Registration failed.", result.Errors.Select(e => e.Description).ToList()));

        var authResponse = await BuildAuthResponseAsync(user);
        return Ok(ApiResponse<AuthResponseDto>.Ok(authResponse, "Registration successful."));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!await _turnstile.ValidateAsync(dto.TurnstileToken))
            return BadRequest(ApiResponse<string>.Fail("Bot verification failed."));

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(ApiResponse<string>.Fail("Invalid credentials."));

        var authResponse = await BuildAuthResponseAsync(user);
        return Ok(ApiResponse<AuthResponseDto>.Ok(authResponse));
    }

    [HttpPost("google")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthDto dto)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken,
                new GoogleJsonWebSignature.ValidationSettings { Audience = new[] { _config["Google:ClientId"] } });

            var user = await _userManager.FindByEmailAsync(payload.Email);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = payload.Email, Email = payload.Email,
                    FirstName = payload.GivenName ?? "", LastName = payload.FamilyName ?? "",
                    EmailConfirmed = true
                };
                await _userManager.CreateAsync(user);
            }

            var authResponse = await BuildAuthResponseAsync(user);
            return Ok(ApiResponse<AuthResponseDto>.Ok(authResponse));
        }
        catch { return Unauthorized(ApiResponse<string>.Fail("Invalid Google token.")); }
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var token = await _db.RefreshTokens.Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == dto.RefreshToken);

        if (token == null || !token.IsValid)
            return Unauthorized(ApiResponse<string>.Fail("Invalid or expired refresh token."));

        token.IsRevoked = true;
        var authResponse = await BuildAuthResponseAsync(token.User);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<AuthResponseDto>.Ok(authResponse));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
    {
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == dto.RefreshToken);
        if (token != null) { token.IsRevoked = true; await _db.SaveChangesAsync(); }
        return Ok(ApiResponse<string>.Ok("Logged out."));
    }

    private async Task<AuthResponseDto> BuildAuthResponseAsync(AppUser user)
    {
        var (accessToken, expiresAt) = _tokenService.GenerateAccessToken(user);
        var refreshTokenStr = _tokenService.GenerateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshTokenStr, UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        });
        await _db.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenStr,
            ExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = user.Id, FirstName = user.FirstName, LastName = user.LastName,
                Email = user.Email!, PrimaryCurrency = user.PrimaryCurrency.ToString(),
                PreferredLanguage = user.PreferredLanguage.ToString(),
                IncomeDayOfMonth = user.IncomeDayOfMonth, MigrateOneTimeExpenses = user.MigrateOneTimeExpenses
            }
        };
    }
}
