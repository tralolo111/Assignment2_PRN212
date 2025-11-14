using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FUMiniHotelSystem.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly FUMiniHotelDbContext _db;
    public BookingService(FUMiniHotelDbContext db) => _db = db;

    public async Task<List<BookingReservationDto>> GetAllAsync()
        => await _db.BookingReservations
            .Include(b => b.Customer)
            .Include(b => b.BookingDetails).ThenInclude(d => d.RoomInformation)
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new BookingReservationDto
            {
                BookingReservationID = b.BookingReservationID,
                BookingDate = b.BookingDate,
                TotalPrice = b.TotalPrice,
                CustomerID = b.CustomerID,
                BookingStatus = b.BookingStatus,
                CustomerName = b.Customer!.CustomerFullName,
                Details = b.BookingDetails.Select(d => new BookingDetailDto
                {
                    BookingReservationID = d.BookingReservationID,
                    RoomID = d.RoomID,
                    RoomNumber = d.RoomInformation!.RoomNumber,
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    ActualPrice = d.ActualPrice
                }).ToList()
            }).ToListAsync();

    public async Task<List<BookingReservationDto>> SearchAsync(DateOnly? from, DateOnly? to, int? customerId)
    {
        var q = _db.BookingReservations.Include(b => b.Customer).Include(b => b.BookingDetails).ThenInclude(d => d.RoomInformation).AsQueryable();
        if (from.HasValue) q = q.Where(b => b.BookingDate >= from);
        if (to.HasValue) q = q.Where(b => b.BookingDate <= to);
        if (customerId.HasValue) q = q.Where(b => b.CustomerID == customerId);
        return await q.OrderByDescending(b => b.BookingDate)
            .Select(b => new BookingReservationDto
            {
                BookingReservationID = b.BookingReservationID,
                BookingDate = b.BookingDate,
                TotalPrice = b.TotalPrice,
                CustomerID = b.CustomerID,
                BookingStatus = b.BookingStatus,
                CustomerName = b.Customer!.CustomerFullName,
                Details = b.BookingDetails.Select(d => new BookingDetailDto
                {
                    BookingReservationID = d.BookingReservationID,
                    RoomID = d.RoomID,
                    RoomNumber = d.RoomInformation!.RoomNumber,
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    ActualPrice = d.ActualPrice
                }).ToList()
            }).ToListAsync();
    }

    public async Task<(bool ok, List<string> errors, int id)> CreateAsync(BookingReservationDto dto)
    {
        var errors = Validate(dto);
        if (errors.Count > 0) return (false, errors, 0);

        // Check date overlaps for each detail by room
        foreach (var d in dto.Details)
        {
            if (await HasOverlapAsync(d.RoomID, d.StartDate, d.EndDate))
            {
                errors.Add($"Phòng {d.RoomID} đã bị trùng lịch");
            }
        }
        if (errors.Count > 0) return (false, errors, 0);

        // If id is 0, generate next id (since DB uses ValueGeneratedNever for script compatibility)
        var nextId = (await _db.BookingReservations.MaxAsync(b => (int?)b.BookingReservationID)) ?? 0;
        nextId++;

        var entity = new Domain.Entities.BookingReservation
        {
            BookingReservationID = nextId,
            BookingDate = dto.BookingDate ?? DateOnly.FromDateTime(DateTime.Today),
            CustomerID = dto.CustomerID,
            BookingStatus = dto.BookingStatus
        };
        await _db.BookingReservations.AddAsync(entity);
        foreach (var d in dto.Details)
        {
            await _db.BookingDetails.AddAsync(new Domain.Entities.BookingDetail
            {
                BookingReservationID = entity.BookingReservationID,
                RoomID = d.RoomID,
                StartDate = d.StartDate,
                EndDate = d.EndDate,
                ActualPrice = d.ActualPrice
            });
        }
        await UpdateTotalAsync(entity.BookingReservationID);
        await _db.SaveChangesAsync();
        return (true, errors, entity.BookingReservationID);
    }

    public async Task<(bool ok, List<string> errors)> UpdateAsync(BookingReservationDto dto)
    {
        var errors = Validate(dto);
        if (errors.Count > 0) return (false, errors);
        var entity = await _db.BookingReservations.Include(b => b.BookingDetails).FirstOrDefaultAsync(b => b.BookingReservationID == dto.BookingReservationID);
        if (entity == null) { errors.Add("Không tìm thấy đặt phòng"); return (false, errors); }

        // Check overlaps excluding current reservation
        foreach (var d in dto.Details)
        {
            if (await HasOverlapAsync(d.RoomID, d.StartDate, d.EndDate, excludeReservationId: dto.BookingReservationID))
            {
                errors.Add($"Phòng {d.RoomID} đã bị trùng lịch");
            }
        }
        if (errors.Count > 0) return (false, errors);

        entity.BookingDate = dto.BookingDate;
        entity.CustomerID = dto.CustomerID;
        entity.BookingStatus = dto.BookingStatus;
        // replace details
        _db.BookingDetails.RemoveRange(entity.BookingDetails);
        foreach (var d in dto.Details)
        {
            await _db.BookingDetails.AddAsync(new Domain.Entities.BookingDetail
            {
                BookingReservationID = entity.BookingReservationID,
                RoomID = d.RoomID,
                StartDate = d.StartDate,
                EndDate = d.EndDate,
                ActualPrice = d.ActualPrice
            });
        }
        await UpdateTotalAsync(entity.BookingReservationID);
        await _db.SaveChangesAsync();
        return (true, errors);
    }

    public async Task<(bool ok, string? error)> DeleteAsync(int reservationId)
    {
        var entity = await _db.BookingReservations.FindAsync(reservationId);
        if (entity == null) return (false, "Không tìm thấy đặt phòng");
        _db.BookingReservations.Remove(entity);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    private async Task<bool> HasOverlapAsync(int roomId, DateOnly start, DateOnly end, int? excludeReservationId = null)
    {
        var q = _db.BookingDetails.AsQueryable().Where(d => d.RoomID == roomId);
        if (excludeReservationId.HasValue) q = q.Where(d => d.BookingReservationID != excludeReservationId.Value);
        return await q.AnyAsync(d => !(end < d.StartDate || start > d.EndDate));
    }

    private async Task UpdateTotalAsync(int reservationId)
    {
        var total = await _db.BookingDetails.Where(d => d.BookingReservationID == reservationId).SumAsync(d => d.ActualPrice) ?? 0m;
        var res = await _db.BookingReservations.FindAsync(reservationId);
        if (res != null) res.TotalPrice = total;
    }

    private static List<string> Validate(BookingReservationDto dto)
    {
        var errs = new List<string>();
        if (dto.CustomerID <= 0) errs.Add("Khách hàng bắt buộc");
        if (dto.Details.Count == 0) errs.Add("Phải có ít nhất 1 phòng");
        foreach (var d in dto.Details)
        {
            if (d.StartDate > d.EndDate) errs.Add($"Khoảng ngày không hợp lệ cho phòng {d.RoomID}");
            if (d.ActualPrice.HasValue && d.ActualPrice.Value < 0) errs.Add($"Giá không hợp lệ cho phòng {d.RoomID}");
        }
        return errs;
    }
}
