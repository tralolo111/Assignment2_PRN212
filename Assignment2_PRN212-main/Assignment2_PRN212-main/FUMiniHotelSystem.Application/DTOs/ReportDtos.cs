namespace FUMiniHotelSystem.Application.DTOs;

public class ReportRowDto
{
    public int BookingReservationID { get; set; }
    public DateOnly? BookingDate { get; set; }
    public string? CustomerName { get; set; }
    public decimal TotalPrice { get; set; }
}

public class ReportResultDto
{
    public decimal TotalRevenue { get; set; }
    public int OrderCount { get; set; }
    public List<ReportRowDto> Rows { get; set; } = new();
}
