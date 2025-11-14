using FUMiniHotelSystem.Application.DTOs;

namespace FUMiniHotelSystem.Application.Abstractions;

public interface IReportService
{
    Task<ReportResultDto> GetReportAsync(DateOnly? from, DateOnly? to);
}
