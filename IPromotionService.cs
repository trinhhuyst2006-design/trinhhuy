using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Quản lý và Áp dụng Mã khuyến mãi.
/// </summary>
public interface IPromotionService
{
    Task<List<PromotionDto>> GetAllAsync(bool includeInactive = false);
    Task<PromotionDto> CreateAsync(CreateUpdatePromotionDto dto);
    Task<PromotionDto> UpdateAsync(int id, CreateUpdatePromotionDto dto);
    Task<bool> ToggleStatusAsync(int id);

    /// <summary>
    /// Kiểm tra điều kiện áp dụng mã khuyến mãi và tính số tiền được giảm cho đơn hàng POS.
    /// </summary>
    Task<ApplyPromoResultDto> ValidateAndCalculateDiscountAsync(string promoCode, decimal subTotal);
}
