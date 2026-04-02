using System.ComponentModel.DataAnnotations;
using APPG.Api.Core.Entities;

namespace APPG.Api.Core.DTOs.Bookings;

public class UpdateBookingStatusRequest
{
    [Required]
    public BookingStatus Status { get; set; }
}
