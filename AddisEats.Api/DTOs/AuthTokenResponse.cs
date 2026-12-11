namespace AddisEats.Api.DTOs;

public record AuthTokenResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresInMinutes
);