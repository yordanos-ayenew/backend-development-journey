using CarRentalManagement.Api.DTOs;

namespace CarRentalManagement.Api.Services.VehicleServices;

public interface IVehicleService
{
    List<VehicleResponse> GetAllVehicles();
    VehicleResponse? GetVehicleById(int id);
    List<VehicleResponse> GetVehiclesByAgency(int agencyId);
    VehicleResponse? CreateVehicle(CreateVehicleRequest request);
    VehicleResponse? UpdateVehicle(int id, UpdateVehicleRequest request);
    bool DeleteVehicle(int id);
}