using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.Api.DTOs;

public class UpdateVehicleRequest
{
    [Required]
    public string Brand { get; set; } = string.Empty;

    [Required]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    [Range(1, double.MaxValue)]
    public decimal PricePerDay { get; set; }

    public bool IsAvailable { get; set; }
}