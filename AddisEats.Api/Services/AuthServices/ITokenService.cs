using AddisEats.Api.Models;

namespace AddisEats.Api.Services.AuthServices;

public interface ITokenService
{
    string CreateAccessToken(User user);
}