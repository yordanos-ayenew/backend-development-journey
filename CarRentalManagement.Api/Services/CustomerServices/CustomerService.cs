using CarRentalManagement.Api.Data;
using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Models;
using CarRentalManagement.Api.Mappers;

namespace CarRentalManagement.Api.Services.CustomerServices;
public class CustomerService : ICustomerService
{
    private readonly CarRentalDataStore _dataStore;
    public CustomerService(CarRentalDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    // Get all customers
    public List<CustomerResponse> GetAllCustomers()
    {
        return _dataStore.Customers.Select(CustomerMapper.ToResponse).ToList();
    }

    // Get customer by ID
    public CustomerResponse? GetCustomerById(int id)
    {
        var customer = _dataStore.Customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
            return null;
        return CustomerMapper.ToResponse(customer);
    }

    // Create a new customer
    public CustomerResponse? CreateCustomer(CustomerRequest request)
    {
        var customer = new Customer
        {
            Id = _dataStore.Customers.Count == 0
                ? 1
                : _dataStore.Customers.Max(c => c.Id) + 1,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            NationalId = request.NationalId
        };

        _dataStore.Customers.Add(customer);
        return CustomerMapper.ToResponse(customer);
    }

    // Update an existing customer
    public CustomerResponse? UpdateCustomer(int id, CustomerRequest request)
    {
        var customer = _dataStore.Customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) 
            return null;

        customer.FirstName = request.FirstName;
        customer.LastName = request.LastName;
        customer.Address = request.Address;
        customer.PhoneNumber = request.PhoneNumber;
        customer.Email = request.Email;
        customer.NationalId = request.NationalId;

        return CustomerMapper.ToResponse(customer);
    }

    // Delete a customer
    public bool DeleteCustomer(int id)
    {
        var customer = _dataStore.Customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) 
            return false;

        bool hasRents = _dataStore.Rents
            .Any(r => r.CustomerId == id);

        if (hasRents) 
            return false;

        _dataStore.Customers.Remove(customer);
        return true;
    }  
}