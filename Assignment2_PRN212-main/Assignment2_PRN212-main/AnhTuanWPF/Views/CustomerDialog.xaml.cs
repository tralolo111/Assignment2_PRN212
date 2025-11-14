using System.Windows;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.Views;

public partial class CustomerDialog : Window
{
    private readonly CustomerDto _dto;

    public CustomerDialog(CustomerDto dto)
    {
        InitializeComponent();
        _dto = dto;
        DataContext = _dto;
        if (!string.IsNullOrEmpty(dto.Password))
        {
            Pwd.Password = dto.Password;
        }
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        _dto.Password = Pwd.Password;
        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
