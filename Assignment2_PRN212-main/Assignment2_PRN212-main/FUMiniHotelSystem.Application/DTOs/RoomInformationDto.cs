namespace FUMiniHotelSystem.Application.DTOs;

public class RoomInformationDto
{
    public int RoomID { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string? RoomDetailDescription { get; set; }
    public int? RoomMaxCapacity { get; set; }
    public int RoomTypeID { get; set; }
    public byte? RoomStatus { get; set; }
    public decimal? RoomPricePerDay { get; set; }
    public string? RoomTypeName { get; set; }
}
