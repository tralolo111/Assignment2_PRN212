using FUMiniHotelSystem.Application.DTOs;

namespace FUMiniHotelSystem.Application.Abstractions;

public interface IRoomTypeService
{
    Task<List<RoomTypeDto>> GetAllAsync();
    Task<List<RoomTypeDto>> SearchAsync(string? keyword);
    Task<(bool ok, List<string> errors)> CreateAsync(RoomTypeDto dto);
    Task<(bool ok, List<string> errors)> UpdateAsync(RoomTypeDto dto);
    Task<(bool ok, string? error)> DeleteAsync(int roomTypeId);
}
