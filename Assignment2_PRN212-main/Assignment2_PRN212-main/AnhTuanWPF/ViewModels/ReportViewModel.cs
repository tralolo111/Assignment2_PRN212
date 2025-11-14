using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;

namespace AnhTuanWPF.ViewModels;

public partial class ReportViewModel : ObservableObject
{
    private readonly IReportService _service;

    [ObservableProperty]
    private DateOnly? fromDate;

    [ObservableProperty]
    private DateOnly? toDate;

    [ObservableProperty]
    private decimal totalRevenue;

    [ObservableProperty]
    private int orderCount;

    public ObservableCollection<ReportRowDto> Rows { get; } = new();

    public ReportViewModel(IReportService service) => _service = service;

    [RelayCommand]
    public async Task Search()
    {
        var result = await _service.GetReportAsync(FromDate, ToDate);
        Rows.Clear();
        foreach (var r in result.Rows) Rows.Add(r);
        TotalRevenue = result.TotalRevenue;
        OrderCount = result.OrderCount;
    }
}
