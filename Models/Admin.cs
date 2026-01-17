using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieReviewSite.Models
{
    /// <summary>
    /// 管理員帳號資料模型
    /// 對應 MongoDB 資料庫中的 Admins 集合
    /// </summary>
    [BsonIgnoreExtraElements] // 忽略資料庫中存在但模型中未定義的額外欄位
    public class Admin
    {
        /// <summary>
        /// 管理員唯一識別碼（MongoDB ObjectId）
        /// </summary>
        [BsonId] // 標記為主鍵
        [BsonRepresentation(BsonType.ObjectId)] // 指定為 ObjectId 類型
        public string? Id { get; set; }

        /// <summary>
        /// 管理員登入帳號
        /// 對應 MongoDB 欄位：username
        /// </summary>
        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 管理員密碼雜湊值（使用 BCrypt 加密）
        /// 對應 MongoDB 欄位：passwordHash
        /// 注意：密碼不會以明文儲存，而是儲存加密後的雜湊值
        /// </summary>
        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// 帳號建立時間
        /// 對應 MongoDB 欄位：createdDate
        /// </summary>
        [BsonElement("createdDate")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
