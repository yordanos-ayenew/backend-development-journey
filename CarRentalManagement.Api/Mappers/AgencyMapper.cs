using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Mapper;

public static class AgencyMapper
{
    public static AgencyResponse ToResponse(Agency agency)
    {
        return new AgencyResponse
        {
            Id = agency.Id,
            Name = agency.Name,
            Address = agency.Address,
            PhoneNumber = agency.PhoneNumber,
            Email = agency.Email,
            OwnerName = agency.OwnerName,
            OwnerAddress = agency.OwnerAddress
        };
    }
}