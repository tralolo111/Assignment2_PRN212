namespace FUMiniHotelSystem.Domain.Entities;

public class Customer
{
    public int CustomerID { get; set; }
    public string? CustomerFullName { get; set; }
    public string? Telephone { get; set; }
    public string EmailAddress { get; set; } = string.Empty;
    public DateOnly? CustomerBirthday { get; set; }
    public byte? CustomerStatus { get; set; }
    public string? Password { get; set; }

    public ICollection<BookingReservation> BookingReservations { get; set; } = new List<BookingReservation>();
}
