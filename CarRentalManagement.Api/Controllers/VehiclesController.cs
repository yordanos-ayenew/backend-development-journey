using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Services.VehicleServices;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehiclesController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [HttpGet]
    public IActionResult GetAllVehicles()
    {
        var vehicles = _vehicleService.GetAllVehicles();
        return Ok(vehicles);
    }

    [HttpGet("{id}")]
    public IActionResult GetVehicleById(int id)
    {
        var vehicle = _vehicleService.GetVehicleById(id);

        if (vehicle == null)
            return NotFound("Vehicle not found.");

        return Ok(vehicle);
    }

    [HttpGet("agency/{agencyId}")]
    public IActionResult GetVehiclesByAgency(int agencyId)
    {
        var vehicles = _vehicleService.GetVehiclesByAgency(agencyId);

        return Ok(vehicles);
    }

    [HttpPost]
    public IActionResult CreateVehicle([FromBody] CreateVehicleRequest request)
    {
        var vehicle = _vehicleService.CreateVehicle(request);

        if (vehicle == null)
            return NotFound("Rental agency not found.");

        return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.Id }, vehicle);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateVehicle(int id, [FromBody] UpdateVehicleRequest request)
    {
        var vehicle = _vehicleService.UpdateVehicle(id, request);

        if (vehicle == null)
            return NotFound("Vehicle not found.");
            
        return Ok(vehicle);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteVehicle(int id)
    {
        var vehicle = _vehicleService.GetVehicleById(id);

        if (vehicle == null)
            return NotFound("Vehicle not found.");

        var deleted = _vehicleService.DeleteVehicle(id);

        if (!deleted)
            return NotFound("Cannot delete vehicle with active rents.");

        return NoContent();
    }
}