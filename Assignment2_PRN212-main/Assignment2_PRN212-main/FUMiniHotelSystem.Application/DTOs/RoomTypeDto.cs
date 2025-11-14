namespace FUMiniHotelSystem.Application.DTOs;

public class RoomTypeDto
{
    public int RoomTypeID { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string? TypeDescription { get; set; }
    public string? TypeNote { get; set; }
}
