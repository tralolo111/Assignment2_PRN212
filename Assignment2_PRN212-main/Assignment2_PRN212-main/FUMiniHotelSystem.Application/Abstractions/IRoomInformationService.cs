using FUMiniHotelSystem.Application.DTOs;

namespace FUMiniHotelSystem.Application.Abstractions;

public interface IRoomInformationService
{
    Task<List<RoomInformationDto>> GetAllAsync();
    Task<List<RoomInformationDto>> SearchAsync(string? keyword, int? roomTypeId);
    Task<(bool ok, List<string> errors)> CreateAsync(RoomInformationDto dto);
    Task<(bool ok, List<string> errors)> UpdateAsync(RoomInformationDto dto);
    Task<(bool ok, string? error)> DeleteOrDeactivateAsync(int roomId);
}
