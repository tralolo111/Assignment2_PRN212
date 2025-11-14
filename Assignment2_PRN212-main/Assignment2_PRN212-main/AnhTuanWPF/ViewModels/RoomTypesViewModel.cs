using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class RoomTypesViewModel : ObservableObject
{
    private readonly IRoomTypeService _service;

    [ObservableProperty]
    private string? keyword;

    public ObservableCollection<RoomTypeDto> Items { get; } = new();

    public RoomTypesViewModel(IRoomTypeService service) => _service = service;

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
        var list = await _service.SearchAsync(Keyword);
        Items.Clear();
        foreach (var x in list) Items.Add(x);
    }

    [RelayCommand]
    public async Task Add()
    {
        var dto = new RoomTypeDto();
        var dlg = new Views.RoomTypeDialog(dto);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errs) = await _service.CreateAsync(dto);
            if (!ok) { MessageBox.Show(string.Join("\n", errs), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Load();
        }
    }

    [RelayCommand]
    public async Task Edit(RoomTypeDto? selected)
    {
        if (selected == null) return;
        var copy = new RoomTypeDto
        {
            RoomTypeID = selected.RoomTypeID,
            RoomTypeName = selected.RoomTypeName,
            TypeDescription = selected.TypeDescription,
            TypeNote = selected.TypeNote
        };
        var dlg = new Views.RoomTypeDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errs) = await _service.UpdateAsync(copy);
            if (!ok) { MessageBox.Show(string.Join("\n", errs), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Load();
        }
    }

    [RelayCommand]
    public async Task Delete(RoomTypeDto? selected)
    {
        if (selected == null) return;
        if (MessageBox.Show($"Xóa loại phòng '{selected.RoomTypeName}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var (ok, err) = await _service.DeleteAsync(selected.RoomTypeID);
            if (!ok) { MessageBox.Show(err ?? "Không thể xóa", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            await Load();
        }
    }
}
