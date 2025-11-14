namespace FUMiniHotelSystem.Domain.Entities;

public class RoomInformation
{
    public int RoomID { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string? RoomDetailDescription { get; set; }
    public int? RoomMaxCapacity { get; set; }
    public int RoomTypeID { get; set; }
    public byte? RoomStatus { get; set; }
    public decimal? RoomPricePerDay { get; set; }

    public RoomType? RoomType { get; set; }
    public ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();
}
