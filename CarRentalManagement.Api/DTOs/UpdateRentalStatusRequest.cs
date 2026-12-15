using System.ComponentModel.DataAnnotations;
using CarRentalManagement.Api.Models;

namespace CarRentalManagement.Api.DTOs;

public class UpdateRentalStatusRequest
{
    [EnumDataType(typeof(RentalStatus))]
    public RentalStatus RentalStatus { get; set; }
}