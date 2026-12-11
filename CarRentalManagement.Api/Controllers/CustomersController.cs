using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Services.CustomerServices;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public ActionResult<List<CustomerResponse>> GetAllCustomers()
    {
        var customers = _customerService.GetAllCustomers();

        return Ok(customers);
    }

    [HttpGet("{id}")]
    public ActionResult<CustomerResponse> GetCustomerById(int id)
    {
        var customer = _customerService.GetCustomerById(id);

        if (customer == null)
            return NotFound("Customer not found.");

        return Ok(customer);
    }

    [HttpPost]
    public ActionResult<CustomerResponse> CreateCustomer(
        [FromBody] CustomerRequest request)
    {
        var customer = _customerService.CreateCustomer(request);

        return CreatedAtAction(
            nameof(GetCustomerById),
            new { id = customer.Id },
            customer
        );
    }

    [HttpPut("{id}")]
    public ActionResult<CustomerResponse> UpdateCustomer(
        int id,
        [FromBody] CustomerRequest request)
    {
        var customer = _customerService.UpdateCustomer(id, request);

        if (customer == null)
            return NotFound("Customer not found.");

        return Ok(customer);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteCustomer(int id)
    {
        var customer = _customerService.GetCustomerById(id);

        if (customer == null)
            return NotFound("Customer not found.");

        var deleted = _customerService.DeleteCustomer(id);

        if (!deleted)
            return Conflict("Cannot delete a customer with active rents.");

        return NoContent();
    }
}