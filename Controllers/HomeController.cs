using Microsoft.AspNetCore.Mvc;
using MovieReviewSite.Models;
using MovieReviewSite.Services;
using MovieReviewSite.ViewModels;
using MongoDB.Driver;

namespace MovieReviewSite.Controllers
{
    /// <summary>
    /// 前台首頁控制器
    /// 負責處理前台使用者可以看到的頁面：電影列表、電影詳情、評論功能、年度票選排行
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// MongoDB 資料庫服務實例（透過依賴注入取得）
        /// </summary>
        private readonly MongoDBService _mongoDBService;

        /// <summary>
        /// 建構函式：注入 MongoDB 服務
        /// </summary>
        /// <param name="mongoDBService">MongoDB 資料庫服務</param>
        public HomeController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        /// <summary>
        /// 顯示電影列表首頁
        /// 支援依分類和年度篩選電影，並依評分和投票數排序
        /// </summary>
        /// <param name="category">電影分類篩選條件（可選）</param>
        /// <param name="year">電影年度篩選條件（可選）</param>
        /// <returns>電影列表頁面視圖</returns>
        public IActionResult Index(string category = "", int? year = null)
        {
            // 建立 MongoDB 查詢過濾器建構器
            var filterBuilder = Builders<Movie>.Filter;
            // 初始化為空過濾器（表示查詢所有電影）
            var filter = filterBuilder.Empty;

            // 如果有指定分類，則添加分類過濾條件
            if (!string.IsNullOrEmpty(category))
            {
                filter = filterBuilder.And(filter, filterBuilder.Eq(m => m.Category, category));
            }

            // 如果有指定年度，則添加年度過濾條件
            if (year.HasValue)
            {
                filter = filterBuilder.And(filter, filterBuilder.Eq(m => m.ReleaseYear, year.Value));
            }

            // 執行查詢：依平均評分降序排序，再依投票數降序排序
            var movies = _mongoDBService.Movies.Find(filter)
                .SortByDescending(m => m.AverageRating) // 先依平均評分降序
                .ThenByDescending(m => m.TotalVotes) // 再依投票數降序
                .ToList();

            // 取得所有不重複的分類列表，用於下拉選單
            ViewBag.Categories = _mongoDBService.Movies.Find(_ => true).ToList()
                .Select(m => m.Category).Distinct().OrderBy(c => c).ToList();
            // 傳遞當前選中的分類和年度，用於保持篩選狀態
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedYear = year;

            return View(movies);
        }

        /// <summary>
        /// 顯示電影詳情頁面
        /// 包含電影完整資訊和所有相關評論
        /// </summary>
        /// <param name="id">電影唯一識別碼</param>
        /// <returns>電影詳情頁面視圖，如果電影不存在則返回 404</returns>
        public IActionResult Details(string id)
        {
            // 從資料庫查詢指定 ID 的電影
            var movie = _mongoDBService.Movies.Find(m => m.Id == id).FirstOrDefault();
            // 如果電影不存在，返回 404 錯誤
            if (movie == null)
            {
                return NotFound();
            }

            // 查詢該電影的所有評論，依建立時間降序排序（最新的在前）
            var reviews = _mongoDBService.Reviews.Find(r => r.MovieId == id)
                .SortByDescending(r => r.CreatedDate)
                .ToList();

            // 建立視圖模型，將電影資料和評論資料組合在一起
            var viewModel = new MovieViewModel
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ImageUrl = movie.ImageUrl,
                Category = movie.Category,
                ReleaseYear = movie.ReleaseYear,
                Director = movie.Director,
                AverageRating = movie.AverageRating,
                TotalVotes = movie.TotalVotes,
                // 將評論資料轉換為視圖模型
                Reviews = reviews.Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    UserName = r.UserName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate
                }).ToList()
            };

            return View(viewModel);
        }

        /// <summary>
        /// 新增電影評論（AJAX 請求）
        /// 接收使用者提交的評論資料，儲存到資料庫，並更新電影的平均評分
        /// </summary>
        /// <param name="movieId">電影唯一識別碼</param>
        /// <param name="userName">評論者名稱</param>
        /// <param name="rating">評分（1-5 星）</param>
        /// <param name="comment">評論內容</param>
        /// <returns>JSON 格式的結果（success: true/false, message: 錯誤訊息）</returns>
        [HttpPost]
        public IActionResult AddReview(string movieId, string userName, int rating, string comment)
        {
            // 驗證必填欄位
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(comment))
            {
                return Json(new { success = false, message = "請填寫所有欄位" });
            }

            // 驗證評分範圍（必須在 1-5 之間）
            if (rating < 1 || rating > 5)
            {
                return Json(new { success = false, message = "評分必須在1-5之間" });
            }

            // 建立新的評論物件
            var review = new Review
            {
                MovieId = movieId,
                UserName = userName,
                Rating = rating,
                Comment = comment,
                CreatedDate = DateTime.Now
            };

            // 將評論插入資料庫
            _mongoDBService.Reviews.InsertOne(review);

            // 更新電影的平均評分和投票數
            var movie = _mongoDBService.Movies.Find(m => m.Id == movieId).FirstOrDefault();
            if (movie != null)
            {
                // 取得該電影的所有評論
                var allReviews = _mongoDBService.Reviews.Find(r => r.MovieId == movieId).ToList();
                // 更新投票數（評論總數）
                movie.TotalVotes = allReviews.Count;
                // 計算平均評分（如果有評論則計算平均值，否則為 0）
                movie.AverageRating = allReviews.Any() ? allReviews.Average(r => r.Rating) : 0;

                // 更新資料庫中的電影資料
                _mongoDBService.Movies.ReplaceOne(m => m.Id == movieId, movie);
            }

            // 返回成功結果
            return Json(new { success = true });
        }

        /// <summary>
        /// 顯示年度票選排行頁面
        /// 顯示評分最高的前 20 部電影，可依年度篩選
        /// </summary>
        /// <param name="year">年度篩選條件（可選）</param>
        /// <returns>年度票選排行頁面視圖</returns>
        public IActionResult Rankings(int? year = null)
        {
            // 建立 MongoDB 查詢過濾器建構器
            var filterBuilder = Builders<Movie>.Filter;
            // 初始化為空過濾器
            var filter = filterBuilder.Empty;

            // 如果有指定年度，則添加年度過濾條件
            if (year.HasValue)
            {
                filter = filterBuilder.Eq(m => m.ReleaseYear, year.Value);
            }

            // 執行查詢：依平均評分降序排序，再依投票數降序排序，限制返回前 20 筆
            var movies = _mongoDBService.Movies.Find(filter)
                .SortByDescending(m => m.AverageRating) // 先依平均評分降序
                .ThenByDescending(m => m.TotalVotes) // 再依投票數降序
                .Limit(20) // 限制返回前 20 筆資料
                .ToList();

            // 傳遞當前選中的年度
            ViewBag.SelectedYear = year;
            // 取得所有不重複的年度列表，用於下拉選單
            ViewBag.AvailableYears = _mongoDBService.Movies.Find(_ => true).ToList()
                .Select(m => m.ReleaseYear).Distinct().OrderByDescending(y => y).ToList();

            return View(movies);
        }
    }
}
