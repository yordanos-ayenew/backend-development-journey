using CarRentalManagement.Api.DTOs;

namespace CarRentalManagement.Api.Services.CustomerServices;

public interface ICustomerService
{
    List<CustomerResponse> GetAllCustomers();
    CustomerResponse? GetCustomerById(int id);
    CustomerResponse? CreateCustomer(CustomerRequest request);
    CustomerResponse? UpdateCustomer(int id, CustomerRequest request);
    bool DeleteCustomer(int id);
}