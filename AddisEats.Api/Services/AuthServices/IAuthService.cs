using AddisEats.Api.Common;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Services.AuthServices;

public interface IAuthService
{
    Result<AuthUserDto> Register(RegisterRequest request);
    Result<AuthTokenResponse> Login(LoginRequest request);
    Result<AuthTokenResponse> Refresh(string refreshToken);
    Result<bool> Logout(string refreshToken);
}