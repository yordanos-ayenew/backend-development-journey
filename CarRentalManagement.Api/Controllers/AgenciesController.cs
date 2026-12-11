using CarRentalManagement.Api.DTOs;
using CarRentalManagement.Api.Services.AgencyServices;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AgenciesController : ControllerBase
{
    private readonly IAgencyService _agencyService;

    public AgenciesController(IAgencyService agencyService)
    {
        _agencyService = agencyService;
    }

    [HttpGet]
    public ActionResult<List<AgencyResponse>> GetAllAgencies()
    {
        var agencies = _agencyService.GetAllAgencies();

        return Ok(agencies);
    }

    [HttpGet("{id}")]
    public ActionResult<AgencyResponse> GetAgencyById(int id)
    {
        var agency = _agencyService.GetAgencyById(id);

        if (agency == null)
            return NotFound("Agency not found.");

        return Ok(agency);
    }

    [HttpPost]
    public ActionResult<AgencyResponse> CreateAgency(
        [FromBody] AgencyRequest request)
    {
        var agency = _agencyService.CreateAgency(request);

        return CreatedAtAction(
            nameof(GetAgencyById),
            new { id = agency.Id },
            agency
        );
    }

    [HttpPut("{id}")]
    public ActionResult<AgencyResponse> UpdateAgency(
        int id,
        [FromBody] AgencyRequest request)
    {
        var agency = _agencyService.UpdateAgency(id, request);

        if (agency == null)
            return NotFound("Agency not found.");

        return Ok(agency);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteAgency(int id)
    {
        var agency = _agencyService.GetAgencyById(id);

        if (agency == null)
            return NotFound("Agency not found.");

        var deleted = _agencyService.DeleteAgency(id);

        if (!deleted)
            return Conflict("Cannot delete an agency that has existing vehicles or active rents.");

        return NoContent();
    }
}