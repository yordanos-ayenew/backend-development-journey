namespace CarRentalManagement.Api.Models;

public class Vehicle
{
    public int Id {get; set;}
    public int AgencyId { get; set; }
    public string Brand {get; set;} = string.Empty;
    public string Model {get; set;} = string.Empty;
    public int Year {get; set;}
    public string LicensePlate {get; set;} = string.Empty;
    public string Color {get; set;} = string.Empty;
    public decimal PricePerDay {get; set;}
    public bool IsAvailable {get; set;} = true;
    public Agency? Agency {get; set;}
    public List<Rent> Rents {get; set;} = new();
}