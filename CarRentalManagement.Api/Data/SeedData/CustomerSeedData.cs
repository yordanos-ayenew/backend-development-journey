using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Data.SeedData;

public static class CustomerSeedData
{
   public static List<Customer> Customers = new()
    {
        new Customer
        {
            Id = 1,
            FirstName = "Almaz",
            LastName = "Solomon",
            Address = "Addis Ababa",
            PhoneNumber = "0912000001",
            Email = "almaz@example.com",
            NationalId = "123456789"
        },

        new Customer
        {
            Id = 2,
            FirstName = "Mekdes",
            LastName = "Bekele",
            Address = "Bole, Addis Ababa",
            PhoneNumber = "0912000002",
            Email = "mekdes@example.com",
            NationalId = "234567891"
        },

        new Customer
        {
            Id = 3,
            FirstName = "Samuel",
            LastName = "Tesfaye",
            Address = "Piassa, Addis Ababa",
            PhoneNumber = "0912000003",
            Email = "samuel@example.com",
            NationalId = "345678912"
        }
    }; 
}