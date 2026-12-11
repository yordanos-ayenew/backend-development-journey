using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Data.SeedData;

public static class RentSeedData
{
    public static List<Rent> Rents = new()
    {
        new Rent
        {
            Id = 1,
            VehicleId = 1,
            AgencyId = 1,
            CustomerId = 1,
            StartDate = DateTime.Today.AddDays(2),
            EndDate = DateTime.Today.AddDays(5),
            TotalPrice = 7500,
            RentalStatus = RentalStatus.Approved
        },

        new Rent
        {
            Id = 2,
            VehicleId = 3,
            AgencyId = 2,
            CustomerId = 2,
            StartDate = DateTime.Today.AddDays(7),
            EndDate = DateTime.Today.AddDays(10),
            TotalPrice = 21000,
            RentalStatus = RentalStatus.Pending
        }
    };
}