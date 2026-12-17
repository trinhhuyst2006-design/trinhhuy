using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Nhập kho điện thoại, sinh mã IMEI và hủy phiếu nhập (ACID Transaction).
/// </summary>
public interface IImportService
{
    /// <summary>
    /// Lập phiếu nhập kho mới trong Database Transaction: sinh mã PN-yyyyMMdd-XXXX, tạo ProductImei và cộng StockQuantity.
    /// </summary>
    Task<ImportReceiptDto> CreateImportReceiptAsync(CreateImportReceiptDto dto);

    /// <summary>
    /// Hủy phiếu nhập kho trong Transaction (chỉ thành công nếu chưa có IMEI nào trong phiếu đã bán).
    /// </summary>
    Task<bool> CancelImportReceiptAsync(int receiptId, string reason);

    /// <summary>
    /// Lấy danh sách phiếu nhập kho có lọc và phân trang.
    /// </summary>
    Task<PagedResult<ImportReceiptDto>> GetImportReceiptsPagedAsync(ImportReceiptFilterDto filter);

    /// <summary>
    /// Lấy chi tiết một phiếu nhập kho theo Id (bao gồm dòng sản phẩm và danh sách IMEI).
    /// </summary>
    Task<ImportReceiptDto?> GetByIdAsync(int id);
}
