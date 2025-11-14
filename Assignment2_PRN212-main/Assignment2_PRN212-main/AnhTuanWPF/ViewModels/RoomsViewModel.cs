using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class RoomsViewModel : ObservableObject
{
    private readonly IRoomInformationService _roomService;
    private readonly IRoomTypeService _roomTypeService;

    [ObservableProperty]
    private string? keyword;

    [ObservableProperty]
    private int? selectedRoomTypeId;

    public ObservableCollection<RoomInformationDto> Items { get; } = new();
    public ObservableCollection<RoomTypeDto> RoomTypes { get; } = new();

    public RoomsViewModel(IRoomInformationService roomService, IRoomTypeService roomTypeService)
    {
        _roomService = roomService;
        _roomTypeService = roomTypeService;
    }

    [RelayCommand]
    public async Task Load()
    {
        var types = await _roomTypeService.GetAllAsync();
        RoomTypes.Clear();
        RoomTypes.Add(new RoomTypeDto { RoomTypeID = 0, RoomTypeName = "-- Tất cả --" });
        foreach (var t in types) RoomTypes.Add(t);

        await Search();
    }

    [RelayCommand]
    public async Task Search()
    {
        var list = await _roomService.SearchAsync(Keyword, SelectedRoomTypeId.HasValue && SelectedRoomTypeId.Value == 0 ? null : SelectedRoomTypeId);
        Items.Clear();
        foreach (var x in list) Items.Add(x);
    }

    [RelayCommand]
    public async Task Add()
    {
        var dto = new RoomInformationDto { RoomStatus = 1 };
        var dlg = new Views.RoomDialog(dto, RoomTypes);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errs) = await _roomService.CreateAsync(dto);
            if (!ok) { MessageBox.Show(string.Join("\n", errs), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Search();
        }
    }

    [RelayCommand]
    public async Task Edit(RoomInformationDto? selected)
    {
        if (selected == null) return;
        var copy = new RoomInformationDto
        {
            RoomID = selected.RoomID,
            RoomNumber = selected.RoomNumber,
            RoomDetailDescription = selected.RoomDetailDescription,
            RoomMaxCapacity = selected.RoomMaxCapacity,
            RoomTypeID = selected.RoomTypeID,
            RoomStatus = selected.RoomStatus,
            RoomPricePerDay = selected.RoomPricePerDay,
            RoomTypeName = selected.RoomTypeName
        };
        var dlg = new Views.RoomDialog(copy, RoomTypes);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errs) = await _roomService.UpdateAsync(copy);
            if (!ok) { MessageBox.Show(string.Join("\n", errs), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Search();
        }
    }

    [RelayCommand]
    public async Task Delete(RoomInformationDto? selected)
    {
        if (selected == null) return;
        if (MessageBox.Show($"Xóa phòng '{selected.RoomNumber}'? (Nếu đang dùng sẽ chuyển trạng thái)", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var (ok, err) = await _roomService.DeleteOrDeactivateAsync(selected.RoomID);
            if (!ok) { MessageBox.Show(err ?? "Không thể xóa", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Search();
        }
    }
}
