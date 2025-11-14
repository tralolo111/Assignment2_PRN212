namespace FUMiniHotelSystem.Application.Abstractions;

public enum SignInResult
{
    None,
    Admin,
    Customer,
    Failed
}

public interface IAuthService
{
    Task<SignInResult> SignInAsync(string email, string password);
}
