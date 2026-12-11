using CarRentalManagement.Api.Data;
using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Mapper;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Services.AgencyServices;

public class AgencyService : IAgencyService
{
    private readonly CarRentalDataStore _dataStore;

    public AgencyService(CarRentalDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    // Get all agencies
    public List<AgencyResponse> GetAllAgencies()
    {
        return _dataStore.Agencies
            .Select(AgencyMapper.ToResponse)
            .ToList();
    }

    // Get agency by ID
    public AgencyResponse? GetAgencyById(int id)
    {
        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == id);

        if (agency == null)
            return null;

        return AgencyMapper.ToResponse(agency);
    }

    // Create a new agency
    public AgencyResponse CreateAgency(AgencyRequest request)
    {
        var agency = new Agency
        {
            Id = _dataStore.Agencies.Count > 0
                ? _dataStore.Agencies.Max(a => a.Id) + 1
                : 1,

            Name = request.Name,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            OwnerName = request.OwnerName,
            OwnerAddress = request.OwnerAddress,

            Vehicles = new List<Vehicle>(),
            Rents = new List<Rent>()
        };

        _dataStore.Agencies.Add(agency);

        return AgencyMapper.ToResponse(agency);
    }

    // Update an existing agency
    public AgencyResponse? UpdateAgency(int id, AgencyRequest request)
    {
        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == id);

        if (agency == null)
            return null;

        agency.Name = request.Name;
        agency.Address = request.Address;
        agency.PhoneNumber = request.PhoneNumber;
        agency.Email = request.Email;
        agency.OwnerName = request.OwnerName;
        agency.OwnerAddress = request.OwnerAddress;

        return AgencyMapper.ToResponse(agency);
    }

    // Delete an agency
    public bool DeleteAgency(int id)
    {
        var agency = _dataStore.Agencies
            .FirstOrDefault(a => a.Id == id);

        if (agency == null)
            return false;

        // Prevent deletion if the agency has vehicles or bookings.
        bool hasVehicles = _dataStore.Vehicles
            .Any(v => v.AgencyId == id);

        bool hasRents = _dataStore.Rents
            .Any(r => r.AgencyId == id);

        if (hasVehicles || hasRents)
            return false;

        _dataStore.Agencies.Remove(agency);

        return true;
    }
}