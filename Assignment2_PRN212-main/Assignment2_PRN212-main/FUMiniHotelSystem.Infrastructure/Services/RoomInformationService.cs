using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FUMiniHotelSystem.Infrastructure.Services;

public class RoomInformationService : IRoomInformationService
{
    private readonly FUMiniHotelDbContext _db;
    public RoomInformationService(FUMiniHotelDbContext db) => _db = db;

    public async Task<List<RoomInformationDto>> GetAllAsync() => await _db.RoomInformations
        .Include(r => r.RoomType)
        .OrderBy(r => r.RoomNumber)
        .Select(r => new RoomInformationDto
        {
            RoomID = r.RoomID,
            RoomNumber = r.RoomNumber,
            RoomDetailDescription = r.RoomDetailDescription,
            RoomMaxCapacity = r.RoomMaxCapacity,
            RoomTypeID = r.RoomTypeID,
            RoomStatus = r.RoomStatus,
            RoomPricePerDay = r.RoomPricePerDay,
            RoomTypeName = r.RoomType!.RoomTypeName
        }).ToListAsync();

    public async Task<List<RoomInformationDto>> SearchAsync(string? keyword, int? roomTypeId)
    {
        keyword = (keyword ?? string.Empty).Trim();
        var q = _db.RoomInformations.Include(r => r.RoomType).AsQueryable();
        if (!string.IsNullOrEmpty(keyword))
        {
            q = q.Where(r => r.RoomNumber.Contains(keyword) || r.RoomDetailDescription!.Contains(keyword));
        }
        if (roomTypeId.HasValue) q = q.Where(r => r.RoomTypeID == roomTypeId.Value);
        return await q.OrderBy(r => r.RoomNumber).Select(r => new RoomInformationDto
        {
            RoomID = r.RoomID,
            RoomNumber = r.RoomNumber,
            RoomDetailDescription = r.RoomDetailDescription,
            RoomMaxCapacity = r.RoomMaxCapacity,
            RoomTypeID = r.RoomTypeID,
            RoomStatus = r.RoomStatus,
            RoomPricePerDay = r.RoomPricePerDay,
            RoomTypeName = r.RoomType!.RoomTypeName
        }).ToListAsync();
    }

    public async Task<(bool ok, List<string> errors)> CreateAsync(RoomInformationDto dto)
    {
        var errors = Validate(dto, isCreate: true);
        if (errors.Count > 0) return (false, errors);
        await _db.RoomInformations.AddAsync(new Domain.Entities.RoomInformation
        {
            RoomNumber = dto.RoomNumber,
            RoomDetailDescription = dto.RoomDetailDescription,
            RoomMaxCapacity = dto.RoomMaxCapacity,
            RoomTypeID = dto.RoomTypeID,
            RoomStatus = dto.RoomStatus,
            RoomPricePerDay = dto.RoomPricePerDay
        });
        await _db.SaveChangesAsync();
        return (true, errors);
    }

    public async Task<(bool ok, List<string> errors)> UpdateAsync(RoomInformationDto dto)
    {
        var errors = Validate(dto, isCreate: false);
        if (errors.Count > 0) return (false, errors);
        var entity = await _db.RoomInformations.FindAsync(dto.RoomID);
        if (entity == null) { errors.Add("Không tìm thấy phòng"); return (false, errors); }
        entity.RoomNumber = dto.RoomNumber;
        entity.RoomDetailDescription = dto.RoomDetailDescription;
        entity.RoomMaxCapacity = dto.RoomMaxCapacity;
        entity.RoomTypeID = dto.RoomTypeID;
        entity.RoomStatus = dto.RoomStatus;
        entity.RoomPricePerDay = dto.RoomPricePerDay;
        await _db.SaveChangesAsync();
        return (true, errors);
    }

    public async Task<(bool ok, string? error)> DeleteOrDeactivateAsync(int roomId)
    {
        var inUse = await _db.BookingDetails.AnyAsync(b => b.RoomID == roomId);
        var entity = await _db.RoomInformations.FindAsync(roomId);
        if (entity == null) return (false, "Không tìm thấy phòng");
        if (inUse)
        {
            entity.RoomStatus = 0; // deactivate
            await _db.SaveChangesAsync();
            return (true, null);
        }
        _db.RoomInformations.Remove(entity);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    private static List<string> Validate(RoomInformationDto dto, bool isCreate)
    {
        var errs = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.RoomNumber)) errs.Add("Số phòng bắt buộc");
        if (dto.RoomMaxCapacity.HasValue && dto.RoomMaxCapacity <= 0) errs.Add("Sức chứa phải > 0");
        if (dto.RoomPricePerDay.HasValue && dto.RoomPricePerDay < 0) errs.Add("Giá phải >= 0");
        if (dto.RoomTypeID <= 0) errs.Add("Loại phòng bắt buộc");
        return errs;
    }
}
