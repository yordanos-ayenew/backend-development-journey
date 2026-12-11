using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Data.SeedData;

public static class VehicleSeedData
{
    public static List<Vehicle> Vehicles = new()
    {
        new Vehicle
        {
            Id = 1,
            Brand = "Toyota",
            Model = "Corolla",
            Year = 2020,
            LicensePlate = "AA-123",
            Color = "White",
            PricePerDay = 2500,
            IsAvailable = true,
            AgencyId = 1
        },

        new Vehicle
        {
            Id = 2,
            Brand = "Hyundai",
            Model = "Tucson",
            Year = 2023,
            LicensePlate = "AA-456",
            Color = "Black",
            PricePerDay = 4000,
            IsAvailable = true,
            AgencyId = 1
        },

        new Vehicle
        {
            Id = 3,
            Brand = "Ford",
            Model = "Focus",
            Year = 2018,
            LicensePlate = "LMN456",
            Color = "Blue",
            PricePerDay = 2000,
            IsAvailable = true,
            AgencyId = 2
        },

        new Vehicle
        {
            Id = 4,
            Brand = "Chevrolet",
            Model = "Malibu",
            Year = 2021,
            Color = "Silver",
            LicensePlate = "DEF789",
            PricePerDay = 3500,
            IsAvailable = true,
            AgencyId = 2
        }
    };
}