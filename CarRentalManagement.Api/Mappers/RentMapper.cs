using CarRentalManagement.Api.Data;
using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Mappers;

public static class RentMapper
{
    public static RentalResponse ToResponse(
        Rent rental,
        CarRentalDataStore dataStore)
    {
        var vehicle = dataStore.Vehicles
            .FirstOrDefault(v => v.Id == rental.VehicleId);

        var agency = dataStore.Agencies
            .FirstOrDefault(a => a.Id == rental.AgencyId);

        var customer = dataStore.Customers
            .FirstOrDefault(c => c.Id == rental.CustomerId);

        return new RentalResponse
        {
            Id = rental.Id,

            VehicleId = rental.VehicleId,
            VehicleName = vehicle != null
                ? $"{vehicle.Brand} {vehicle.Model}"
                : "Unknown Vehicle",

            AgencyId = rental.AgencyId,
            AgencyName = agency?.Name ?? "Unknown Agency",

            CustomerId = rental.CustomerId,
            CustomerName = customer != null
                ? $"{customer.FirstName} {customer.LastName}"
                : "Unknown Customer",

            StartDate = rental.StartDate,
            EndDate = rental.EndDate,
            TotalPrice = rental.TotalPrice,
            RentalStatus = rental.RentalStatus
        };
    }
}