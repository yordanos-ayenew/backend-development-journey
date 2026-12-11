using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Data;

public static class UserData
{
    private static readonly PasswordHasher<User> Hasher = new();

    public static List<User> Users { get; } = CreateUsers();

    private static List<User> CreateUsers()
    {
        var users = new List<User>
        {
            new User
            {
                Id = 1,
                FullName = "Almaz Bekele",
                Phone = "0911234567",
                Role = "Customer"
            },
            new User
            {
                Id = 2,
                FullName = "Dawit Restaurant",
                Phone = "0912345678",
                Role = "Restaurant"
            }
        };

        foreach (var user in users)
        {
            user.PasswordHash = Hasher.HashPassword(user, "Test@123");
        }

        return users;
    }
}