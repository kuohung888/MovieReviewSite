using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MovieReviewSite.Models;
using MovieReviewSite.Services;
using System.Security.Claims;
using MongoDB.Driver;

namespace MovieReviewSite.Controllers
{
    /// <summary>
    /// 帳號管理控制器
    /// 負責處理管理員的登入和登出功能
    /// </summary>
    public class AccountController : Controller
    {
        /// <summary>
        /// MongoDB 資料庫服務實例（透過依賴注入取得）
        /// </summary>
        private readonly MongoDBService _mongoDBService;

        /// <summary>
        /// 建構函式：注入 MongoDB 服務
        /// </summary>
        /// <param name="mongoDBService">MongoDB 資料庫服務</param>
        public AccountController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        /// <summary>
        /// 顯示登入頁面（GET 請求）
        /// </summary>
        /// <returns>登入頁面視圖</returns>
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// 處理登入請求（POST 請求）
        /// 驗證管理員帳號密碼，成功則建立 Cookie 認證並重定向到電影管理頁面
        /// </summary>
        /// <param name="username">管理員帳號</param>
        /// <param name="password">管理員密碼</param>
        /// <returns>登入成功則重定向到電影管理頁面，失敗則返回登入頁面並顯示錯誤訊息</returns>
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            // 驗證輸入：檢查帳號和密碼是否為空
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "請輸入帳號和密碼";
                return View();
            }

            // 從資料庫查詢管理員帳號
            var admin = _mongoDBService.Admins.Find(a => a.Username == username).FirstOrDefault();

            // 驗證帳號是否存在，以及密碼是否正確（使用 BCrypt 驗證密碼雜湊值）
            if (admin == null || !BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash))
            {
                ViewBag.Error = "帳號或密碼錯誤";
                return View();
            }

            // 建立身份聲明（Claims）
            // Claims 包含使用者的身份資訊，用於授權判斷
            var claims = new List<Claim>
            {
                // 使用者名稱聲明
                new Claim(ClaimTypes.Name, admin.Username, ClaimValueTypes.String),
                // 角色聲明（標記為管理員）
                new Claim(ClaimTypes.Role, "Admin", ClaimValueTypes.String)
            };

            // 建立身份識別物件
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            // 設定認證屬性（例如：是否持久化 Cookie）
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true // 設定為 true 表示關閉瀏覽器後仍保持登入狀態
            };

            // 執行登入：建立認證 Cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // 登入成功，重定向到電影管理頁面
            return RedirectToAction("Index", "Movie");
        }

        /// <summary>
        /// 處理登出請求（POST 請求）
        /// 清除認證 Cookie 並重定向到首頁
        /// </summary>
        /// <returns>重定向到首頁</returns>
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // 執行登出：清除認證 Cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // 重定向到首頁
            return RedirectToAction("Index", "Home");
        }
    }
}
