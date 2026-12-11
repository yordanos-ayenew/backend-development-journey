namespace CarRentalManagement.Api.DTOs;

public class VehicleResponse
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; }
    public int AgencyId { get; set; }
    public string AgencyName { get; set; } = string.Empty;
}