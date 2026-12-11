using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

public class LoginRequest
{
    [Required]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}