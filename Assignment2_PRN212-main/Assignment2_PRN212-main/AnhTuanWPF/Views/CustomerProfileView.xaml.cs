using System.Windows;
using AnhTuanWPF.ViewModels;

namespace AnhTuanWPF.Views;

public partial class CustomerProfileView : System.Windows.Controls.UserControl
{
    public CustomerProfileView()
    {
        InitializeComponent();
        Loaded += async (_, __) =>
        {
            if (DataContext is CustomerProfileViewModel vm)
            {
                await vm.Load();
                if (vm.Profile != null)
                {
                    Pwd.Password = vm.Profile.Password ?? string.Empty;
                }
            }
        };
    }

    private async void OnSave(object sender, RoutedEventArgs e)
    {
        if (DataContext is CustomerProfileViewModel vm && vm.Profile != null)
        {
            vm.Profile.Password = Pwd.Password;
            await vm.Save();
        }
    }
}
