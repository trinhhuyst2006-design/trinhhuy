using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using QuanLyCuaHangDT.Data;
using QuanLyCuaHangDT.Services.Implementations;
using QuanLyCuaHangDT.Services.Interfaces;
using QuanLyCuaHangDT.UI.Auth;
using QuanLyCuaHangDT.UI.Catalog;
using QuanLyCuaHangDT.UI.Common;
using QuanLyCuaHangDT.UI.Customers;
using QuanLyCuaHangDT.UI.Inventory;
using QuanLyCuaHangDT.UI.Main;
using QuanLyCuaHangDT.UI.Reports;
using QuanLyCuaHangDT.UI.Sales;
using QuanLyCuaHangDT.UI.Users;
using QuanLyCuaHangDT.UI.Warranty;

namespace QuanLyCuaHangDT;

/// <summary>
/// Điểm khởi chạy chính của ứng dụng Windows Forms Quản lý Cửa hàng Điện thoại (.NET 8 + MySQL).
/// Chịu trách nhiệm cấu hình Dependency Injection, kết nối MySQL và nạp dữ liệu mẫu ban đầu.
/// </summary>
internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    public static IConfiguration Configuration { get; private set; } = null!;

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // 1. Nạp cấu hình từ tệp appsettings.json
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // 2. Khởi tạo DI Container và đăng ký các dịch vụ tầng DAL/BLL
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        // 3. Tự động khởi tạo CSDL MySQL & nạp dữ liệu mẫu (Data Seeding)
        using (var scope = ServiceProvider.CreateScope())
        {
            try
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                DbInitializer.InitializeAsync(context).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kết nối hoặc khởi tạo CSDL MySQL:\n{ex.Message}",
                    "Lỗi Khởi Tạo Hệ Thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
        }

        // Vòng lặp phiên làm việc: LoginForm -> MainForm -> Đăng xuất -> quay lại LoginForm
        while (true)
        {
            using var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using var mainForm = ServiceProvider.GetRequiredService<MainForm>();
            Application.Run(mainForm);

            // Nếu người dùng đóng MainForm bằng nút [X] khi vẫn đang đăng nhập -> thoát hẳn ứng dụng
            if (UserSession.IsLoggedIn)
            {
                break;
            }
        }
    }

    /// <summary>
    /// Đăng ký DbContext (Pomelo MySQL), Logging và các Services vào Dependency Injection Container.
    /// </summary>
    /// <param name="services">Bộ sưu tập dịch vụ của .NET DI.</param>
    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        var connectionString = Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'DefaultConnection' trong appsettings.json.");
        var serverVersion = ServerVersion.AutoDetect(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySql(connectionString, serverVersion, mySqlOptions =>
            {
                // Tự động thử lại tối đa 3 lần nếu kết nối MySQL bị gián đoạn tạm thời
                mySqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            });

            #if DEBUG
            // Ghi câu lệnh SQL EF Core sinh ra để phục vụ kiểm thử hiệu năng & N+1 Query
            options.EnableSensitiveDataLogging();
            options.LogTo(Console.WriteLine, LogLevel.Information);
            #endif
        });

        // Đăng ký Services Giai đoạn 2 (Xác thực, Danh mục, Sản phẩm & Khách hàng)
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();

        // Đăng ký Services Giai đoạn 3 (Nhà cung cấp, Nhập kho & Quản lý IMEI)
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IImportService, ImportService>();
        services.AddScoped<IImeiService, ImeiService>();

        // Đăng ký Services Giai đoạn 4 (Khuyến mãi, Bán hàng POS & Bảo hành)
        services.AddScoped<IPromotionService, PromotionService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IWarrantyService, WarrantyService>();

        // Đăng ký Service Giai đoạn 5 (Dashboard & Báo cáo Thống kê)
        services.AddScoped<IReportService, ReportService>();

        // Đăng ký Forms & UserControls (Tầng Giao diện WinForms)
        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<CatalogShellControl>();
        services.AddTransient<InventoryShellControl>();
        services.AddTransient<CustomerShellControl>();
        services.AddTransient<SalesShellControl>();
        services.AddTransient<WarrantyViewControl>();
        services.AddTransient<DashboardViewControl>();
        services.AddTransient<ReportViewControl>();
        services.AddTransient<UserViewControl>();
        services.AddTransient<FormChangePassword>();
    }
}
