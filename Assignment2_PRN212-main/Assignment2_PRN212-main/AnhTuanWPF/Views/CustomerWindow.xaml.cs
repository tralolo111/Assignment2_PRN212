using System.Windows;
using AnhTuanWPF.Services;
using AnhTuanWPF.ViewModels;

namespace AnhTuanWPF.Views;

public partial class CustomerWindow : Window
{
    public CustomerWindow()
    {
        InitializeComponent();
        LoadProfile();
    }

    private void LoadProfile()
    {
        var session = (IAppSession)App.Services.GetService(typeof(IAppSession))!;
        var svc = (FUMiniHotelSystem.Application.Abstractions.ICustomerService)App.Services.GetService(typeof(FUMiniHotelSystem.Application.Abstractions.ICustomerService))!;
        var vm = new CustomerProfileViewModel(session, svc);
        var view = new CustomerProfileView { DataContext = vm };
        ContentHost.Content = view;
    }

    private void OnProfile(object sender, RoutedEventArgs e) => LoadProfile();

    private void OnHistory(object sender, RoutedEventArgs e)
    {
        var session = (IAppSession)App.Services.GetService(typeof(IAppSession))!;
        var bookingSvc = (FUMiniHotelSystem.Application.Abstractions.IBookingService)App.Services.GetService(typeof(FUMiniHotelSystem.Application.Abstractions.IBookingService))!;
        var vm = new CustomerHistoryViewModel(session, bookingSvc);
        var view = new CustomerHistoryView { DataContext = vm };
        ContentHost.Content = view;
        _ = vm.Load();
    }
}
