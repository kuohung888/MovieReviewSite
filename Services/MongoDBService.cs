using MongoDB.Driver;
using MovieReviewSite.Models;
using Microsoft.Extensions.Configuration;

namespace MovieReviewSite.Services
{
    /// <summary>
    /// MongoDB 資料庫服務類別
    /// 負責處理所有與 MongoDB 資料庫的連接和操作
    /// </summary>
    public class MongoDBService
    {
        /// <summary>
        /// MongoDB 資料庫實例
        /// </summary>
        private readonly IMongoDatabase _database;

        /// <summary>
        /// 建構函式：初始化 MongoDB 連接
        /// </summary>
        /// <param name="configuration">應用程式配置物件，用於讀取連接字串和資料庫名稱</param>
        public MongoDBService(IConfiguration configuration)
        {
            // 從 appsettings.json 讀取 MongoDB 連接字串
            var connectionString = configuration["MongoDB:ConnectionString"];
            // 從 appsettings.json 讀取資料庫名稱
            var databaseName = configuration["MongoDB:DatabaseName"];

            // 建立 MongoDB 客戶端連接
            var client = new MongoClient(connectionString);
            // 取得指定的資料庫實例
            _database = client.GetDatabase(databaseName);

            // 初始化預設管理員帳號（如果不存在）
            InitializeDefaultAdmin();
        }

        /// <summary>
        /// 取得 Movies 集合的操作介面
        /// 用於對電影資料進行 CRUD 操作
        /// </summary>
        public IMongoCollection<Movie> Movies => _database.GetCollection<Movie>("Movies");

        /// <summary>
        /// 取得 Reviews 集合的操作介面
        /// 用於對評論資料進行 CRUD 操作
        /// </summary>
        public IMongoCollection<Review> Reviews => _database.GetCollection<Review>("Reviews");

        /// <summary>
        /// 取得 Admins 集合的操作介面
        /// 用於對管理員帳號資料進行 CRUD 操作
        /// </summary>
        public IMongoCollection<Admin> Admins => _database.GetCollection<Admin>("Admins");

        /// <summary>
        /// 初始化預設管理員帳號
        /// 如果資料庫中不存在 "admin" 帳號，則自動建立一個預設帳號
        /// 預設帳號：admin / admin123
        /// </summary>
        private void InitializeDefaultAdmin()
        {
            // 取得 Admins 集合
            var adminCollection = Admins;
            // 檢查是否已存在 "admin" 帳號
            var adminExists = adminCollection.Find(a => a.Username == "admin").Any();

            // 如果不存在，則建立預設管理員帳號
            if (!adminExists)
            {
                var defaultAdmin = new Admin
                {
                    Username = "admin", // 預設帳號名稱
                    // 使用 BCrypt 演算法對密碼進行雜湊加密
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
                };
                // 將預設管理員插入資料庫
                adminCollection.InsertOne(defaultAdmin);
            }
        }
    }
}
