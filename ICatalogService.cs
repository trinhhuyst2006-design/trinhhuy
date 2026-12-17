using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa nghiệp vụ Quản lý Thương hiệu (Brand) và Danh mục (Category).
/// </summary>
public interface ICatalogService
{
    // Thương hiệu (Brands)
    Task<List<BrandDto>> GetAllBrandsAsync(bool includeInactive = false);
    Task<List<LookupItemDto>> GetBrandLookupAsync();
    Task<BrandDto> CreateBrandAsync(CreateUpdateBrandDto dto);
    Task<BrandDto> UpdateBrandAsync(int id, CreateUpdateBrandDto dto);
    Task<bool> ToggleBrandStatusAsync(int id);

    // Danh mục sản phẩm (Categories)
    Task<List<CategoryDto>> GetAllCategoriesAsync(bool includeInactive = false);
    Task<List<LookupItemDto>> GetCategoryLookupAsync();
    Task<CategoryDto> CreateCategoryAsync(CreateUpdateCategoryDto dto);
    Task<CategoryDto> UpdateCategoryAsync(int id, CreateUpdateCategoryDto dto);
    Task<bool> ToggleCategoryStatusAsync(int id);
}
