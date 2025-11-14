using System.IO;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace FUMiniHotelSystem.Infrastructure.Design;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<FUMiniHotelDbContext>
{
    public FUMiniHotelDbContext CreateDbContext(string[] args)
    {
        // Try to load configuration from the WPF project's appsettings.json
        var current = Directory.GetCurrentDirectory();
        var wpfPath = Path.GetFullPath(Path.Combine(current, "..", "AnhTuanWPF"));

        var config = new ConfigurationBuilder()
            .SetBasePath(wpfPath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("Default")
            ?? "Server=localhost;Port=3306;Database=FUMiniHotelManagement;User=root;Password=your_password;";

        var optionsBuilder = new DbContextOptionsBuilder<FUMiniHotelDbContext>();
        // Use a fixed server version to avoid requiring an actual DB connection during migrations creation
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 34));
        optionsBuilder.UseMySql(connectionString, serverVersion);

        return new FUMiniHotelDbContext(optionsBuilder.Options);
    }
}
