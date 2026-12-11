using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class RefreshTokenData
{
    public static List<RefreshToken> Tokens { get; } = new();
}