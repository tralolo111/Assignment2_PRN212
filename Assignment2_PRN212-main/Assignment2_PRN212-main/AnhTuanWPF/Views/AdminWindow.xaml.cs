using System.Windows;
using AnhTuanWPF.ViewModels;
using FUMiniHotelSystem.Application.Abstractions;

namespace AnhTuanWPF.Views;

public partial class AdminWindow : Window
{
    public AdminWindow()
    {
        InitializeComponent();
        Loaded += async (_, __) => await LoadCustomers();
    }

    private async Task LoadCustomers()
    {
        var view = new CustomersView();
        var svc = (ICustomerService)App.Scope.ServiceProvider.GetService(typeof(ICustomerService))!;
        var vm = new CustomersViewModel(svc);
        view.DataContext = vm;
        ContentHost.Content = view;
        try { await vm.Load(); } catch (Exception ex) { MessageBox.Show($"Lỗi tải Customers: {ex.Message}"); }
    }

    private async void OnCustomers(object sender, RoutedEventArgs e) => await LoadCustomers();
    private async void OnRooms(object sender, RoutedEventArgs e)
    {
        var view = new RoomsView();
        var roomSvc = (IRoomInformationService)App.Scope.ServiceProvider.GetService(typeof(IRoomInformationService))!;
        var typeSvc = (IRoomTypeService)App.Scope.ServiceProvider.GetService(typeof(IRoomTypeService))!;
        var vm = new RoomsViewModel(roomSvc, typeSvc);
        view.DataContext = vm;
        ContentHost.Content = view;
        try { await vm.Load(); } catch (Exception ex) { MessageBox.Show($"Lỗi tải Rooms: {ex.Message}"); }
    }
    private async void OnRoomTypes(object sender, RoutedEventArgs e)
    {
        var view = new RoomTypesView();
        var svc = (IRoomTypeService)App.Scope.ServiceProvider.GetService(typeof(IRoomTypeService))!;
        var vm = new RoomTypesViewModel(svc);
        view.DataContext = vm;
        ContentHost.Content = view;
        try { await vm.Load(); } catch (Exception ex) { MessageBox.Show($"Lỗi tải RoomTypes: {ex.Message}"); }
    }
    private async void OnBookings(object sender, RoutedEventArgs e)
    {
        var view = new BookingsView();
        var svc = (IBookingService)App.Scope.ServiceProvider.GetService(typeof(IBookingService))!;
        var vm = new BookingsViewModel(svc);
        view.DataContext = vm;
        ContentHost.Content = view;
        try { await vm.Load(); } catch (Exception ex) { MessageBox.Show($"Lỗi tải Bookings: {ex.Message}"); }
    }
    private async void OnReports(object sender, RoutedEventArgs e)
    {
        var view = new ReportView();
        var svc = (IReportService)App.Scope.ServiceProvider.GetService(typeof(IReportService))!;
        var vm = new ReportViewModel(svc);
        view.DataContext = vm;
        ContentHost.Content = view;
        try { await vm.Search(); } catch (Exception ex) { MessageBox.Show($"Lỗi tải Reports: {ex.Message}"); }
    }
}
