using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using AnhTuanWPF.ViewModels;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.Views;

public partial class BookingDialog : Window
{
    private readonly BookingReservationDto _dto;
    private readonly ICustomerService _customerService;
    private readonly IRoomInformationService _roomService;

    public BookingDialog(BookingReservationDto dto)
    {
        InitializeComponent();
        _dto = dto;
        DataContext = _dto;

        _customerService = (ICustomerService)App.Services.GetService(typeof(ICustomerService))!;
        _roomService = (IRoomInformationService)App.Services.GetService(typeof(IRoomInformationService))!;

        Loaded += async (_, __) => await InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        // Load customers
        var customers = await _customerService.GetAllAsync();
        CboCustomers.ItemsSource = customers.Select(c => new { c.CustomerID, CustomerFullName = string.IsNullOrWhiteSpace(c.CustomerFullName) ? c.EmailAddress : c.CustomerFullName }).ToList();

        // Set booking date
        if (_dto.BookingDate.HasValue)
        {
            DpBooking.SelectedDate = new DateTime(_dto.BookingDate.Value.Year, _dto.BookingDate.Value.Month, _dto.BookingDate.Value.Day);
        }
        else
        {
            DpBooking.SelectedDate = DateTime.Today;
        }
    }

    private async void OnAddDetail(object sender, RoutedEventArgs e)
    {
        // Load rooms list for picker
        var rooms = await _roomService.GetAllAsync();
        var picker = new RoomPickerDialog(rooms);
        if (picker.ShowDialog() == true)
        {
            var picked = picker.Result;
            if (picked != null)
            {
                // basic validation: date/order handled in picker
                // ensure not duplicate same room+range (allow but could merge)
                _dto.Details.Add(new BookingDetailDto
                {
                    BookingReservationID = _dto.BookingReservationID,
                    RoomID = picked.RoomID,
                    RoomNumber = picked.RoomNumber,
                    StartDate = picked.StartDate,
                    EndDate = picked.EndDate,
                    ActualPrice = picked.ActualPrice
                });
                // refresh grid
                GridDetails.Items.Refresh();
            }
        }
    }

    private void OnDeleteDetail(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is BookingDetailDto detail)
        {
            _dto.Details.Remove(detail);
            GridDetails.Items.Refresh();
        }
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        var errors = ValidateAll();
        if (errors.Count > 0)
        {
            MessageBox.Show(string.Join("\n", errors), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (DpBooking.SelectedDate is DateTime dt)
        {
            _dto.BookingDate = DateOnly.FromDateTime(dt);
        }

        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private List<string> ValidateAll()
    {
        var errs = new List<string>();
        if (_dto.CustomerID <= 0) errs.Add("Khách hàng bắt buộc");
        if (_dto.Details.Count == 0) errs.Add("Phải thêm ít nhất một phòng");
        foreach (var d in _dto.Details)
        {
            if (d.StartDate > d.EndDate) errs.Add($"Khoảng ngày không hợp lệ cho phòng {d.RoomNumber}");
            if (d.ActualPrice.HasValue && d.ActualPrice.Value < 0) errs.Add($"Giá không hợp lệ cho phòng {d.RoomNumber}");
        }
        return errs;
    }
}
