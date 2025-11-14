using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FUMiniHotelSystem.Infrastructure.Extensions;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Infrastructure.Services;
using AnhTuanWPF.Services;

namespace AnhTuanWPF;

public partial class App : Application
{
    private IHost? _host;
    public static IServiceProvider Services { get; private set; } = default!;
    public static IServiceScope Scope { get; private set; } = default!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Global exception handlers
        this.DispatcherUnhandledException += (s, exArgs) =>
        {
            MessageBox.Show($"Lỗi không bắt được: {exArgs.Exception.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            exArgs.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (s, exArgs) =>
        {
            if (exArgs.ExceptionObject is Exception ex)
            {
                MessageBox.Show($"Lỗi hệ thống: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };
        System.Threading.Tasks.TaskScheduler.UnobservedTaskException += (s, exArgs) =>
        {
            MessageBox.Show($"Lỗi nền: {exArgs.Exception.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            exArgs.SetObserved();
        };

        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((_, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddInfrastructure(context.Configuration);
                services.AddSingleton<IConfiguration>(context.Configuration);
                services.AddSingleton<IAppSession, AppSession>();
            })
            .Build();

        Services = _host.Services;
        Scope = Services.CreateScope();

        var login = new Views.LoginWindow();
        login.Show();
    }
}

