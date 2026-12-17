using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa nghiệp vụ Quản lý Khách hàng và Tích điểm thành viên.
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Lấy danh sách khách hàng có lọc và phân trang.
    /// </summary>
    Task<PagedResult<CustomerDto>> GetCustomersPagedAsync(CustomerFilterDto filter);

    /// <summary>
    /// Lấy thông tin khách hàng theo Id.
    /// </summary>
    Task<CustomerDto?> GetByIdAsync(int id);

    /// <summary>
    /// Tra cứu tức thì khách hàng theo Số điện thoại tại quầy POS (tận dụng Index IX_Customers_PhoneNumber).
    /// </summary>
    Task<CustomerDto?> GetByPhoneAsync(string phoneNumber);

    /// <summary>
    /// Thêm mới hồ sơ khách hàng (tự sinh mã KH-XXXXXX).
    /// </summary>
    Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto dto);

    /// <summary>
    /// Cập nhật thông tin hồ sơ khách hàng.
    /// </summary>
    Task<CustomerDto> UpdateAsync(int id, CreateUpdateCustomerDto dto);

    /// <summary>
    /// Cộng điểm tích lũy và tự động cập nhật hạng thành viên (Standard / Silver / Gold / VIP).
    /// </summary>
    Task<bool> AddLoyaltyPointsAsync(int customerId, int pointsToAdd);
}
