using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieReviewSite.Models
{
    /// <summary>
    /// 電影資料模型
    /// 對應 MongoDB 資料庫中的 Movies 集合
    /// </summary>
    [BsonIgnoreExtraElements] // 忽略資料庫中存在但模型中未定義的額外欄位，避免反序列化錯誤
    public class Movie
    {
        /// <summary>
        /// 電影唯一識別碼（MongoDB ObjectId）
        /// </summary>
        [BsonId] // 標記為主鍵
        [BsonRepresentation(BsonType.ObjectId)] // 指定為 ObjectId 類型
        public string? Id { get; set; }

        /// <summary>
        /// 電影標題
        /// 對應 MongoDB 欄位：title
        /// </summary>
        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 電影劇情簡介
        /// 對應 MongoDB 欄位：description
        /// </summary>
        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 電影海報圖片網址
        /// 對應 MongoDB 欄位：imageUrl
        /// </summary>
        [BsonElement("imageUrl")]
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// 電影分類（例如：動作、劇情、喜劇、科幻等）
        /// 對應 MongoDB 欄位：category
        /// </summary>
        [BsonElement("category")]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// 電影上映年度
        /// 對應 MongoDB 欄位：year
        /// </summary>
        [BsonElement("year")]
        public int ReleaseYear { get; set; }

        /// <summary>
        /// 電影上映日期（可選）
        /// 對應 MongoDB 欄位：releaseDate
        /// </summary>
        [BsonElement("releaseDate")]
        [BsonIgnoreIfNull] // 如果值為 null，則不序列化此欄位
        public DateTime? ReleaseDate { get; set; }

        /// <summary>
        /// 導演姓名
        /// 對應 MongoDB 欄位：director
        /// </summary>
        [BsonElement("director")]
        public string Director { get; set; } = string.Empty;

        /// <summary>
        /// 資料建立時間
        /// 對應 MongoDB 欄位：createdDate
        /// </summary>
        [BsonElement("createdDate")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// 資料最後更新時間
        /// 對應 MongoDB 欄位：updatedDate
        /// </summary>
        [BsonElement("updatedDate")]
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// 平均評分（1-5 星的平均值）
        /// 對應 MongoDB 欄位：averageRating
        /// </summary>
        [BsonElement("averageRating")]
        public double AverageRating { get; set; } = 0;

        /// <summary>
        /// 總投票數（評論總數）
        /// 對應 MongoDB 欄位：totalVotes
        /// </summary>
        [BsonElement("totalVotes")]
        public int TotalVotes { get; set; } = 0;
    }
}
