using FUMiniHotelSystem.Application.Abstractions;
using FUMiniHotelSystem.Application.DTOs;
using FUMiniHotelSystem.Domain.Entities;
using FUMiniHotelSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FUMiniHotelSystem.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly FUMiniHotelDbContext _db;

    public CustomerService(FUMiniHotelDbContext db)
    {
        _db = db;
    }

    public async Task<CustomerDto?> GetByEmailAsync(string email)
    {
        var c = await _db.Customers.FirstOrDefaultAsync(x => x.EmailAddress == email);
        if (c == null) return null;
        return new CustomerDto
        {
            CustomerID = c.CustomerID,
            CustomerFullName = c.CustomerFullName,
            Telephone = c.Telephone,
            EmailAddress = c.EmailAddress,
            CustomerBirthday = c.CustomerBirthday,
            CustomerStatus = c.CustomerStatus,
            Password = c.Password
        };
    }

    public async Task<List<CustomerDto>> GetAllAsync()
        => await _db.Customers
            .OrderBy(c => c.CustomerFullName)
            .Select(c => new CustomerDto
            {
                CustomerID = c.CustomerID,
                CustomerFullName = c.CustomerFullName,
                Telephone = c.Telephone,
                EmailAddress = c.EmailAddress,
                CustomerBirthday = c.CustomerBirthday,
                CustomerStatus = c.CustomerStatus,
                Password = c.Password
            })
            .ToListAsync();

    public async Task<List<CustomerDto>> SearchAsync(string? keyword)
    {
        keyword = (keyword ?? string.Empty).Trim();
        var q = _db.Customers.AsQueryable();
        if (!string.IsNullOrEmpty(keyword))
        {
            q = q.Where(c => c.CustomerFullName!.Contains(keyword) || c.EmailAddress.Contains(keyword) || c.Telephone!.Contains(keyword));
        }
        return await q.OrderBy(c => c.CustomerFullName)
            .Select(c => new CustomerDto
            {
                CustomerID = c.CustomerID,
                CustomerFullName = c.CustomerFullName,
                Telephone = c.Telephone,
                EmailAddress = c.EmailAddress,
                CustomerBirthday = c.CustomerBirthday,
                CustomerStatus = c.CustomerStatus,
                Password = c.Password
            })
            .ToListAsync();
    }

    public async Task<(bool ok, List<string> errors)> CreateAsync(CustomerDto dto)
    {
        var errors = Validate(dto, isCreate: true);
        if (errors.Count > 0) return (false, errors);

        if (await _db.Customers.AnyAsync(c => c.EmailAddress == dto.EmailAddress))
        {
            errors.Add("Email đã tồn tại");
            return (false, errors);
        }

        var entity = new Customer
        {
            CustomerFullName = dto.CustomerFullName,
            Telephone = dto.Telephone,
            EmailAddress = dto.EmailAddress,
            CustomerBirthday = dto.CustomerBirthday,
            CustomerStatus = dto.CustomerStatus,
            Password = dto.Password
        };
        await _db.Customers.AddAsync(entity);
        await _db.SaveChangesAsync();
        dto.CustomerID = entity.CustomerID;
        return (true, errors);
    }

    public async Task<(bool ok, List<string> errors)> UpdateAsync(CustomerDto dto)
    {
        var errors = Validate(dto, isCreate: false);
        if (errors.Count > 0) return (false, errors);

        var entity = await _db.Customers.FindAsync(dto.CustomerID);
        if (entity == null)
        {
            errors.Add("Không tìm thấy khách hàng");
            return (false, errors);
        }
        if (await _db.Customers.AnyAsync(c => c.EmailAddress == dto.EmailAddress && c.CustomerID != dto.CustomerID))
        {
            errors.Add("Email đã tồn tại");
            return (false, errors);
        }
        entity.CustomerFullName = dto.CustomerFullName;
        entity.Telephone = dto.Telephone;
        entity.EmailAddress = dto.EmailAddress;
        entity.CustomerBirthday = dto.CustomerBirthday;
        entity.CustomerStatus = dto.CustomerStatus;
        entity.Password = dto.Password;
        await _db.SaveChangesAsync();
        return (true, errors);
    }

    public async Task<(bool ok, string? error)> DeleteAsync(int customerId)
    {
        var hasBookings = await _db.BookingReservations.AnyAsync(b => b.CustomerID == customerId);
        if (hasBookings)
        {
            return (false, "Khách hàng đã có giao dịch đặt phòng, không thể xóa");
        }
        var entity = await _db.Customers.FindAsync(customerId);
        if (entity == null) return (false, "Không tìm thấy khách hàng");
        _db.Customers.Remove(entity);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    private static List<string> Validate(CustomerDto dto, bool isCreate)
    {
        var errs = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.EmailAddress)) errs.Add("Email bắt buộc");
        if (!string.IsNullOrEmpty(dto.EmailAddress) && !dto.EmailAddress.Contains('@')) errs.Add("Email không hợp lệ");
        if (isCreate && string.IsNullOrWhiteSpace(dto.Password)) errs.Add("Mật khẩu bắt buộc");
        if (dto.CustomerBirthday.HasValue && dto.CustomerBirthday.Value > DateOnly.FromDateTime(DateTime.Today)) errs.Add("Ngày sinh không hợp lệ");
        return errs;
    }
}
