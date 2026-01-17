using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieReviewSite.Models
{
    /// <summary>
    /// 電影評論資料模型
    /// 對應 MongoDB 資料庫中的 Reviews 集合
    /// </summary>
    [BsonIgnoreExtraElements] // 忽略資料庫中存在但模型中未定義的額外欄位
    public class Review
    {
        /// <summary>
        /// 評論唯一識別碼（MongoDB ObjectId）
        /// </summary>
        [BsonId] // 標記為主鍵
        [BsonRepresentation(BsonType.ObjectId)] // 指定為 ObjectId 類型
        public string? Id { get; set; }

        /// <summary>
        /// 所評論的電影 ID（外鍵，關聯到 Movie 集合）
        /// 對應 MongoDB 欄位：movieId
        /// </summary>
        [BsonElement("movieId")]
        public string MovieId { get; set; } = string.Empty;

        /// <summary>
        /// 評論者名稱
        /// 對應 MongoDB 欄位：userName
        /// </summary>
        [BsonElement("userName")]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 評分（1-5 星）
        /// 對應 MongoDB 欄位：rating
        /// </summary>
        [BsonElement("rating")]
        public int Rating { get; set; }

        /// <summary>
        /// 評論內容（留言文字）
        /// 對應 MongoDB 欄位：comment
        /// </summary>
        [BsonElement("comment")]
        public string Comment { get; set; } = string.Empty;

        /// <summary>
        /// 評論建立時間
        /// 對應 MongoDB 欄位：createdDate
        /// </summary>
        [BsonElement("createdDate")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
