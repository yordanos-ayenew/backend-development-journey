using CarRentalManagement.Api.DTOs;

namespace CarRentalManagement.Api.Services.AgencyServices;

public interface IAgencyService
{
    List<AgencyResponse> GetAllAgencies();
    AgencyResponse? GetAgencyById(int id);
    AgencyResponse CreateAgency(AgencyRequest request);
    AgencyResponse? UpdateAgency(int id, AgencyRequest request);
    bool DeleteAgency(int id);
}