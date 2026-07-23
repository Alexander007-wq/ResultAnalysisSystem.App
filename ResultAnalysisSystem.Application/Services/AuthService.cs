using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ResultAnalysisSystem.Application.Contracts;
using ResultAnalysisSystem.Application.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ResultAnalysisSystem.Application.Services;

public class AuthService(IConfiguration configuration) : IAuthService
{
    public LoginResponseDto? Login(LoginDto loginDto)
    {
        var configuredUsername = configuration["AdminCredentials:Username"];
        var configuredPassword = configuration["AdminCredentials:Password"];

        if (loginDto.Username != configuredUsername || loginDto.Password != configuredPassword)
        {
            return null;
        }

        return GenerateJwtToken(loginDto.Username);
    }

    private LoginResponseDto GenerateJwtToken(string username)
    {
        var issuer = configuration["JwtSettings:Issuer"];
        var audience = configuration["JwtSettings:Audience"];
        var key = configuration["JwtSettings:Key"];
        var expiryMinutes = Convert.ToInt32(configuration["JwtSettings:ExpiryMinutes"]);

        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new List<Claim>
        {
            new (ClaimTypes.Name, username),
            new (ClaimTypes.Role, "Admin")
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            TokenType = "Bearer"
        };
    }
}