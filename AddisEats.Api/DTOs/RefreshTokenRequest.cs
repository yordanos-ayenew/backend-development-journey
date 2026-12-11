using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = "";
}