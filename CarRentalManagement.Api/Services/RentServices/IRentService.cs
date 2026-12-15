using CarRentalManagement.Api.DTOs;

namespace CarRentalManagement.Api.Services.RentServices;

public interface IRentService
{
    List<RentalResponse> GetAllRentals();
    RentalResponse? GetRentalById(int id);
    List<RentalResponse> GetRentalsByCustomer(int customerId);
    List<RentalResponse> GetRentalsByAgency(int agencyId);
    RentalResponse? CreateRental(RentalRequest request);
    RentalResponse? UpdateRentalStatus(int id, UpdateRentalStatusRequest request);
    bool CancelRental(int id);
}