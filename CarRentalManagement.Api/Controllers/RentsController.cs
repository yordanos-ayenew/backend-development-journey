using Microsoft.AspNetCore.Mvc;
using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Services.RentServices;

namespace CarRentalManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentsController : ControllerBase
{
    private readonly IRentService _rentService;

    public RentsController(IRentService rentService)
    {
        _rentService = rentService;
    }

    [HttpGet]
    public ActionResult<List<RentalResponse>> GetAllRentals()
    {
        return Ok(_rentService.GetAllRentals());
    }

    [HttpGet("{id}")]
    public ActionResult<RentalResponse> GetRentalById(int id)
    {
        var rental = _rentService.GetRentalById(id);

        if (rental == null)
            return NotFound("Rental not found.");

        return Ok(rental);
    }

    [HttpGet("customer/{customerId}")]
    public ActionResult<List<RentalResponse>> GetRentalsByCustomer(int customerId)
    {
        return Ok(_rentService.GetRentalsByCustomer(customerId));
    }

    [HttpGet("agency/{agencyId}")]
    public ActionResult<List<RentalResponse>> GetRentalsByAgency(int agencyId)
    {
        return Ok(_rentService.GetRentalsByAgency(agencyId));
    }

    [HttpPost]
    public ActionResult<RentalResponse> CreateRental(RentalRequest request)
    {
        var rental = _rentService.CreateRental(request);

        if (rental == null)
            return BadRequest("Rental could not be created. Check the vehicle, customer, dates, and availability.");

        return CreatedAtAction(
            nameof(GetRentalById),
            new { id = rental.Id },
            rental
        );
    }

    [HttpPatch("{id}/status")]
    public ActionResult<RentalResponse> UpdateRentalStatus(
        int id,
        UpdateRentalStatusRequest request)
    {
        var rental = _rentService.UpdateRentalStatus(id, request);

        if (rental == null)
            return NotFound("Rental not found.");

        return Ok(rental);
    }

    [HttpDelete("{id}")]
    public IActionResult CancelRental(int id)
    {
        var existingRental = _rentService.GetRentalById(id);

        if (existingRental == null)
            return NotFound("Rental not found.");

        var cancelled = _rentService.CancelRental(id);

        if (!cancelled)
            return BadRequest("This rental cannot be cancelled.");

        return NoContent();
    }
}