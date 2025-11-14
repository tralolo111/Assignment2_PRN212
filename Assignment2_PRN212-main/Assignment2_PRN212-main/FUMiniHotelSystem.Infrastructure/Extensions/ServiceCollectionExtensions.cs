using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Infrastructure.Repositories;
using FUMiniHotelSystem.Infrastructure.Services;

namespace FUMiniHotelSystem.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? "Server=localhost;Port=3306;Database=FUMiniHotelManagement;User=root;Password=your_password;";

        var serverVersion = new MySqlServerVersion(new Version(8, 0, 34));
        services.AddDbContext<FUMiniHotelDbContext>(options =>
            options.UseMySql(connectionString, serverVersion));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IRoomTypeService, RoomTypeService>();
        services.AddScoped<IRoomInformationService, RoomInformationService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
