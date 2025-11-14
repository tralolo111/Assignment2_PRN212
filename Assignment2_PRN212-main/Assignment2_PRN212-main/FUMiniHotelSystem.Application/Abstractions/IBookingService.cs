using FUMiniHotelSystem.Application.DTOs;

namespace FUMiniHotelSystem.Application.Abstractions;

public interface IBookingService
{
    Task<List<BookingReservationDto>> GetAllAsync();
    Task<List<BookingReservationDto>> SearchAsync(DateOnly? from, DateOnly? to, int? customerId);
    Task<(bool ok, List<string> errors, int id)> CreateAsync(BookingReservationDto dto);
    Task<(bool ok, List<string> errors)> UpdateAsync(BookingReservationDto dto);
    Task<(bool ok, string? error)> DeleteAsync(int reservationId);
}
