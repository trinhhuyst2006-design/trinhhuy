using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Bán hàng tại quầy (POS), Lập & Hủy Hóa đơn trong Transaction ACID.
/// </summary>
public interface ISaleService
{
    /// <summary>
    /// Lập hóa đơn bán hàng mới trong Transaction: kiểm tra IMEI InStock / tồn kho -> áp khuyến mãi -> trừ kho -> chuyển IMEI sang Sold -> cộng điểm khách hàng.
    /// </summary>
    Task<SaleInvoiceDto> CreateInvoiceAsync(CreateSaleInvoiceDto dto);

    /// <summary>
    /// Hủy hóa đơn bán hàng trong Transaction: hoàn trả tồn kho, đưa IMEI về InStock và hoàn lượt khuyến mãi.
    /// </summary>
    Task<bool> CancelInvoiceAsync(int invoiceId, string cancelReason);

    /// <summary>
    /// Lấy danh sách hóa đơn bán hàng có lọc và phân trang.
    /// </summary>
    Task<PagedResult<SaleInvoiceDto>> GetInvoicesPagedAsync(SaleInvoiceFilterDto filter);

    /// <summary>
    /// Lấy chi tiết một hóa đơn bán hàng kèm danh sách sản phẩm và mã IMEI để hiển thị hoặc in hóa đơn.
    /// </summary>
    Task<SaleInvoiceDto?> GetByIdAsync(int id);
}
