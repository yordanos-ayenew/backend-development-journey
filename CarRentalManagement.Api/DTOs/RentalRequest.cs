using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.Api.DTOs;

public class RentalRequest
{
    [Range(1, int.MaxValue)]
    public int VehicleId { get; set; }

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }
}