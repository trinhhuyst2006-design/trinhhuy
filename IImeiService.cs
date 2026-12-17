using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Tra cứu và Quản lý mã IMEI điện thoại.
/// </summary>
public interface IImeiService
{
    /// <summary>
    /// Tra cứu nhanh thông tin máy theo số IMEI 15 chữ số (tận dụng Unique Index IX_ProductImeis_ImeiCode).
    /// </summary>
    Task<ProductImeiDto?> GetByImeiCodeAsync(string imeiCode);

    /// <summary>
    /// Lấy danh sách mã IMEI có lọc theo sản phẩm, trạng thái và phân trang.
    /// </summary>
    Task<PagedResult<ProductImeiDto>> GetImeisPagedAsync(ProductImeiFilterDto filter);

    /// <summary>
    /// Lấy danh sách các mã IMEI đang ở trạng thái InStock của một mẫu điện thoại để bán tại quầy POS.
    /// </summary>
    Task<List<ProductImeiDto>> GetInStockImeisByProductAsync(int productId);
}
