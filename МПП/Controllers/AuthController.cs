using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RockShop.Web.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _configuration;

    public AuthController(UserManager<User> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = new User
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            CreatedAt = DateTime.UtcNow
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        await _userManager.AddToRoleAsync(user, "User");
        // Автоматический вход (генерируем токены)
        return await GenerateAndSetTokens(user, rememberMe: false);
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            return Unauthorized(new { message = "Неверный email или пароль" });

        // Если у пользователя включена 2FA – не выдаём токены сразу, а требуем код
        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            // Генерируем одноразовый токен для 2FA (храним временно)
            var twoFactorToken = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider);
            // В реальности токен отправляем на email или через SMS, но для упрощения вернём специальный ответ
            return Ok(new { requiresTwoFactor = true, userId = user.Id });
        }

        return await GenerateAndSetTokens(user, model.RememberMe);
    }

    // POST: api/auth/login-2fa
    [HttpPost("login-2fa")]
    public async Task<IActionResult> LoginWith2FA([FromBody] TwoFactorLoginModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null) return Unauthorized();

        var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, model.Code);
        if (!isValid) return BadRequest(new { message = "Неверный код 2FA" });

        return await GenerateAndSetTokens(user, model.RememberMe);
    }

    // POST: api/auth/enable-2fa
    [Authorize]
    [HttpPost("enable-2fa")]
    public async Task<IActionResult> Enable2FA()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        // Генерируем ключ для аутентификатора
        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(key))
        {
            await _userManager.ResetAuthenticatorKeyAsync(user);
            key = await _userManager.GetAuthenticatorKeyAsync(user);
        }

        // Формируем URL для QR-кода (otpauth://totp/...)
        var issuer = "RockShop";
        var qrCodeUrl = $"otpauth://totp/{issuer}:{user.Email}?secret={key}&issuer={issuer}";

        return Ok(new { qrCodeUrl, key });
    }

    // POST: api/auth/confirm-2fa
    [Authorize]
    [HttpPost("confirm-2fa")]
    public async Task<IActionResult> Confirm2FA([FromBody] TwoFactorConfirmModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, model.Code);
        if (!isValid) return BadRequest(new { message = "Неверный код" });

        await _userManager.SetTwoFactorEnabledAsync(user, true);
        return Ok(new { message = "2FA успешно включена" });
    }

    // POST: api/auth/refresh
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        // Получаем refresh-токен из HttpOnly cookie
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized();

        var user = _userManager.Users.FirstOrDefault(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiryTime > DateTime.UtcNow);
        if (user == null) return Unauthorized();

        return await GenerateAndSetTokens(user, rememberMe: false);
    }

    // POST: api/auth/logout
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userManager.UpdateAsync(user);
        }
        Response.Cookies.Delete("refreshToken");
        return Ok(new { message = "Выход выполнен" });
    }

    // Вспомогательный метод – генерация токенов и установка cookie
    private async Task<IActionResult> GenerateAndSetTokens(User user, bool rememberMe)
    {
        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        // Срок жизни refresh-токена: 7 дней или 30 дней (Remember Me)
        var refreshExpiry = rememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddDays(7);
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = refreshExpiry;
        await _userManager.UpdateAsync(user);

        // Устанавливаем HttpOnly cookie (secure = true для HTTPS, SameSite = Strict)
        Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = refreshExpiry
        });

        return Ok(new TokenResponse
        {
            AccessToken = accessToken,
            ExpiresIn = 900 // 15 минут
        });
    }

    // Генерация access-токена (без изменений)
    private string GenerateAccessToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);
        var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, user.UserName)
        };
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["AccessTokenValidityMinutes"])),
            signingCredentials: signingCredentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}

// Модели
public class RegisterModel { public string Email { get; set; } public string FullName { get; set; } public string Password { get; set; } }
public class LoginModel { public string Email { get; set; } public string Password { get; set; } public bool RememberMe { get; set; } }
public class TwoFactorLoginModel { public string UserId { get; set; } public string Code { get; set; } public bool RememberMe { get; set; } }
public class TwoFactorConfirmModel { public string Code { get; set; } }
public class TokenResponse { public string AccessToken { get; set; } public int ExpiresIn { get; set; } }