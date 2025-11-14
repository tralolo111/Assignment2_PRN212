using System.Windows;
using AnhTuanWPF.ViewModels;
using FUMiniHotelSystem.Application.Abstractions;
using AnhTuanWPF.Services;

namespace AnhTuanWPF.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        var auth = (IAuthService)App.Scope.ServiceProvider.GetService(typeof(IAuthService))!;
        var vm = new LoginViewModel(auth);
        vm.OnSignedIn += Vm_OnSignedInAsync;
        DataContext = vm;
    }

    private async void Vm_OnSignedInAsync(object? sender, SignInResult e)
    {
        try
        {
            var session = (IAppSession)App.Scope.ServiceProvider.GetService(typeof(IAppSession))!;
            if (DataContext is not LoginViewModel vm) return;

            if (e == SignInResult.Admin)
            {
                session.IsAdmin = true;
                session.CustomerId = null;
                var next = new AdminWindow();
                Application.Current.MainWindow = next;
                next.Show();
                Close();
                return;
            }

            // Customer
            session.IsAdmin = false;
            session.CustomerEmail = vm.Email;
            var customerService = (ICustomerService)App.Scope.ServiceProvider.GetService(typeof(ICustomerService))!;
            var cust = await customerService.GetByEmailAsync(vm.Email);
            if (cust != null)
            {
                session.CustomerId = cust.CustomerID;
                session.CustomerName = string.IsNullOrWhiteSpace(cust.CustomerFullName) ? cust.EmailAddress : cust.CustomerFullName;
            }
            var customerWin = new CustomerWindow();
            Application.Current.MainWindow = customerWin;
            customerWin.Show();
            Close();
        }
        catch (System.Exception ex)
        {
            System.Windows.MessageBox.Show($"Đăng nhập gặp lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void OnLoginClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            await vm.SignIn(Pwd.Password);
        }
    }
}
