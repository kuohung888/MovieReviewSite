using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReviewSite.Models;
using MovieReviewSite.Services;
using MovieReviewSite.ViewModels;
using MongoDB.Driver;

namespace MovieReviewSite.Controllers
{
    /// <summary>
    /// 電影管理控制器
    /// 負責處理管理員對電影資料的 CRUD 操作（新增、查詢、編輯、刪除）
    /// 此控制器需要管理員權限才能存取
    /// </summary>
    [Authorize(Roles = "Admin")] // 授權屬性：只有具有 "Admin" 角色的使用者才能存取此控制器
    public class MovieController : Controller
    {
        /// <summary>
        /// MongoDB 資料庫服務實例（透過依賴注入取得）
        /// </summary>
        private readonly MongoDBService _mongoDBService;

        /// <summary>
        /// 建構函式：注入 MongoDB 服務
        /// </summary>
        /// <param name="mongoDBService">MongoDB 資料庫服務</param>
        public MovieController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        /// <summary>
        /// 顯示電影管理列表頁面
        /// 支援依分類和年度篩選電影，並依建立時間降序排序
        /// </summary>
        /// <param name="category">電影分類篩選條件（可選）</param>
        /// <param name="year">電影年度篩選條件（可選）</param>
        /// <returns>電影管理列表頁面視圖</returns>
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

            // 執行查詢：依建立時間降序排序（最新的在前）
            var movies = _mongoDBService.Movies.Find(filter).SortByDescending(m => m.CreatedDate).ToList();

            // 取得所有不重複的分類列表，用於下拉選單
            ViewBag.Categories = _mongoDBService.Movies.Find(_ => true).ToList()
                .Select(m => m.Category).Distinct().OrderBy(c => c).ToList();
            // 傳遞當前選中的分類和年度，用於保持篩選狀態
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedYear = year;

            return View(movies);
        }

