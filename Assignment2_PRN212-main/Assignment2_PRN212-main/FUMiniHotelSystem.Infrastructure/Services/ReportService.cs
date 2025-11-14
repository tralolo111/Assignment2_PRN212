using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FUMiniHotelSystem.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly FUMiniHotelDbContext _db;
    public ReportService(FUMiniHotelDbContext db) => _db = db;

    public async Task<ReportResultDto> GetReportAsync(DateOnly? from, DateOnly? to)
    {
        var q = _db.BookingReservations
            .Include(b => b.Customer)
            .Include(b => b.BookingDetails)
            .AsQueryable();
        if (from.HasValue) q = q.Where(b => b.BookingDate >= from);
        if (to.HasValue) q = q.Where(b => b.BookingDate <= to);

        var rows = await q
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new ReportRowDto
            {
                BookingReservationID = b.BookingReservationID,
                BookingDate = b.BookingDate,
                CustomerName = b.Customer!.CustomerFullName,
                TotalPrice = b.TotalPrice ?? 0m
            }).ToListAsync();

        var result = new ReportResultDto
        {
            Rows = rows,
            OrderCount = rows.Count,
            TotalRevenue = rows.Sum(r => r.TotalPrice)
        };
        return result;
    }
}
