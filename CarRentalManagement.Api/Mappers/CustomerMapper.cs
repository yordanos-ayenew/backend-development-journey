using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.Mappers;

public static class CustomerMapper
{
    public static CustomerResponse ToResponse(Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Address = customer.Address,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            NationalId = customer.NationalId
        };
    }
}