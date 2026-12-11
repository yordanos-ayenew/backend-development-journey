using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Mappers;

public static class VehicleMapper
{
    public static VehicleResponse ToResponse(Vehicle vehicle, Agency? agency)
    {
        return new VehicleResponse
        {
            Id = vehicle.Id,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            Year = vehicle.Year,
            LicensePlate = vehicle.LicensePlate,
            Color = vehicle.Color,
            PricePerDay = vehicle.PricePerDay,
            IsAvailable = vehicle.IsAvailable,
            AgencyId = vehicle.AgencyId,
            AgencyName = agency?.Name ?? "Unknown Agency"
        };
    }
}