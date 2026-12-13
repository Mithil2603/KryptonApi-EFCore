using System.Net;
using KryptonApi_EFCore.Common.Exceptions;
using KryptonApi_EFCore.Data;
using KryptonApi_EFCore.DTOs.Auth;
using KryptonApi_EFCore.DTOs.User;
using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KryptonApi_EFCore.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPasswordHasher<UserDataModel> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(ApplicationDbContext dbContext, IPasswordHasher<UserDataModel> passwordHasher, ITokenService tokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var normalizedEmail = request.Email.ToLower().Trim();

        bool emailExists = await _dbContext.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);

        if (emailExists)
        {
            throw new AppException("Email is already registered.", HttpStatusCode.Conflict);
        }

        var user = new UserDataModel
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = normalizedEmail,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.PasswordHash);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        var TokenResult = _tokenService.CreateToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var hashedRefreshToken = _tokenService.HashRefreshToken(refreshToken);

        _dbContext.RefreshTokens.Add(new RefreshTokenDataModel
        {
            UserId = user.Id,
            TokenHash = hashedRefreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            RevokedAt = null
        });

        await _dbContext.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Token = TokenResult.Token,
            ExpiresAt = TokenResult.ExpiresAt,
            RefreshToken = refreshToken,
            User = new UserResponse { Id = user.Id, Email = user.Email, FirstName = user.FirstName, Role = user.Role }
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var normalizedEmail = request.Email.ToLower().Trim();

        UserDataModel? user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);

        if (user is null)
        {
            throw new AppException("Invalid email or password!", HttpStatusCode.Unauthorized);
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new AppException("Invalid email or password!", HttpStatusCode.Unauthorized);
        }

        var tokenResult = _tokenService.CreateToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var hashedRefreshToken = _tokenService.HashRefreshToken(refreshToken);

        _dbContext.RefreshTokens.Add(new RefreshTokenDataModel
        {
            UserId = user.Id,
            TokenHash = hashedRefreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            RevokedAt = null
        });

        await _dbContext.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Token = tokenResult.Token,
            ExpiresAt = tokenResult.ExpiresAt,
            RefreshToken = refreshToken,
            User = new UserResponse { Id = user.Id, Email = user.Email, FirstName = user.FirstName, Role = user.Role }
        };
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request)
    {
        var hashedRefreshToken = _tokenService.HashRefreshToken(request.RefreshToken);

        var refreshTokenExists = await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == hashedRefreshToken);

        if (refreshTokenExists == null || refreshTokenExists.RevokedAt != null || refreshTokenExists.ExpiresAt < DateTime.UtcNow)
        {
            throw new AppException("Invalid or expired refresh token", HttpStatusCode.Unauthorized);
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(user => user.Id == refreshTokenExists.UserId);

        if (user == null)
        {
            throw new AppException("User cannot be found!", HttpStatusCode.Unauthorized);
        }

        var tokenResult = _tokenService.CreateToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();
        var hashedNewToken = _tokenService.HashRefreshToken(newRefreshToken);

        refreshTokenExists.RevokedAt = DateTime.UtcNow;

        var newRefreshTokenRecord = new RefreshTokenDataModel
        {
            UserId = user.Id,
            TokenHash = hashedNewToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            RevokedAt = null,
        };

        _dbContext.RefreshTokens.Add(newRefreshTokenRecord);
        await _dbContext.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Token = tokenResult.Token,
            RefreshToken = newRefreshToken,
            ExpiresAt = tokenResult.ExpiresAt,
            User = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                Role = user.Role,
            },
        };
    }

    public async Task LogoutAsync(LogoutRequest request)
    {
        var hashedToken = _tokenService.HashRefreshToken(request.RefreshToken);

        var tokenExists = await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == hashedToken);

        if (tokenExists == null) return;

        tokenExists.RevokedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
    }
}