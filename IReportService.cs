using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Thống kê Dashboard, Doanh thu, Lợi nhuận và Cảnh báo tồn kho.
/// </summary>
public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    Task<List<RevenueChartPointDto>> GetRevenueAndProfitByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task<List<TopProductDto>> GetTopSellingProductsAsync(DateTime fromDate, DateTime toDate, int topN = 5);
    Task<List<LowStockProductDto>> GetLowStockProductsAsync(int threshold = 5);
}
