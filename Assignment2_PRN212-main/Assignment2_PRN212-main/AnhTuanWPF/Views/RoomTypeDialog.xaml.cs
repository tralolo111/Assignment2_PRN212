using System.Windows;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.Views;

public partial class RoomTypeDialog : Window
{
    private readonly RoomTypeDto _dto;
    public RoomTypeDialog(RoomTypeDto dto)
    {
        InitializeComponent();
        _dto = dto;
        DataContext = _dto;
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
