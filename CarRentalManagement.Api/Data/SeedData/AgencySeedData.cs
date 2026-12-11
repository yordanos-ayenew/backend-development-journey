using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Data.SeedData;

public static class AgencySeedData
{
    public static List<Agency> Agencies = new()
    {
        new Agency
        {
            Id = 1,
            Name = "Addis Car Rental",
            Address = "Bole",
            PhoneNumber = "0911000001",
            Email = "addis@carrental.com",
            OwnerName = "Abebe Kebede",
            OwnerAddress = "Bole"
        },

        new Agency
        {
            Id = 2,
            Name = "Abissinya Car Rental",
            Address = "Kazanchis",
            PhoneNumber = "0911000002",
            Email = "abissinya@carrental.com",
            OwnerName = "Selam Alemu",
            OwnerAddress = "Kazanchis"
        }
    };
}