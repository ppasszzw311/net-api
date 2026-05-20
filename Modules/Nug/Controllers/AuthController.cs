using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Modules.Nug.Data;
using Modules.Nug.Models;

namespace Modules.Nug.Controllers;

[ApiController]
[Route("nug/[controller]")]
public class AuthController : ControllerBase
{
    private const int DefaultAccessTokenMinutes = 15;
    private const int DefaultRefreshTokenDays = 14;

    private readonly INugDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(INugDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.NugUsers
            .FirstOrDefaultAsync(u => u.Id == request.Id && u.Password == request.Password && u.IsActive);

        if (user == null)
        {
            return Unauthorized(new { message = "帳號或密碼錯誤" });
        }

        var tokenPair = await CreateTokenPairAsync(user);

        return Ok(CreateAuthResponse(user, tokenPair));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        var tokenHash = HashToken(request.RefreshToken);
        var storedToken = await _context.NugRefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        if (storedToken?.User == null || !storedToken.IsActive || !storedToken.User.IsActive)
        {
            return Unauthorized(new { message = "Refresh token 已失效" });
        }

        var tokenPair = await CreateTokenPairAsync(storedToken.User);

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.RevokedByIp = GetRequestIp();
        storedToken.ReplacedByTokenHash = HashToken(tokenPair.RefreshToken);
        await _context.SaveChangesAsync();

        return Ok(CreateAuthResponse(storedToken.User, tokenPair));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        var tokenHash = HashToken(request.RefreshToken);
        var storedToken = await _context.NugRefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        if (storedToken != null && storedToken.RevokedAt == null)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            storedToken.RevokedByIp = GetRequestIp();
            await _context.SaveChangesAsync();
        }

        return NoContent();
    }

    private async Task<TokenPair> CreateTokenPairAsync(NugUser user)
    {
        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(GetConfiguredInt("Jwt:AccessTokenMinutes", DefaultAccessTokenMinutes));
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(GetConfiguredInt("Jwt:RefreshTokenDays", DefaultRefreshTokenDays));
        var refreshToken = GenerateRefreshToken();

        _context.NugRefreshTokens.Add(new NugRefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = refreshTokenExpiresAt,
            CreatedByIp = GetRequestIp()
        });

        await _context.SaveChangesAsync();

        return new TokenPair(
            GenerateAccessToken(user, accessTokenExpiresAt),
            accessTokenExpiresAt,
            refreshToken,
            refreshTokenExpiresAt);
    }

    private object CreateAuthResponse(NugUser user, TokenPair tokenPair)
    {
        return new
        {
            accessToken = tokenPair.AccessToken,
            token = tokenPair.AccessToken,
            accessTokenExpiresAt = tokenPair.AccessTokenExpiresAt,
            refreshToken = tokenPair.RefreshToken,
            refreshTokenExpiresAt = tokenPair.RefreshTokenExpiresAt,
            tokenType = "Bearer",
            user = new
            {
                id = user.Id,
                name = user.Name,
                isActive = user.IsActive
            }
        };
    }

    private string GenerateAccessToken(NugUser user, DateTime expiresAt)
    {
        var jwtKey = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            throw new InvalidOperationException("Jwt:Key is not configured.");
        }

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Name, user.Name ?? string.Empty),
            new Claim("isActive", user.IsActive.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private static string HashToken(string token)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hashBytes);
    }

    private int GetConfiguredInt(string key, int fallback)
    {
        var value = _configuration.GetValue<int?>(key);
        return value is > 0 ? value.Value : fallback;
    }

    private string? GetRequestIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    private sealed record TokenPair(
        string AccessToken,
        DateTime AccessTokenExpiresAt,
        string RefreshToken,
        DateTime RefreshTokenExpiresAt);
}

public class LoginRequest
{
    public string Id { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
