namespace MovieReviewSite.ViewModels
{
    /// <summary>
    /// 電影詳情視圖模型
    /// 用於在電影詳情頁面顯示電影資訊和相關評論
    /// </summary>
    public class MovieViewModel
    {
        /// <summary>
        /// 電影唯一識別碼
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// 電影標題
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 電影劇情簡介
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 電影海報圖片網址
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// 電影分類
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// 電影上映年度
        /// </summary>
        public int ReleaseYear { get; set; }

        /// <summary>
        /// 導演姓名
        /// </summary>
        public string Director { get; set; } = string.Empty;

        /// <summary>
        /// 平均評分
        /// </summary>
        public double AverageRating { get; set; }

        /// <summary>
        /// 總投票數
        /// </summary>
        public int TotalVotes { get; set; }

        /// <summary>
        /// 該電影的所有評論列表
        /// </summary>
        public List<ReviewViewModel> Reviews { get; set; } = new List<ReviewViewModel>();
    }

    /// <summary>
    /// 評論視圖模型
    /// 用於在視圖中顯示評論資訊
    /// </summary>
    public class ReviewViewModel
    {
        /// <summary>
        /// 評論唯一識別碼
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// 評論者名稱
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 評分（1-5 星）
        /// </summary>
        public int Rating { get; set; }

        /// <summary>
        /// 評論內容
        /// </summary>
        public string Comment { get; set; } = string.Empty;

        /// <summary>
        /// 評論建立時間
        /// </summary>
        public DateTime CreatedDate { get; set; }
    }
}
