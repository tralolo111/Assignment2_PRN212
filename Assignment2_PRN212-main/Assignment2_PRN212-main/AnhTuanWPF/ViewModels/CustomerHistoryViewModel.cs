using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AnhTuanWPF.Services;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class CustomerHistoryViewModel : ObservableObject
{
    private readonly IAppSession _session;
    private readonly IBookingService _bookingService;

    public ObservableCollection<BookingReservationDto> Items { get; } = new();

    public CustomerHistoryViewModel(IAppSession session, IBookingService bookingService)
    {
        _session = session;
        _bookingService = bookingService;
    }

    [RelayCommand]
    public async Task Load()
    {
        if (_session.CustomerId == null) return;
        var list = await _bookingService.SearchAsync(null, null, _session.CustomerId);
        Items.Clear();
        foreach (var x in list) Items.Add(x);
    }
}
