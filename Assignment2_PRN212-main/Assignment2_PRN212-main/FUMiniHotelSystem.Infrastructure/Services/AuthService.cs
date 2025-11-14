using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FUMiniHotelSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly FUMiniHotelDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(FUMiniHotelDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<SignInResult> SignInAsync(string email, string password)
    {
        var adminEmail = _config["Authentication:Admin:Email"];
        var adminPassword = _config["Authentication:Admin:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            if (string.Equals(email, adminEmail, StringComparison.OrdinalIgnoreCase) && password == adminPassword)
            {
                return SignInResult.Admin;
            }
        }

        var user = await _db.Customers.FirstOrDefaultAsync(c => c.EmailAddress == email && c.Password == password);
        return user != null ? SignInResult.Customer : SignInResult.Failed;
    }
}
