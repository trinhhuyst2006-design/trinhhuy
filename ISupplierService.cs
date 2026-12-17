using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Quản lý Nhà cung cấp điện thoại.
/// </summary>
public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync(bool includeInactive = false);
    Task<List<LookupItemDto>> GetLookupAsync();
    Task<SupplierDto?> GetByIdAsync(int id);
    Task<SupplierDto> CreateAsync(CreateUpdateSupplierDto dto);
    Task<SupplierDto> UpdateAsync(int id, CreateUpdateSupplierDto dto);
    Task<bool> ToggleStatusAsync(int id);
}
