namespace CarRentalManagement.Api.Models;

public class Agency
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string Address {get; set;} = string.Empty;
    public string PhoneNumber {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public string OwnerName {get; set;} = string.Empty;
    public string OwnerAddress {get; set;} = string.Empty;
    public List<Vehicle> Vehicles { get; set; } = new();
    public List<Rent> Rents { get; set; } = new();
}