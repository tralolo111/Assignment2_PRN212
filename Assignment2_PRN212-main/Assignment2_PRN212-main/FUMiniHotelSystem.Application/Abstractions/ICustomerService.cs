using FUMiniHotelSystem.Application.DTOs;

namespace FUMiniHotelSystem.Application.Abstractions;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync();
    Task<List<CustomerDto>> SearchAsync(string? keyword);
    Task<CustomerDto?> GetByEmailAsync(string email);
    Task<(bool ok, List<string> errors)> CreateAsync(CustomerDto dto);
    Task<(bool ok, List<string> errors)> UpdateAsync(CustomerDto dto);
    Task<(bool ok, string? error)> DeleteAsync(int customerId);
}
