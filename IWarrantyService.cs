using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Tra cứu, Tiếp nhận và Xử lý Bảo hành điện thoại.
/// </summary>
public interface IWarrantyService
{
    /// <summary>
    /// Kiểm tra tình trạng và thời hạn bảo hành của máy điện thoại theo mã IMEI.
    /// </summary>
    Task<WarrantyCheckDto?> CheckWarrantyByImeiAsync(string imeiCode);

    /// <summary>
    /// Lập phiếu tiếp nhận bảo hành mới trong Transaction và chuyển trạng thái IMEI sang Warranty.
    /// </summary>
    Task<WarrantyTicketDto> CreateTicketAsync(CreateWarrantyTicketDto dto);

    /// <summary>
    /// Cập nhật tiến độ xử lý bảo hành và ghi nhận nhật ký WarrantyLog.
    /// </summary>
    Task<bool> UpdateTicketStatusAsync(UpdateWarrantyStatusDto dto);

    /// <summary>
    /// Lấy danh sách phiếu bảo hành có lọc và phân trang.
    /// </summary>
    Task<PagedResult<WarrantyTicketDto>> GetTicketsPagedAsync(WarrantyTicketFilterDto filter);

    /// <summary>
    /// Lấy chi tiết một phiếu bảo hành kèm lịch sử xử lý (WarrantyLogs).
    /// </summary>
    Task<WarrantyTicketDto?> GetByIdAsync(int id);
}
