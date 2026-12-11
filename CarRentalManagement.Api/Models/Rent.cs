namespace CarRentalManagement.Api.Models;

public class Rent
{
    public int Id {get; set;}
    public int VehicleId {get; set;}
    public int CustomerId {get; set;}
    public int AgencyId {get; set;}
    public DateTime StartDate {get; set;}
    public DateTime EndDate {get; set;}
    public decimal TotalPrice {get; set;}
    public RentalStatus RentalStatus {get; set;} = RentalStatus.Pending;
    public Vehicle? Vehicle {get; set;}
    public Agency? Agency {get; set;}
    public Customer? Customer {get; set;}
}