using System.Security.Cryptography;
using AddisEats.Api.Common;
using AddisEats.Api.Data;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.AuthServices;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IPasswordHasher<User> hasher,
        ITokenService tokenService)
    {
        _hasher = hasher;
        _tokenService = tokenService;
    }

    public Result<AuthUserDto> Register(RegisterRequest request)
    {
        var existingUser = UserData.Users.FirstOrDefault(
            u => u.Phone == request.Phone);

        if (existingUser is not null)
        {
            return Result<AuthUserDto>.Fail(
                "DUPLICATE_RESOURCE",
                "An account with this phone number already exists.",
                409);
        }

        var user = new User
        {
            Id = UserData.Users.Count == 0
                ? 1
                : UserData.Users.Max(u => u.Id) + 1,

            FullName = request.FullName,
            Phone = request.Phone,
            Role = "Customer"
        };

        user.PasswordHash = _hasher.HashPassword(
            user,
            request.Password);

        UserData.Users.Add(user);

        var response = new AuthUserDto(
            user.Id,
            user.FullName,
            user.Phone,
            user.Role);

        return Result<AuthUserDto>.Ok(response);
    }

    public Result<AuthTokenResponse> Login(LoginRequest request)
    {
        var user = UserData.Users.FirstOrDefault(
            u => u.Phone == request.Phone);

        if (user is null)
        {
            return InvalidCredentials();
        }

        var verification = _hasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verification == PasswordVerificationResult.Failed)
        {
            return InvalidCredentials();
        }

        var accessToken = _tokenService.CreateAccessToken(user);

        var refreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        RefreshTokenData.Tokens.Add(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresUtc = DateTime.UtcNow.AddDays(14)
        });

        var response = new AuthTokenResponse(
            accessToken,
            refreshToken,
            15);

        return Result<AuthTokenResponse>.Ok(response);
    }

    public Result<AuthTokenResponse> Refresh(string refreshToken)
    {
        var storedToken = RefreshTokenData.Tokens
            .FirstOrDefault(t => t.Token == refreshToken);

        if (storedToken == null)
        {
            return Result<AuthTokenResponse>.Fail(
                "INVALID_REFRESH_TOKEN",
                "Invalid refresh token.",
                401
            );
        }

        if (storedToken.RevokedUtc != null)
        {
            if (storedToken.ReplacedBy != null)
            {
                foreach (var token in RefreshTokenData.Tokens
                    .Where(t => t.UserId == storedToken.UserId && t.RevokedUtc == null))
                {
                    token.RevokedUtc = DateTime.UtcNow;
                }
            }

            return Result<AuthTokenResponse>.Fail(
                "INVALID_REFRESH_TOKEN",
                "Refresh token is no longer valid.",
                401
            );
        }

        if (storedToken.ExpiresUtc <= DateTime.UtcNow)
        {
            return Result<AuthTokenResponse>.Fail(
                "EXPIRED_REFRESH_TOKEN",
                "Refresh token has expired.",
                401
            );
        }

        var user = UserData.Users
            .FirstOrDefault(u => u.Id == storedToken.UserId);

        if (user == null)
        {
            return Result<AuthTokenResponse>.Fail(
                "INVALID_REFRESH_TOKEN",
                "Associated user was not found.",
                401
            );
        }

        var now = DateTime.UtcNow;
        var newRefreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64)
        );

        storedToken.RevokedUtc = now;
        storedToken.ReplacedBy = newRefreshToken;

        RefreshTokenData.Tokens.Add(new RefreshToken
        {
            Token = newRefreshToken,
            UserId = user.Id,
            ExpiresUtc = now.AddDays(14)
        });

        var accessToken = _tokenService.CreateAccessToken(user);

        return Result<AuthTokenResponse>.Ok(
            new AuthTokenResponse(
                accessToken,
                newRefreshToken,
                15
            )
        );
    }

    public Result<bool> Logout(string refreshToken)
    {
        var storedToken = RefreshTokenData.Tokens
            .FirstOrDefault(t => t.Token == refreshToken);

        if (storedToken == null || storedToken.RevokedUtc != null)
        {
            return Result<bool>.Fail(
                "INVALID_REFRESH_TOKEN",
                "Refresh token is invalid or already revoked.",
                401
            );
        }

        storedToken.RevokedUtc = DateTime.UtcNow;

        return Result<bool>.Ok(true);
    }

    private static Result<AuthTokenResponse> InvalidCredentials()
    {
        return Result<AuthTokenResponse>.Fail(
            "INVALID_CREDENTIALS",
            "Invalid phone number or password.",
            401);
    }
}