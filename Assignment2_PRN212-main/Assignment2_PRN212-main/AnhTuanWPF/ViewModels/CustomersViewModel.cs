using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    private readonly ICustomerService _service;

    [ObservableProperty]
    private string? keyword;

    [ObservableProperty]
    private CustomerDto? selectedItem;

    public ObservableCollection<CustomerDto> Items { get; } = new();

    public CustomersViewModel(ICustomerService service)
    {
        _service = service;
    }

    [RelayCommand]
    public async Task Load()
    {
        var data = await _service.GetAllAsync();
        Items.Clear();
        foreach (var c in data) Items.Add(c);
    }

    [RelayCommand]
    public async Task Search()
    {
        var data = await _service.SearchAsync(Keyword);
        Items.Clear();
        foreach (var c in data) Items.Add(c);
    }

    [RelayCommand]
    public async Task Add()
    {
        var dto = new CustomerDto { CustomerStatus = 1 };
        var dlg = new Views.CustomerDialog(dto);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errors) = await _service.CreateAsync(dto);
            if (!ok)
            {
                MessageBox.Show(string.Join("\n", errors), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            await Load();
        }
    }

    [RelayCommand]
    public async Task Edit(CustomerDto? selected)
    {
        if (selected == null) return;
        var copy = new CustomerDto
        {
            CustomerID = selected.CustomerID,
            CustomerFullName = selected.CustomerFullName,
            Telephone = selected.Telephone,
            EmailAddress = selected.EmailAddress,
            CustomerBirthday = selected.CustomerBirthday,
            CustomerStatus = selected.CustomerStatus,
            Password = selected.Password
        };
        var dlg = new Views.CustomerDialog(copy);
        if (dlg.ShowDialog() == true)
        {
            var (ok, errors) = await _service.UpdateAsync(copy);
            if (!ok)
            {
                MessageBox.Show(string.Join("\n", errors), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            await Load();
        }
    }

    [RelayCommand]
    public async Task Delete(CustomerDto? selected)
    {
        if (selected == null) return;
        if (MessageBox.Show($"Xóa khách hàng '{selected.CustomerFullName}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var (ok, error) = await _service.DeleteAsync(selected.CustomerID);
            if (!ok)
            {
                MessageBox.Show(error ?? "Không thể xóa", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            await Load();
        }
    }
}
