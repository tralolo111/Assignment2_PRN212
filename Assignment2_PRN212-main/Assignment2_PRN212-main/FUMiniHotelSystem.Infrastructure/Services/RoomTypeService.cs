using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FUMiniHotelSystem.Infrastructure.Services;

public class RoomTypeService : IRoomTypeService
{
    private readonly FUMiniHotelDbContext _db;
    public RoomTypeService(FUMiniHotelDbContext db) => _db = db;

    public async Task<List<RoomTypeDto>> GetAllAsync() => await _db.RoomTypes
        .OrderBy(x => x.RoomTypeName)
        .Select(x => new RoomTypeDto
        {
            RoomTypeID = x.RoomTypeID,
            RoomTypeName = x.RoomTypeName,
            TypeDescription = x.TypeDescription,
            TypeNote = x.TypeNote
        }).ToListAsync();

    public async Task<List<RoomTypeDto>> SearchAsync(string? keyword)
    {
        keyword = (keyword ?? string.Empty).Trim();
        var q = _db.RoomTypes.AsQueryable();
        if (!string.IsNullOrEmpty(keyword)) q = q.Where(x => x.RoomTypeName.Contains(keyword));
        return await q.OrderBy(x => x.RoomTypeName).Select(x => new RoomTypeDto
        {
            RoomTypeID = x.RoomTypeID,
            RoomTypeName = x.RoomTypeName,
            TypeDescription = x.TypeDescription,
            TypeNote = x.TypeNote
        }).ToListAsync();
    }

    public async Task<(bool ok, List<string> errors)> CreateAsync(RoomTypeDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.RoomTypeName)) errors.Add("Tên loại phòng bắt buộc");
        if (errors.Count > 0) return (false, errors);
        await _db.RoomTypes.AddAsync(new Domain.Entities.RoomType
        {
            RoomTypeName = dto.RoomTypeName,
            TypeDescription = dto.TypeDescription,
            TypeNote = dto.TypeNote
        });
        await _db.SaveChangesAsync();
        return (true, errors);
    }

    public async Task<(bool ok, List<string> errors)> UpdateAsync(RoomTypeDto dto)
    {
        var errors = new List<string>();
        if (dto.RoomTypeID <= 0) errors.Add("ID không hợp lệ");
        if (string.IsNullOrWhiteSpace(dto.RoomTypeName)) errors.Add("Tên loại phòng bắt buộc");
        if (errors.Count > 0) return (false, errors);
        var entity = await _db.RoomTypes.FindAsync(dto.RoomTypeID);
        if (entity == null) { errors.Add("Không tìm thấy loại phòng"); return (false, errors); }
        entity.RoomTypeName = dto.RoomTypeName;
        entity.TypeDescription = dto.TypeDescription;
        entity.TypeNote = dto.TypeNote;
        await _db.SaveChangesAsync();
        return (true, errors);
    }

    public async Task<(bool ok, string? error)> DeleteAsync(int roomTypeId)
    {
        var inUse = await _db.RoomInformations.AnyAsync(r => r.RoomTypeID == roomTypeId);
        if (inUse) return (false, "Loại phòng đang được dùng, không thể xóa");
        var entity = await _db.RoomTypes.FindAsync(roomTypeId);
        if (entity == null) return (false, "Không tìm thấy loại phòng");
        _db.RoomTypes.Remove(entity);
        await _db.SaveChangesAsync();
        return (true, null);
    }
}
