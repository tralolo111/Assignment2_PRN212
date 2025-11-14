using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AnhTuanWPF.Services;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class CustomerProfileViewModel : ObservableObject
{
    private readonly IAppSession _session;
    private readonly ICustomerService _service;

    [ObservableProperty]
    private CustomerDto? profile;

    public CustomerProfileViewModel(IAppSession session, ICustomerService service)
    {
        _session = session;
        _service = service;
    }

    [RelayCommand]
    public async Task Load()
    {
        if (_session.CustomerId == null && !string.IsNullOrWhiteSpace(_session.CustomerEmail))
        {
            var c = await _service.GetByEmailAsync(_session.CustomerEmail!);
            Profile = c;
            return;
        }
        var list = await _service.SearchAsync(_session.CustomerEmail);
        Profile = list.Count > 0 ? list[0] : null;
    }

    [RelayCommand]
    public async Task Save()
    {
        if (Profile == null) return;
        var errs = Validate(Profile);
        if (errs.Count > 0)
        {
            MessageBox.Show(string.Join("\n", errs), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        var (ok, errors) = await _service.UpdateAsync(Profile);
        if (!ok)
        {
            MessageBox.Show(string.Join("\n", errors), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        MessageBox.Show("Lưu thành công", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private static System.Collections.Generic.List<string> Validate(CustomerDto dto)
    {
        var errs = new System.Collections.Generic.List<string>();
        if (string.IsNullOrWhiteSpace(dto.EmailAddress) || !dto.EmailAddress.Contains('@')) errs.Add("Email không hợp lệ");
        if (dto.CustomerBirthday.HasValue && dto.CustomerBirthday.Value > DateOnly.FromDateTime(System.DateTime.Today)) errs.Add("Ngày sinh không hợp lệ");
        return errs;
    }
}
