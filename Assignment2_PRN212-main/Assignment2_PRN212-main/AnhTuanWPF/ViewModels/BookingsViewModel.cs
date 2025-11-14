using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class BookingsViewModel : ObservableObject
{
    private readonly IBookingService _service;

    [ObservableProperty]
    private DateOnly? fromDate;

    [ObservableProperty]
    private DateOnly? toDate;

    [ObservableProperty]
    private int? customerId;

    public ObservableCollection<BookingReservationDto> Items { get; } = new();

    public BookingsViewModel(IBookingService service) => _service = service;

    [RelayCommand]
    public async Task Load()
    {
        var list = await _service.GetAllAsync();
        Items.Clear();
        foreach (var x in list) Items.Add(x);
    }

    [RelayCommand]
    public async Task Search()
    {
        var list = await _service.SearchAsync(FromDate, ToDate, CustomerId);
        Items.Clear();
        foreach (var x in list) Items.Add(x);
    }

    [RelayCommand]
    public async Task Add()
    {
        var dto = new BookingReservationDto
        {
            BookingDate = DateOnly.FromDateTime(System.DateTime.Today),
            BookingStatus = 1
        };
        var dlg = new Views.BookingDialog(dto);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errors, _) = await _service.CreateAsync(dto);
            if (!ok) { MessageBox.Show(string.Join("\n", errors), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Search();
        }
    }

    [RelayCommand]
    public async Task Edit(BookingReservationDto? selected)
    {
        if (selected == null) return;
        var copy = new BookingReservationDto
        {
            BookingReservationID = selected.BookingReservationID,
            BookingDate = selected.BookingDate,
            TotalPrice = selected.TotalPrice,
            CustomerID = selected.CustomerID,
            BookingStatus = selected.BookingStatus,
            CustomerName = selected.CustomerName,
            Details = selected.Details.Select(d => new BookingDetailDto
            {
                BookingReservationID = d.BookingReservationID,
                RoomID = d.RoomID,
                RoomNumber = d.RoomNumber,
                StartDate = d.StartDate,
                EndDate = d.EndDate,
                ActualPrice = d.ActualPrice
            }).ToList()
        };
        var dlg = new Views.BookingDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errors) = await _service.UpdateAsync(copy);
            if (!ok) { MessageBox.Show(string.Join("\n", errors), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Search();
        }
    }

    [RelayCommand]
    public async Task Delete(BookingReservationDto? selected)
    {
        if (selected == null) return;
        if (MessageBox.Show($"Xóa đơn đặt phòng #{selected.BookingReservationID}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var (ok, error) = await _service.DeleteAsync(selected.BookingReservationID);
            if (!ok) { MessageBox.Show(error ?? "Không thể xóa", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Search();
        }
    }
}
