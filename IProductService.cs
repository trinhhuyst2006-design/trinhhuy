using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa nghiệp vụ Quản lý Sản phẩm (Mẫu điện thoại & Phụ kiện).
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Lấy danh sách sản phẩm có lọc theo thương hiệu/danh mục/từ khóa và phân trang.
    /// </summary>
    Task<PagedResult<ProductDto>> GetProductsPagedAsync(ProductFilterDto filter);

    /// <summary>
    /// Lấy chi tiết một sản phẩm theo khóa chính Id.
    /// </summary>
    Task<ProductDto?> GetByIdAsync(int id);

    /// <summary>
    /// Tra cứu nhanh một sản phẩm theo mã sản phẩm (ProductCode).
    /// </summary>
    Task<ProductDto?> GetByCodeAsync(string productCode);

    /// <summary>
    /// Thêm mới một mẫu sản phẩm vào danh mục kinh doanh.
    /// </summary>
    Task<ProductDto> CreateAsync(CreateUpdateProductDto dto);

    /// <summary>
    /// Cập nhật thông tin mẫu sản phẩm.
    /// </summary>
    Task<ProductDto> UpdateAsync(int id, CreateUpdateProductDto dto);

    /// <summary>
    /// Ngừng kinh doanh / Xóa mềm sản phẩm (đặt IsActive = false).
    /// </summary>
    Task<bool> SoftDeleteAsync(int id);
}
