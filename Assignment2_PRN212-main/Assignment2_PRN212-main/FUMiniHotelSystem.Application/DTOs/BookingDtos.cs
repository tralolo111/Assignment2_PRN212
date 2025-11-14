namespace FUMiniHotelSystem.Application.DTOs;

public class BookingReservationDto
{
    public int BookingReservationID { get; set; }
    public DateOnly? BookingDate { get; set; }
    public decimal? TotalPrice { get; set; }
    public int CustomerID { get; set; }
    public byte? BookingStatus { get; set; }
    public string? CustomerName { get; set; }
    public List<BookingDetailDto> Details { get; set; } = new();
}

public class BookingDetailDto
{
    public int BookingReservationID { get; set; }
    public int RoomID { get; set; }
    public string? RoomNumber { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal? ActualPrice { get; set; }
}
