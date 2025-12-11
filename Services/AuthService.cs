using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StarterPackAPIV2.Constants;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class AuthService(ApplicationDbContext context, IConfiguration configuration, ILogger<AuthService> logger) : IAuthService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger<AuthService> _logger = logger;

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            _logger.LogInformation(LogEvents.Login, "Login attempt for user: {Username}", request.Username);

            // Find user with role
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == request.Username && u.Status);

            if (user == null)
            {
                _logger.LogWarning(LogEvents.LoginFailed, "Login failed: User {Username} not found", request.Username);
                return null;
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning(LogEvents.LoginFailed, "Login failed: Invalid password for user {Username}", request.Username);
                return null;
            }

            // Update last login
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation(LogEvents.Login, "User {Username} logged in successfully", request.Username);

            // Generate tokens
            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();

            // Save refresh token to database
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(
                int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7"));

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = refreshTokenExpiry
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();

            var accessTokenExpiry = DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "30"));

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = accessTokenExpiry,
                RefreshTokenExpiry = refreshTokenExpiry,
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName ?? string.Empty,
                    RoleCode = user.Role.Code,
                    RoleName = user.Role.Name,
                    LastLogin = user.LastLogin
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user {Username}", request.Username);
            return null;
        }
    }

    public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            var tokenEntity = await _context.RefreshTokens
                .Include(rt => rt.User)
                .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken && rt.Status);

            if (tokenEntity == null || tokenEntity.IsRevoked)
            {
                _logger.LogWarning("Refresh token not found or revoked");
                return null;
            }

            if (tokenEntity.ExpiresAt < DateTime.UtcNow)
            {
                _logger.LogWarning("Refresh token expired");
                return null;
            }

            if (!tokenEntity.User.Status)
            {
                _logger.LogWarning("User is inactive");
                return null;
            }

            // Generate new tokens
            var newAccessToken = GenerateAccessToken(tokenEntity.User);
            var newRefreshToken = GenerateRefreshToken();

            // Revoke old refresh token
            tokenEntity.IsRevoked = true;
            tokenEntity.Status = false;

            // Create new refresh token
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(
                int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7"));

            var newRefreshTokenEntity = new RefreshToken
            {
                UserId = tokenEntity.User.Id,
                Token = newRefreshToken,
                ExpiresAt = refreshTokenExpiry
            };

            _context.RefreshTokens.Add(newRefreshTokenEntity);
            await _context.SaveChangesAsync();

            var accessTokenExpiry = DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "30"));

            return new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                AccessTokenExpiry = accessTokenExpiry,
                RefreshTokenExpiry = refreshTokenExpiry,
                User = new UserDto
                {
                    Id = tokenEntity.User.Id,
                    Username = tokenEntity.User.Username,
                    Email = tokenEntity.User.Email,
                    FullName = tokenEntity.User.FullName ?? string.Empty,
                    RoleCode = tokenEntity.User.Role.Code,
                    RoleName = tokenEntity.User.Role.Name,
                    LastLogin = tokenEntity.User.LastLogin
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return null;
        }
    }

    public async Task<bool> RevokeTokenAsync(string refreshToken)
    {
        try
        {
            var tokenEntity = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken && rt.Status);

            if (tokenEntity == null)
            {
                return false;
            }

            tokenEntity.IsRevoked = true;
            tokenEntity.Status = false;
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking token");
            return false;
        }
    }

    public async Task LogoutAsync(Guid userId)
    {
        try
        {
            var userTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.Status && !rt.IsRevoked)
                .ToListAsync();

            foreach (var token in userTokens)
            {
                token.IsRevoked = true;
                token.Status = false;
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout for user {UserId}", userId);
        }
    }

    private string GenerateAccessToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"] ?? "your-super-secret-key-at-least-32-characters-long"));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.Code),
            new Claim(ClaimTypeConstants.RoleId, user.RoleId.ToString()),
            new Claim(ClaimTypeConstants.FullName, user.FullName ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "StarterPackAPI",
            audience: _configuration["Jwt:Audience"] ?? "StarterPackAPIUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "30")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
