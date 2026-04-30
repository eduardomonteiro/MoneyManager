using System.Security.Claims;
using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Auth;
using DigitalWallet.Application.DTOs.Users;
using DigitalWallet.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DigitalWallet.Domain.Entities;

namespace DigitalWallet.API.Controllers;

[ApiController, Route("api/users"), Authorize]
public class UsersController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    public UsersController(UserManager<AppUser> um) => _userManager = um;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var user = await _userManager.FindByIdAsync(UserId);
        if (user == null) return NotFound();
        return Ok(ApiResponse<UserDto>.Ok(new UserDto
        {
            Id = user.Id, FirstName = user.FirstName, LastName = user.LastName,
            Email = user.Email!, PrimaryCurrency = user.PrimaryCurrency.ToString(),
            PreferredLanguage = user.PreferredLanguage.ToString(),
            IncomeDayOfMonth = user.IncomeDayOfMonth, MigrateOneTimeExpenses = user.MigrateOneTimeExpenses
        }));
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(UserId);
        if (user == null) return NotFound();

        if (dto.FirstName != null) user.FirstName = dto.FirstName;
        if (dto.LastName != null) user.LastName = dto.LastName;
        if (dto.IncomeDayOfMonth.HasValue) user.IncomeDayOfMonth = dto.IncomeDayOfMonth.Value;
        if (dto.MigrateOneTimeExpenses.HasValue) user.MigrateOneTimeExpenses = dto.MigrateOneTimeExpenses.Value;
        if (dto.PrimaryCurrency != null && Enum.TryParse<CurrencyCode>(dto.PrimaryCurrency, out var cur))
            user.PrimaryCurrency = cur;
        if (dto.PreferredLanguage != null && Enum.TryParse<AppLanguage>(dto.PreferredLanguage, out var lang))
            user.PreferredLanguage = lang;

        await _userManager.UpdateAsync(user);
        return Ok(ApiResponse<string>.Ok("Profile updated."));
    }
}
