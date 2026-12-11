using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.Api.DTOs;

public class AgencyRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string OwnerName { get; set; } = string.Empty;

    [Required]
    public string OwnerAddress { get; set; } = string.Empty;
}