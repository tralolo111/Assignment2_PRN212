namespace FUMiniHotelSystem.Application.DTOs;

public class CustomerDto
{
    public int CustomerID { get; set; }
    public string? CustomerFullName { get; set; }
    public string? Telephone { get; set; }
    public string EmailAddress { get; set; } = string.Empty;
    public DateOnly? CustomerBirthday { get; set; }
    public byte? CustomerStatus { get; set; }
    public string? Password { get; set; }
}