        /// <summary>
        /// 顯示新增電影頁面（GET 請求）
        /// </summary>
        /// <returns>新增電影表單頁面視圖</returns>
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// 處理新增電影請求（POST 請求）
        /// 驗證表單資料，通過則儲存到資料庫
        /// </summary>
        /// <param name="movie">電影資料模型（從表單自動綁定）</param>
        /// <returns>成功則重定向到列表頁面，失敗則返回表單頁面並顯示錯誤</returns>
        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            // 檢查模型驗證狀態
            if (ModelState.IsValid)
            {
                // 設定建立時間和更新時間為當前時間
                movie.CreatedDate = DateTime.Now;
                movie.UpdatedDate = DateTime.Now;
                // 將新電影插入資料庫
                _mongoDBService.Movies.InsertOne(movie);
                // 重定向到電影列表頁面
                return RedirectToAction("Index");
            }
            // 驗證失敗，返回表單頁面（會顯示驗證錯誤訊息）
            return View(movie);
        }

        /// <summary>
        /// 顯示編輯電影頁面（GET 請求）
        /// </summary>
        /// <param name="id">電影唯一識別碼</param>
        /// <returns>編輯電影表單頁面視圖，如果電影不存在則返回 404</returns>
        [HttpGet]
        public IActionResult Edit(string id)
        {
            // 從資料庫查詢指定 ID 的電影
            var movie = _mongoDBService.Movies.Find(m => m.Id == id).FirstOrDefault();
            // 如果電影不存在，返回 404 錯誤
            if (movie == null)
            {
                return NotFound();
            }
            // 返回編輯表單頁面，並傳入電影資料
            return View(movie);
        }

        /// <summary>
        /// 處理編輯電影請求（POST 請求）
        /// 驗證表單資料，通過則更新資料庫中的電影資料
        /// </summary>
        /// <param name="movie">電影資料模型（從表單自動綁定，包含更新後的資料）</param>
        /// <returns>成功則重定向到列表頁面，失敗則返回表單頁面並顯示錯誤</returns>
        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            // 檢查模型驗證狀態
            if (ModelState.IsValid)
            {
                // 更新更新時間為當前時間
                movie.UpdatedDate = DateTime.Now;
                // 更新資料庫中的電影資料（使用 ReplaceOne 完全替換）
                _mongoDBService.Movies.ReplaceOne(m => m.Id == movie.Id, movie);
                // 重定向到電影列表頁面
                return RedirectToAction("Index");
            }
            // 驗證失敗，返回表單頁面（會顯示驗證錯誤訊息）
            return View(movie);
        }

        /// <summary>
        /// 處理刪除電影請求（POST 請求）
        /// 刪除指定電影及其所有相關評論
        /// </summary>
        /// <param name="id">電影唯一識別碼</param>
        /// <returns>重定向到電影列表頁面</returns>
        [HttpPost]
        public IActionResult Delete(string id)
        {
            // 刪除指定 ID 的電影
            _mongoDBService.Movies.DeleteOne(m => m.Id == id);
            // 刪除該電影的所有相關評論（級聯刪除）
            _mongoDBService.Reviews.DeleteMany(r => r.MovieId == id);
            // 重定向到電影列表頁面
            return RedirectToAction("Index");
        }

        /// <summary>
        /// 初始化範例電影資料
        /// 從電影資料庫中隨機選取 20 筆不重複的電影資料插入到資料庫
        /// 參考 MyVideo 動漫網站的風格，包含各種類型的動漫和電影
        /// </summary>
        /// <returns>重定向到電影列表頁面</returns>
        [HttpPost]
        public IActionResult InitializeSampleData()
        {
            // 取得資料庫中現有的電影標題列表，用於檢查重複（不區分大小寫）
            var existingTitles = _mongoDBService.Movies.Find(_ => true)
                .ToList()
                .Select(m => m.Title.ToLowerInvariant())
                .ToHashSet();

            // 建立完整的電影資料庫（參考 MyVideo 動漫網站，包含 60+ 筆電影資料）
            var allMovies = new List<Movie>
            {
                // 動漫類（參考 MyVideo 動漫分類）
                new Movie { Title = "你的名字", Description = "住在鄉下的女高中生三葉，某天夢見自己變成住在東京的男高中生。而住在東京的男高中生瀧，也夢見自己變成住在鄉下的女高中生。兩人開始在夢中交換身體，體驗彼此的生活。", ImageUrl = "https://via.placeholder.com/300x450/4A90E2/FFFFFF?text=你的名字", Category = "動漫", ReleaseYear = 2016, Director = "新海誠", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 128 },
                new Movie { Title = "天氣之子", Description = "離家出走的少年帆高，在東京遇見了擁有讓天氣放晴能力的少女陽菜。兩人開始為人們提供「晴天服務」，但這份能力卻有著巨大的代價。", ImageUrl = "https://via.placeholder.com/300x450/50C878/FFFFFF?text=天氣之子", Category = "動漫", ReleaseYear = 2019, Director = "新海誠", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 95 },
                new Movie { Title = "鬼滅之刃劇場版 無限列車篇", Description = "炭治郎等人完成無限列車任務，與炎柱煉獄杏壽郎一起對抗下弦之壹。這是一場關乎無數人性命的激烈戰鬥。", ImageUrl = "https://via.placeholder.com/300x450/E74C3C/FFFFFF?text=鬼滅之刃", Category = "動漫", ReleaseYear = 2020, Director = "外崎春雄", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.7, TotalVotes = 256 },
                new Movie { Title = "鈴芽之旅", Description = "17歲的少女鈴芽，遇見了正在尋找「門」的青年。鈴芽追隨青年的腳步，來到山上一片廢墟之地，發現一扇古老的門。", ImageUrl = "https://via.placeholder.com/300x450/9B59B6/FFFFFF?text=鈴芽之旅", Category = "動漫", ReleaseYear = 2022, Director = "新海誠", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 187 },
                new Movie { Title = "進擊的巨人 最終季", Description = "人類與巨人的最終決戰即將展開。艾連的真實意圖逐漸浮現，一場關乎人類存亡的戰爭即將開始。", ImageUrl = "https://via.placeholder.com/300x450/34495E/FFFFFF?text=進擊的巨人", Category = "動漫", ReleaseYear = 2023, Director = "林祐一郎", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.8, TotalVotes = 342 },
                new Movie { Title = "赤狐", Description = "一隻神秘的赤狐出現在小鎮上，帶來了一連串不可思議的事件。", ImageUrl = "https://via.placeholder.com/300x450/DC143C/FFFFFF?text=赤狐", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 89 },
                new Movie { Title = "那個夏天", Description = "描述一個難忘的夏天，充滿了青春、友情和成長的故事。", ImageUrl = "https://via.placeholder.com/300x450/FFD700/FFFFFF?text=那個夏天", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.1, TotalVotes = 76 },
                new Movie { Title = "公主殿下，「拷問」的時間到了 第二季", Description = "公主殿下再次面臨各種有趣的拷問挑戰，充滿歡笑與冒險。", ImageUrl = "https://via.placeholder.com/300x450/FF69B4/FFFFFF?text=公主殿下", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.0, TotalVotes = 134 },
                new Movie { Title = "大江戶烈火殺手 - 鳳凰傳說", Description = "在江戶時代，一位神秘的殺手展開復仇之旅，尋找鳳凰的傳說。", ImageUrl = "https://via.placeholder.com/300x450/8B0000/FFFFFF?text=大江戶", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 112 },
                new Movie { Title = "神八小妹不可怕", Description = "神八小妹其實一點都不可怕，這是一個溫馨可愛的故事。", ImageUrl = "https://via.placeholder.com/300x450/9370DB/FFFFFF?text=神八小妹", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.9, TotalVotes = 67 },
                new Movie { Title = "相反的你和我", Description = "兩個性格完全相反的人，卻意外成為最好的朋友。", ImageUrl = "https://via.placeholder.com/300x450/20B2AA/FFFFFF?text=相反的你", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 98 },
                new Movie { Title = "勇者之渣", Description = "一個被稱為「渣」的勇者，卻擁有最純真的心靈。", ImageUrl = "https://via.placeholder.com/300x450/FF6347/FFFFFF?text=勇者之渣", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.1, TotalVotes = 145 },
                new Movie { Title = "TRIGUN STARGAZE", Description = "星際冒險的故事，探索未知的宇宙和命運。", ImageUrl = "https://via.placeholder.com/300x450/1E90FF/FFFFFF?text=TRIGUN", Category = "動漫", ReleaseYear = 2024, Director = "未知", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 203 },
                new Movie { Title = "海賊王：紅髮歌姬", Description = "路飛與夥伴們遇見了世界最受歡迎的歌手美音，展開一場音樂與冒險的旅程。", ImageUrl = "https://via.placeholder.com/300x450/FF4500/FFFFFF?text=海賊王", Category = "動漫", ReleaseYear = 2022, Director = "谷口悟朗", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 278 },
                new Movie { Title = "咒術迴戰 0", Description = "乙骨憂太進入咒術高專，學習控制體內強大的詛咒。", ImageUrl = "https://via.placeholder.com/300x450/2F4F4F/FFFFFF?text=咒術迴戰", Category = "動漫", ReleaseYear = 2021, Director = "朴性厚", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.7, TotalVotes = 312 },
                new Movie { Title = "名偵探柯南：萬聖節的新娘", Description = "柯南與安室透聯手，調查發生在萬聖節的連續爆炸事件。", ImageUrl = "https://via.placeholder.com/300x450/FF1493/FFFFFF?text=名偵探柯南", Category = "動漫", ReleaseYear = 2022, Director = "滿仲勸", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 189 },
                new Movie { Title = "龍貓", Description = "小月和小梅搬到鄉下，遇見了森林的守護者龍貓，展開一段奇幻的冒險。", ImageUrl = "https://via.placeholder.com/300x450/32CD32/FFFFFF?text=龍貓", Category = "動漫", ReleaseYear = 1988, Director = "宮崎駿", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.8, TotalVotes = 456 },
                new Movie { Title = "神隱少女", Description = "千尋誤入神靈世界，必須在湯屋工作以拯救變成豬的父母。", ImageUrl = "https://via.placeholder.com/300x450/FF69B4/FFFFFF?text=神隱少女", Category = "動漫", ReleaseYear = 2001, Director = "宮崎駿", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.9, TotalVotes = 523 },
                new Movie { Title = "霍爾的移動城堡", Description = "蘇菲被女巫變成老婦人，進入霍爾的移動城堡，展開一段奇幻旅程。", ImageUrl = "https://via.placeholder.com/300x450/FFD700/FFFFFF?text=移動城堡", Category = "動漫", ReleaseYear = 2004, Director = "宮崎駿", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.7, TotalVotes = 387 },
                new Movie { Title = "風之谷", Description = "在未來世界，娜烏西卡為了保護風之谷，與巨大的蟲族和人類展開對抗。", ImageUrl = "https://via.placeholder.com/300x450/00CED1/FFFFFF?text=風之谷", Category = "動漫", ReleaseYear = 1984, Director = "宮崎駿", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 298 },
                // 動作類
                new Movie { Title = "捍衛任務", Description = "退休殺手約翰·維克因為愛犬被殺，而展開一場復仇行動。他必須對抗俄羅斯黑幫，重新回到殺手的世界。", ImageUrl = "https://via.placeholder.com/300x450/2C3E50/FFFFFF?text=捍衛任務", Category = "動作", ReleaseYear = 2014, Director = "查德·史塔赫斯基", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 203 },
                new Movie { Title = "玩命關頭9", Description = "唐老大與他的團隊這次必須面對一個危險的陰謀，以及一個與唐老大過去有關的神秘殺手。", ImageUrl = "https://via.placeholder.com/300x450/8E44AD/FFFFFF?text=玩命關頭", Category = "動作", ReleaseYear = 2021, Director = "林詣彬", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.8, TotalVotes = 156 },
                new Movie { Title = "黑寡婦", Description = "娜塔莎·羅曼諾夫必須面對自己的過去，並對抗一個與她過去有關的危險陰謀。", ImageUrl = "https://via.placeholder.com/300x450/1ABC9C/FFFFFF?text=黑寡婦", Category = "動作", ReleaseYear = 2021, Director = "凱特·蕭蘭", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.1, TotalVotes = 234 },
                new Movie { Title = "007：生死交戰", Description = "詹姆斯·龐德退休後，被中央情報局的朋友費利克斯·萊特請求協助，拯救一名被綁架的科學家。", ImageUrl = "https://via.placeholder.com/300x450/27AE60/FFFFFF?text=007", Category = "動作", ReleaseYear = 2021, Director = "凱瑞·福永", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.0, TotalVotes = 198 },
                new Movie { Title = "尚氣與十環傳奇", Description = "尚氣必須面對他以為已經拋下的過去，並對抗十環組織的領袖，也就是他的父親。", ImageUrl = "https://via.placeholder.com/300x450/E74C3C/FFFFFF?text=尚氣", Category = "動作", ReleaseYear = 2021, Director = "德斯汀·丹尼爾·克雷頓", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.1, TotalVotes = 278 },
                new Movie { Title = "蝙蝠俠", Description = "布魯斯·韋恩化身為蝙蝠俠，在高譚市追捕連環殺手謎語人，揭露城市深層的腐敗。", ImageUrl = "https://via.placeholder.com/300x450/34495E/FFFFFF?text=蝙蝠俠", Category = "動作", ReleaseYear = 2022, Director = "麥特·李維斯", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 334 },
                new Movie { Title = "捍衛任務2：殺神回歸", Description = "約翰·維克被迫履行一個血誓，前往羅馬對抗世界上最危險的殺手。", ImageUrl = "https://via.placeholder.com/300x450/2C3E50/FFFFFF?text=捍衛任務2", Category = "動作", ReleaseYear = 2017, Director = "查德·史塔赫斯基", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 245 },
                new Movie { Title = "捍衛任務3：全面開戰", Description = "約翰·維克因為違反規則而被逐出殺手組織，必須對抗全世界的殺手。", ImageUrl = "https://via.placeholder.com/300x450/2C3E50/FFFFFF?text=捍衛任務3", Category = "動作", ReleaseYear = 2019, Director = "查德·史塔赫斯基", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 267 },
                new Movie { Title = "不可能的任務：全面瓦解", Description = "伊森·韓特與他的團隊必須阻止一場核災難，同時對抗一個神秘的組織。", ImageUrl = "https://via.placeholder.com/300x450/4169E1/FFFFFF?text=不可能的任務", Category = "動作", ReleaseYear = 2018, Director = "克里斯多福·麥奎里", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 312 },
                new Movie { Title = "瘋狂麥斯：憤怒道", Description = "在後末日世界，麥斯與芙莉歐莎聯手，對抗暴君不死老喬。", ImageUrl = "https://via.placeholder.com/300x450/FF8C00/FFFFFF?text=瘋狂麥斯", Category = "動作", ReleaseYear = 2015, Director = "喬治·米勒", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 389 },
                // 科幻類
                new Movie { Title = "復仇者聯盟：終局之戰", Description = "在無限之戰後，復仇者們必須集結起來，進行最後的戰鬥，拯救被薩諾斯消滅的一半宇宙生命。", ImageUrl = "https://via.placeholder.com/300x450/E67E22/FFFFFF?text=復仇者聯盟", Category = "科幻", ReleaseYear = 2019, Director = "羅素兄弟", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 512 },
                new Movie { Title = "蜘蛛人：無家日", Description = "彼得·帕克的身份被揭露後，他尋求奇異博士的幫助，卻意外打開多元宇宙，引來其他世界的蜘蛛人和反派。", ImageUrl = "https://via.placeholder.com/300x450/C0392B/FFFFFF?text=蜘蛛人", Category = "科幻", ReleaseYear = 2021, Director = "強·華茲", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 289 },
                new Movie { Title = "沙丘", Description = "保羅·亞崔迪與家人遷移到沙漠星球阿拉基斯，這裡是宇宙中最珍貴物質「香料」的唯一產地。", ImageUrl = "https://via.placeholder.com/300x450/D35400/FFFFFF?text=沙丘", Category = "科幻", ReleaseYear = 2021, Director = "丹尼·維勒納夫", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 312 },
                new Movie { Title = "永恆族", Description = "一群不朽的外星人在地球上秘密生活了數千年，保護人類免受變異族的侵害。", ImageUrl = "https://via.placeholder.com/300x450/2980B9/FFFFFF?text=永恆族", Category = "科幻", ReleaseYear = 2021, Director = "趙婷", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.9, TotalVotes = 167 },
                new Movie { Title = "奇異博士2：失控多重宇宙", Description = "奇異博士開啟了多元宇宙的大門，卻發現了危險的替代現實，以及一個新的神秘敵人。", ImageUrl = "https://via.placeholder.com/300x450/9B59B6/FFFFFF?text=奇異博士", Category = "科幻", ReleaseYear = 2022, Director = "山姆·雷米", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.0, TotalVotes = 201 },
                new Movie { Title = "星際效應", Description = "一群探險家穿越蟲洞，尋找適合人類居住的新星球。", ImageUrl = "https://via.placeholder.com/300x450/000080/FFFFFF?text=星際效應", Category = "科幻", ReleaseYear = 2014, Director = "克里斯多福·諾蘭", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.8, TotalVotes = 445 },
                new Movie { Title = "全面啟動", Description = "一名專業的夢境盜賊，必須在別人的潛意識中植入一個想法。", ImageUrl = "https://via.placeholder.com/300x450/191970/FFFFFF?text=全面啟動", Category = "科幻", ReleaseYear = 2010, Director = "克里斯多福·諾蘭", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.7, TotalVotes = 398 },
                new Movie { Title = "銀翼殺手2049", Description = "年輕的銀翼殺手K發現一個可能動搖社會的秘密，開始尋找失蹤的瑞克·戴克。", ImageUrl = "https://via.placeholder.com/300x450/2F4F4F/FFFFFF?text=銀翼殺手", Category = "科幻", ReleaseYear = 2017, Director = "丹尼·維勒納夫", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 267 },
                new Movie { Title = "異形：聖約", Description = "殖民船聖約號的船員發現一個看似天堂的星球，但實際上卻是地獄。", ImageUrl = "https://via.placeholder.com/300x450/000000/FFFFFF?text=異形", Category = "科幻", ReleaseYear = 2017, Director = "雷利·史考特", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.8, TotalVotes = 189 },
                new Movie { Title = "變形金剛：最終騎士", Description = "人類與變形金剛的戰爭進入最後階段，地球的命運懸於一線。", ImageUrl = "https://via.placeholder.com/300x450/FFD700/FFFFFF?text=變形金剛", Category = "科幻", ReleaseYear = 2017, Director = "麥可·貝", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.5, TotalVotes = 145 },
                // 劇情類
                new Movie { Title = "寄生上流", Description = "住在半地下室的基宇一家，透過偽造文憑讓兒子成為有錢人家的家教，進而讓全家人寄生到上流社會家庭中。", ImageUrl = "https://via.placeholder.com/300x450/16A085/FFFFFF?text=寄生上流", Category = "劇情", ReleaseYear = 2019, Director = "奉俊昊", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.7, TotalVotes = 428 },
                new Movie { Title = "小丑", Description = "亞瑟·佛萊克是一位生活陷入困境的喜劇演員，他逐漸走向瘋狂，最終成為高譚市最危險的罪犯「小丑」。", ImageUrl = "https://via.placeholder.com/300x450/F39C12/FFFFFF?text=小丑", Category = "劇情", ReleaseYear = 2019, Director = "陶德·菲利普斯", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 367 },
                new Movie { Title = "1917", Description = "兩名年輕的英國士兵必須穿越敵方領土，傳遞一個可能拯救1600名同袍生命的訊息。", ImageUrl = "https://via.placeholder.com/300x450/8B4513/FFFFFF?text=1917", Category = "劇情", ReleaseYear = 2019, Director = "山姆·曼德斯", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 298 },
                new Movie { Title = "敦克爾克大行動", Description = "二戰期間，數十萬盟軍士兵被困在敦克爾克海灘，等待救援。", ImageUrl = "https://via.placeholder.com/300x450/4682B4/FFFFFF?text=敦克爾克", Category = "劇情", ReleaseYear = 2017, Director = "克里斯多福·諾蘭", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 334 },
                new Movie { Title = "羅馬", Description = "1970年代的墨西哥城，一個中產階級家庭的保姆克萊奧，在動盪的時代中尋找自己的位置。", ImageUrl = "https://via.placeholder.com/300x450/696969/FFFFFF?text=羅馬", Category = "劇情", ReleaseYear = 2018, Director = "艾方索·柯朗", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 256 },
                new Movie { Title = "幸福綠皮書", Description = "1960年代，一位義大利裔美國保鑣受雇為非裔鋼琴家開車，展開一段跨越種族和階級的友誼。", ImageUrl = "https://via.placeholder.com/300x450/228B22/FFFFFF?text=幸福綠皮書", Category = "劇情", ReleaseYear = 2018, Director = "彼得·法拉利", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 289 },
                new Movie { Title = "波希米亞狂想曲", Description = "描述皇后樂團主唱佛萊迪·墨裘瑞的傳奇人生，從樂團成立到1985年Live Aid演唱會。", ImageUrl = "https://via.placeholder.com/300x450/FF1493/FFFFFF?text=波希米亞", Category = "劇情", ReleaseYear = 2018, Director = "布萊恩·辛格", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 412 },
                new Movie { Title = "一個巨星的誕生", Description = "一位資深音樂家發現並愛上一位年輕歌手，幫助她實現夢想，但自己的事業卻開始走下坡。", ImageUrl = "https://via.placeholder.com/300x450/FF69B4/FFFFFF?text=巨星誕生", Category = "劇情", ReleaseYear = 2018, Director = "布萊德利·庫柏", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 278 },
                new Movie { Title = "黑豹", Description = "特查拉回到瓦干達繼承王位，但必須面對一個強大的敵人，威脅著國家的未來。", ImageUrl = "https://via.placeholder.com/300x450/000000/FFFFFF?text=黑豹", Category = "劇情", ReleaseYear = 2018, Director = "萊恩·庫格勒", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 356 },
                // 喜劇類
                new Movie { Title = "脫稿玩家", Description = "銀行職員蓋伊發現自己其實是開放世界電玩遊戲中的 NPC，他決定成為英雄，改寫自己的故事。", ImageUrl = "https://via.placeholder.com/300x450/F1C40F/FFFFFF?text=脫稿玩家", Category = "喜劇", ReleaseYear = 2021, Director = "薛恩·李維", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 245 },
                new Movie { Title = "媽的多重宇宙", Description = "一位華裔美國洗衣店老闆娘發現自己能夠進入多重宇宙，必須利用這個能力拯救世界。", ImageUrl = "https://via.placeholder.com/300x450/E91E63/FFFFFF?text=多重宇宙", Category = "喜劇", ReleaseYear = 2022, Director = "關家永、丹尼爾·舒奈特", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 456 },
                new Movie { Title = "死侍2", Description = "死侍組建X特攻隊，保護一個年輕變種人免受時間旅行的變種人追殺。", ImageUrl = "https://via.placeholder.com/300x450/FF0000/FFFFFF?text=死侍", Category = "喜劇", ReleaseYear = 2018, Director = "大衛·雷奇", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 312 },
                new Movie { Title = "瘋狂亞洲富豪", Description = "一位紐約大學教授與男友回到新加坡參加婚禮，發現男友的家族是當地最富有的家庭之一。", ImageUrl = "https://via.placeholder.com/300x450/FFD700/FFFFFF?text=瘋狂亞洲", Category = "喜劇", ReleaseYear = 2018, Director = "朱浩偉", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.1, TotalVotes = 234 },
                new Movie { Title = "遊戲夜殺必死", Description = "一群朋友參加一場謀殺解謎遊戲夜，卻發現真正的謀殺案正在發生。", ImageUrl = "https://via.placeholder.com/300x450/FF4500/FFFFFF?text=遊戲夜", Category = "喜劇", ReleaseYear = 2018, Director = "約翰·法蘭西斯·達利", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.0, TotalVotes = 189 },
                new Movie { Title = "野蠻遊戲：瘋狂叢林", Description = "四名高中生被吸入電玩遊戲中，必須完成遊戲才能回到現實世界。", ImageUrl = "https://via.placeholder.com/300x450/228B22/FFFFFF?text=野蠻遊戲", Category = "喜劇", ReleaseYear = 2017, Director = "傑克·卡斯丹", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 267 },
                new Movie { Title = "樂來樂愛你", Description = "一位爵士鋼琴家與一位有抱負的女演員在洛杉磯相遇，墜入愛河，但事業的壓力威脅著他們的關係。", ImageUrl = "https://via.placeholder.com/300x450/FF1493/FFFFFF?text=樂來樂愛你", Category = "喜劇", ReleaseYear = 2016, Director = "達米恩·查澤雷", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 378 },
                new Movie { Title = "惡鄰纏身2", Description = "麥克和凱莉與新生兒搬進新社區，卻發現隔壁住著一個大學兄弟會。", ImageUrl = "https://via.placeholder.com/300x450/FF69B4/FFFFFF?text=惡鄰纏身", Category = "喜劇", ReleaseYear = 2016, Director = "尼可拉斯·史托勒", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.7, TotalVotes = 145 },
                new Movie { Title = "單身啪啪啪", Description = "一位年輕女子在經歷分手後，決定享受單身生活，探索各種可能性。", ImageUrl = "https://via.placeholder.com/300x450/FFB6C1/FFFFFF?text=單身啪啪啪", Category = "喜劇", ReleaseYear = 2016, Director = "克里斯汀·迪特", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.9, TotalVotes = 178 },
                new Movie { Title = "魔鬼剋星", Description = "一群超自然現象研究員組成的團隊，對抗紐約市的超自然威脅。", ImageUrl = "https://via.placeholder.com/300x450/8B008B/FFFFFF?text=魔鬼剋星", Category = "喜劇", ReleaseYear = 2016, Director = "保羅·費格", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.8, TotalVotes = 201 },
                // 動作冒險類（參考 MyVideo 分類）
                new Movie { Title = "印第安納瓊斯：命運輪盤", Description = "印第安納·瓊斯展開最後一次冒險，尋找傳說中的命運輪盤。", ImageUrl = "https://via.placeholder.com/300x450/CD853F/FFFFFF?text=印第安納", Category = "動作冒險", ReleaseYear = 2023, Director = "詹姆斯·曼高德", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.1, TotalVotes = 223 },
                new Movie { Title = "奪寶奇兵：水晶骷髏王國", Description = "印第安納·瓊斯與蘇聯特工和超自然力量對抗，尋找水晶骷髏。", ImageUrl = "https://via.placeholder.com/300x450/D2691E/FFFFFF?text=奪寶奇兵", Category = "動作冒險", ReleaseYear = 2008, Director = "史蒂芬·史匹柏", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.9, TotalVotes = 267 },
                new Movie { Title = "古墓奇兵", Description = "蘿拉·卡芙特前往父親最後一次探險的地點，尋找一個古老的遺跡。", ImageUrl = "https://via.placeholder.com/300x450/8B4513/FFFFFF?text=古墓奇兵", Category = "動作冒險", ReleaseYear = 2018, Director = "羅爾·烏索", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 3.8, TotalVotes = 189 },
                new Movie { Title = "國家寶藏", Description = "一位歷史學家必須解開一個古老的謎題，找到隱藏的寶藏。", ImageUrl = "https://via.placeholder.com/300x450/FFD700/FFFFFF?text=國家寶藏", Category = "動作冒險", ReleaseYear = 2004, Director = "強·托特陶", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.0, TotalVotes = 312 },
                new Movie { Title = "神鬼傳奇", Description = "一位探險家意外喚醒了一個古老的木乃伊，必須阻止他毀滅世界。", ImageUrl = "https://via.placeholder.com/300x450/8B7355/FFFFFF?text=神鬼傳奇", Category = "動作冒險", ReleaseYear = 1999, Director = "史蒂芬·桑莫斯", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 445 },
                // 奇幻狂想類（參考 MyVideo 分類）
                new Movie { Title = "哈利波特：死神的聖物", Description = "哈利、榮恩和妙麗展開尋找並摧毀分靈體的危險任務，對抗佛地魔。", ImageUrl = "https://via.placeholder.com/300x450/4B0082/FFFFFF?text=哈利波特", Category = "奇幻狂想", ReleaseYear = 2011, Director = "大衛·葉茨", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 523 },
                new Movie { Title = "魔戒：王者再臨", Description = "佛羅多和山姆繼續前往末日火山，摧毀魔戒，而其他人則在剛鐸對抗索倫的軍隊。", ImageUrl = "https://via.placeholder.com/300x450/8B4513/FFFFFF?text=魔戒", Category = "奇幻狂想", ReleaseYear = 2003, Director = "彼得·傑克森", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.8, TotalVotes = 612 },
                new Movie { Title = "納尼亞傳奇：獅子、女巫、魔衣櫥", Description = "四個孩子進入納尼亞王國，幫助獅子亞斯藍對抗白女巫。", ImageUrl = "https://via.placeholder.com/300x450/FFD700/FFFFFF?text=納尼亞", Category = "奇幻狂想", ReleaseYear = 2005, Director = "安德魯·亞當森", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.3, TotalVotes = 356 },
                new Movie { Title = "怪獸與牠們的產地", Description = "1926年，紐特·斯卡曼德抵達紐約，發現魔法世界面臨暴露的危險。", ImageUrl = "https://via.placeholder.com/300x450/2F4F4F/FFFFFF?text=怪獸", Category = "奇幻狂想", ReleaseYear = 2016, Director = "大衛·葉茨", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 389 },
                new Movie { Title = "美女與野獸", Description = "一位年輕女子為了拯救父親，自願成為野獸的囚犯，卻發現他其實是一位被詛咒的王子。", ImageUrl = "https://via.placeholder.com/300x450/FF69B4/FFFFFF?text=美女野獸", Category = "奇幻狂想", ReleaseYear = 2017, Director = "比爾·康頓", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.2, TotalVotes = 312 },
                // 懸疑推理類（參考 MyVideo 分類）
                new Movie { Title = "控制", Description = "一位失蹤的妻子引發了一連串的謎團，她的丈夫必須找出真相。", ImageUrl = "https://via.placeholder.com/300x450/2F4F4F/FFFFFF?text=控制", Category = "懸疑推理", ReleaseYear = 2014, Director = "大衛·芬奇", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.7, TotalVotes = 445 },
                new Movie { Title = "記憶拼圖", Description = "一位患有短期記憶喪失的男子，試圖找出殺害妻子的兇手。", ImageUrl = "https://via.placeholder.com/300x450/000000/FFFFFF?text=記憶拼圖", Category = "懸疑推理", ReleaseYear = 2000, Director = "克里斯多福·諾蘭", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 398 },
                new Movie { Title = "隔離島", Description = "一位美國法警前往隔離島的精神病院調查一名失蹤的病人。", ImageUrl = "https://via.placeholder.com/300x450/4682B4/FFFFFF?text=隔離島", Category = "懸疑推理", ReleaseYear = 2010, Director = "馬丁·史柯西斯", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.4, TotalVotes = 334 },
                new Movie { Title = "消失的愛人", Description = "一位丈夫成為妻子失蹤案的主要嫌疑人，但真相遠比表面複雜。", ImageUrl = "https://via.placeholder.com/300x450/696969/FFFFFF?text=消失的愛人", Category = "懸疑推理", ReleaseYear = 2014, Director = "大衛·芬奇", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.5, TotalVotes = 412 },
                new Movie { Title = "佈局", Description = "一位成功的企業家被指控謀殺，必須在審判前找出真相。", ImageUrl = "https://via.placeholder.com/300x450/2F4F4F/FFFFFF?text=佈局", Category = "懸疑推理", ReleaseYear = 2017, Director = "奧里奧爾·保羅", CreatedDate = DateTime.Now, UpdatedDate = DateTime.Now, AverageRating = 4.6, TotalVotes = 367 }
            };

            // 過濾掉已存在的電影（不區分大小寫比較標題）
            var newMovies = allMovies
                .Where(m => !existingTitles.Contains(m.Title.ToLowerInvariant()))
                .ToList();

            // 如果沒有可新增的電影，返回訊息
            if (newMovies.Count == 0)
            {
                TempData["Message"] = "所有電影資料都已存在於資料庫中，無法新增更多資料。";
                return RedirectToAction("Index");
            }

            // 隨機選取最多 20 筆不重複的電影
            var random = new Random();
            var selectedMovies = newMovies
                .OrderBy(x => random.Next())
                .Take(20)
                .ToList();

            // 為每部電影設定當前時間
            var now = DateTime.Now;
            foreach (var movie in selectedMovies)
            {
                movie.CreatedDate = now;
                movie.UpdatedDate = now;
            }

            // 批量插入電影資料到資料庫
            if (selectedMovies.Any())
            {
                _mongoDBService.Movies.InsertMany(selectedMovies);
                TempData["Message"] = $"成功隨機新增 {selectedMovies.Count} 筆不重複的電影資料！";
            }
            else
            {
                TempData["Message"] = "沒有可新增的電影資料。";
            }

            // 重定向到電影列表頁面
            return RedirectToAction("Index");
        }
    }
}
