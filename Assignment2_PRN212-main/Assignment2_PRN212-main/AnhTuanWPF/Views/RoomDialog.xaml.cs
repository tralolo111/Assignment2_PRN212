using System.Collections.ObjectModel;
using System.Windows;
using AnhTuanWPF.ViewModels;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.Views;

public partial class RoomDialog : Window
{
    private readonly RoomInformationDto _dto;
    public RoomDialog(RoomInformationDto dto, ObservableCollection<RoomTypeDto> roomTypes)
    {
        InitializeComponent();
        _dto = dto;
        DataContext = _dto;
        CboTypes.ItemsSource = roomTypes;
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
