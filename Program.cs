using Microsoft.AspNetCore.Authentication.Cookies;
using MovieReviewSite.Services;

// 建立 Web 應用程式建構器
var builder = WebApplication.CreateBuilder(args);

// 註冊服務到依賴注入容器
// 添加 MVC 控制器和視圖支援
builder.Services.AddControllersWithViews();
// 添加 Razor 頁面支援，並啟用執行時編譯（開發時可即時看到視圖變更）
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

// MongoDB 資料庫服務配置
// 使用單例模式註冊 MongoDBService，確保整個應用程式共用同一個資料庫連接實例
builder.Services.AddSingleton<MongoDBService>();

// 身份驗證配置
// 使用 Cookie 認證方式進行身份驗證
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // 設定未登入時重定向到登入頁面的路徑
        options.LoginPath = "/Account/Login";
        // 設定登出後重定向的路徑
        options.LogoutPath = "/Account/Logout";
        // 設定無權限存取時重定向的路徑
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Session 會話配置
builder.Services.AddSession(options =>
{
    // 設定 Session 過期時間為 30 分鐘
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    // 設定 Cookie 僅能透過 HTTP 存取，防止 JavaScript 存取（防止 XSS 攻擊）
    options.Cookie.HttpOnly = true;
    // 標記此 Cookie 為必要，即使使用者未同意 Cookie 政策也會設定
    options.Cookie.IsEssential = true;
});

// 建構 Web 應用程式
var app = builder.Build();

// 配置 HTTP 請求處理管道
// 如果不是開發環境，則使用錯誤處理頁面並啟用 HTTPS 嚴格傳輸安全（HSTS）
if (!app.Environment.IsDevelopment())
{
    // 設定錯誤處理頁面
    app.UseExceptionHandler("/Home/Error");
    // 啟用 HTTPS 嚴格傳輸安全標頭
    app.UseHsts();
}

// 啟用 HTTPS 重定向（將 HTTP 請求重定向到 HTTPS）
app.UseHttpsRedirection();
// 啟用靜態檔案服務（CSS、JavaScript、圖片等）
app.UseStaticFiles();

// 啟用路由功能
app.UseRouting();

// 啟用 Session 功能（必須在 UseRouting 之後）
app.UseSession();
// 啟用身份驗證功能（必須在 UseRouting 之後）
app.UseAuthentication();
// 啟用授權功能（必須在 UseAuthentication 之後）
app.UseAuthorization();

// 設定預設路由規則
// 格式：{controller}/{action}/{id?}
// 例如：Home/Index、Movie/Edit/123
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 啟動應用程式
app.Run();
