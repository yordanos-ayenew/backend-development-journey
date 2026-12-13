using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Data;

public static class UserData
{
    private static readonly PasswordHasher<User> Hasher = new();

    public static List<User> Users { get; } = CreateUsers();

    private static List<User> CreateUsers()
    {
        var customer = new User
        {
            Id = 1,
                FullName = "Almaz Bekele",
                Phone = "0911234567",
                Role = "Customer",
                IsVerified = true
        };

        var customer2 = new User
        {
            Id = 2,
                FullName = "Abebe Kebede",
                Phone = "0912343478",
                Role = "Customer",
                IsVerified = true
        };

        var admin = new User
        {
            Id = 3,
                FullName = "Dawit Solomon",
                Phone = "0912345678",
                Role = "Admin",
                IsVerified = true
        };

        var users = new List<User> { customer, customer2, admin };

        foreach (var user in users)
        {
            user.PasswordHash = Hasher.HashPassword(user, "Test@123");
        }

        return users;
    }
}