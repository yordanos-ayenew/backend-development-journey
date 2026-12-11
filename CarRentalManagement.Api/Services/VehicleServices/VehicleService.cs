using CarRentalManagement.Api.Models;
using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Data;
using CarRentalManagement.Api.Mappers;

namespace CarRentalManagement.Api.Services.VehicleServices;

public class VehicleService : IVehicleService
{
    private readonly CarRentalDataStore _dataStore;

    public VehicleService(CarRentalDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    // Get all vehicles
    public List<VehicleResponse> GetAllVehicles()
    {
        return _dataStore.Vehicles
            .Select(vehicle => VehicleMapper.ToResponse(
                vehicle,
                _dataStore.Agencies.FirstOrDefault(a => a.Id == vehicle.AgencyId)
            ))
            .ToList();
    }

    // Get vehicle by ID
    public VehicleResponse? GetVehicleById(int id)
    {
        var vehicle  = _dataStore.Vehicles.FirstOrDefault(v => v.Id == id);
        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == vehicle.AgencyId);

        if (vehicle == null)
            return null;

        return VehicleMapper.ToResponse(vehicle, agency);
    }

    // Get vehicles by agency ID
    public List<VehicleResponse> GetVehiclesByAgency(int agencyId)
    {
        return _dataStore.Vehicles
            .Where(v => v.AgencyId == agencyId)
            .Select(vehicle => VehicleMapper.ToResponse(
                vehicle,
                _dataStore.Agencies.FirstOrDefault(a => a.Id == vehicle.AgencyId)
            ))
            .ToList();
    }

    // Create a new vehicle
    public VehicleResponse? CreateVehicle(CreateVehicleRequest request)
    {
        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == request.AgencyId);

        if (agency == null)
            return null;

        var vehicle = new Vehicle
        {
            Id = _dataStore.Vehicles.Count == 0
                ? 1
                : _dataStore.Vehicles.Max(v => v.Id) + 1,
            Brand = request.Brand,
            Model = request.Model,
            Year = request.Year,
            LicensePlate = request.LicensePlate,
            Color = request.Color,
            PricePerDay = request.PricePerDay,
            AgencyId = request.AgencyId,
            IsAvailable = true,
            Agency = agency
        };

        _dataStore.Vehicles.Add(vehicle);
        agency.Vehicles.Add(vehicle);

        return VehicleMapper.ToResponse(vehicle, agency);
    }

    // Update an existing vehicle
    public VehicleResponse? UpdateVehicle(int id, UpdateVehicleRequest request)
    {
        var vehicle = _dataStore.Vehicles
            .FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
            return null;

        vehicle.Brand = request.Brand;
        vehicle.Model = request.Model;
        vehicle.Year = request.Year;
        vehicle.LicensePlate = request.LicensePlate;
        vehicle.Color = request.Color;
        vehicle.PricePerDay = request.PricePerDay;
        vehicle.IsAvailable = request.IsAvailable;

        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == vehicle.AgencyId);

        return VehicleMapper.ToResponse(vehicle, agency);
    }

    // Delete a vehicle
    public bool DeleteVehicle(int id)
    {
        var vehicle = _dataStore.Vehicles
            .FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
            return false;

        bool hasRents = _dataStore.Rents
        .Any(b => b.VehicleId == id);

        if (hasRents)
            return false;

        // Remove the vehicle from its agency
        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == vehicle.AgencyId);

        agency?.Vehicles.Remove(vehicle);
        _dataStore.Vehicles.Remove(vehicle);

        return true;
    }
}