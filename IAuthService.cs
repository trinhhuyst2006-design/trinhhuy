using QuanLyCuaHangDT.DTOs;

namespace QuanLyCuaHangDT.Services.Interfaces;

/// <summary>
/// Interface định nghĩa các nghiệp vụ Xác thực đăng nhập và Quản lý tài khoản nhân viên.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Kiểm tra thông tin đăng nhập của nhân viên.
    /// </summary>
    Task<LoginResultDto> LoginAsync(LoginRequestDto request);

    /// <summary>
    /// Đổi mật khẩu cho tài khoản đang đăng nhập.
    /// </summary>
    Task<(bool Success, string Message)> ChangePasswordAsync(int userId, ChangePasswordDto dto);

    /// <summary>
    /// Lấy danh sách toàn bộ tài khoản nhân viên trong hệ thống.
    /// </summary>
    Task<List<UserDto>> GetAllUsersAsync();

    /// <summary>
    /// Tạo mới tài khoản nhân sự (dành cho Admin).
    /// </summary>
    Task<UserDto> CreateUserAsync(CreateUserDto dto);

    /// <summary>
    /// Khóa hoặc mở khóa trạng thái hoạt động của một tài khoản.
    /// </summary>
    Task<bool> ToggleUserStatusAsync(int userId);
}
