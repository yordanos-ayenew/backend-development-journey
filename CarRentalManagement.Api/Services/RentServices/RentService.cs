using CarRentalManagement.Api.Data;
using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Mappers;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Services.RentServices;

public class RentService : IRentService
{
    private readonly CarRentalDataStore _dataStore;

    public RentService(CarRentalDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    // Get all rentals
    public List<RentalResponse> GetAllRentals()
    {
        return _dataStore.Rents
            .Select(rental => RentMapper.ToResponse(rental, _dataStore))
            .ToList();
    }

    // Get rental by ID
    public RentalResponse? GetRentalById(int id)
    {
        var rental = _dataStore.Rents
            .FirstOrDefault(r => r.Id == id);

        if (rental == null)
            return null;

        return RentMapper.ToResponse(rental, _dataStore);
    }

    // Get rentals by customer
    public List<RentalResponse> GetRentalsByCustomer(int customerId)
    {
        return _dataStore.Rents
            .Where(r => r.CustomerId == customerId)
            .Select(rental => RentMapper.ToResponse(rental, _dataStore))
            .ToList();
    }

    // Get rentals by agency
    public List<RentalResponse> GetRentalsByAgency(int agencyId)
    {
        return _dataStore.Rents
            .Where(r => r.AgencyId == agencyId)
            .Select(rental => RentMapper.ToResponse(rental, _dataStore))
            .ToList();
    }

    // Create a new rental
    public RentalResponse? CreateRental(RentalRequest request)
    {
        var vehicle = _dataStore.Vehicles
            .FirstOrDefault(v => v.Id == request.VehicleId);

        if (vehicle == null)
            return null;

        var customer = _dataStore.Customers
            .FirstOrDefault(c => c.Id == request.CustomerId);

        if (customer == null)
            return null;

        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == vehicle.AgencyId);

        if (agency == null)
            return null;

        // Validate booking dates.
        if (request.StartDate.Date < DateTime.Today ||
            request.EndDate.Date <= request.StartDate.Date)
        {
            return null;
        }

        // Check for overlapping bookings.
        bool hasOverlappingRental = _dataStore.Rents.Any(r =>
            r.VehicleId == request.VehicleId &&
            r.RentalStatus != RentalStatus.Cancelled &&
            request.StartDate.Date < r.EndDate.Date &&
            request.EndDate.Date > r.StartDate.Date
        );

        if (hasOverlappingRental)
            return null;

        // Calculate rental duration and total price.
        int rentalDays = (request.EndDate.Date - request.StartDate.Date).Days;

        decimal totalPrice = rentalDays * vehicle.PricePerDay;

        var rental = new Rent
        {
            Id = _dataStore.Rents.Count > 0
                ? _dataStore.Rents.Max(r => r.Id) + 1
                : 1,

            VehicleId = vehicle.Id,
            AgencyId = agency.Id,
            CustomerId = customer.Id,

            StartDate = request.StartDate,
            EndDate = request.EndDate,

            TotalPrice = totalPrice,
            RentalStatus = RentalStatus.Pending,

            Vehicle = vehicle,
            Agency = agency,
            Customer = customer
        };

        _dataStore.Rents.Add(rental);

        vehicle.Rents.Add(rental);
        agency.Rents.Add(rental);
        customer.Rents.Add(rental);

        return RentMapper.ToResponse(rental, _dataStore);
    }

    // Update rental status
    public RentalResponse? UpdateRentalStatus(
        int id,
        UpdateRentalStatusRequest request)
    {
        var rental = _dataStore.Rents
            .FirstOrDefault(r => r.Id == id);

        if (rental == null)
            return null;

        rental.RentalStatus = request.RentalStatus;

        return RentMapper.ToResponse(rental, _dataStore);
    }

    // Cancel rental
    public bool CancelRental(int id)
    {
        var rental = _dataStore.Rents
            .FirstOrDefault(r => r.Id == id);

        if (rental == null)
            return false;

        if (rental.RentalStatus == RentalStatus.Completed ||
            rental.RentalStatus == RentalStatus.Cancelled)
        {
            return false;
        }

        rental.RentalStatus = RentalStatus.Cancelled;

        return true;
    }
}