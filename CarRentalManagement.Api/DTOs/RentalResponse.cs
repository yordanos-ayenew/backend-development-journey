using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.DTOs;

public class RentalResponse
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = string.Empty;
    public int AgencyId { get; set; }
    public string AgencyName { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public RentalStatus RentalStatus { get; set; }
}