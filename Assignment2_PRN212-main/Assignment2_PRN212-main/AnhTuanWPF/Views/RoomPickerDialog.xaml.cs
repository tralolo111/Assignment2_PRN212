using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.Views;

public partial class RoomPickerDialog : Window
{
    private readonly List<RoomInformationDto> _rooms;

    public class PickResult
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal? ActualPrice { get; set; }
    }

    public PickResult? Result { get; private set; }

    public RoomPickerDialog(List<RoomInformationDto> rooms)
    {
        InitializeComponent();
        _rooms = rooms;
        GridRooms.ItemsSource = _rooms;
    }

    private void OnSearch(object sender, RoutedEventArgs e)
    {
        var kw = (TxtKeyword.Text ?? string.Empty).Trim();
        var filtered = string.IsNullOrEmpty(kw)
            ? _rooms
            : _rooms.Where(r => (r.RoomNumber?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false)
                              || (r.RoomTypeName?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        GridRooms.ItemsSource = filtered;
    }

    private void OnPick(object sender, RoutedEventArgs e)
    {
        if (GridRooms.SelectedItem is not RoomInformationDto room)
        {
            MessageBox.Show("Chọn một phòng", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (DpStart.SelectedDate is not DateTime sdt || DpEnd.SelectedDate is not DateTime edt)
        {
            MessageBox.Show("Chọn ngày bắt đầu/kết thúc", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (sdt.Date > edt.Date)
        {
            MessageBox.Show("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        decimal? price = null;
        if (!string.IsNullOrWhiteSpace(TxtPrice.Text))
        {
            if (decimal.TryParse(TxtPrice.Text, out var p)) price = p; else
            {
                MessageBox.Show("Giá không hợp lệ", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        Result = new PickResult
        {
            RoomID = room.RoomID,
            RoomNumber = room.RoomNumber,
            StartDate = DateOnly.FromDateTime(sdt.Date),
            EndDate = DateOnly.FromDateTime(edt.Date),
            ActualPrice = price ?? room.RoomPricePerDay
        };
        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
