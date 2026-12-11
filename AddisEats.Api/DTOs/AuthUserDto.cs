namespace AddisEats.Api.DTOs;

public record AuthUserDto(
    int Id,
    string FullName,
    string Phone,
    string Role
);