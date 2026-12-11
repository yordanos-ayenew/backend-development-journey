using CarRentalManagement.Api.Models;
using CarRentalManagement.Api.Data.SeedData;

namespace CarRentalManagement.Api.Data;

public class CarRentalDataStore
{
    public List<Agency> Agencies { get; set; } = AgencySeedData.Agencies.ToList();
    public List<Vehicle> Vehicles { get; set; } = VehicleSeedData.Vehicles.ToList();
    public List<Customer> Customers { get; set; } = CustomerSeedData.Customers.ToList();
    public List<Rent> Rents { get; set; } = RentSeedData.Rents.ToList();
}