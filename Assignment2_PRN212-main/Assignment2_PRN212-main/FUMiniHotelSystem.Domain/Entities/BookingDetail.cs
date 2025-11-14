namespace FUMiniHotelSystem.Domain.Entities;

public class BookingDetail
{
    public int BookingReservationID { get; set; }
    public int RoomID { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal? ActualPrice { get; set; }

    public BookingReservation? BookingReservation { get; set; }
    public RoomInformation? RoomInformation { get; set; }
}
