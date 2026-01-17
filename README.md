# 電影評論網站

這是一個使用 ASP.NET Core MVC (C#) 開發的電影評論網站，使用 MongoDB 作為資料庫。

## 功能特色

- ✅ 管理員登入系統
- ✅ 電影管理（新增、編輯、刪除）
- ✅ 電影分類與年度篩選
- ✅ 前台電影列表顯示
- ✅ 電影詳情頁面
- ✅ 星等評分系統（1-5星）
- ✅ 評論與留言功能
- ✅ 年度票選排行
- ✅ 響應式設計
- ✅ jQuery 動畫特效

## 系統需求

- .NET 6.0 SDK 或更高版本
- Visual Studio 2022
- MongoDB（本地或遠端）

## 安裝步驟

### 1. 安裝 MongoDB

如果尚未安裝 MongoDB，請從 [MongoDB 官網](https://www.mongodb.com/try/download/community) 下載並安裝。

啟動 MongoDB 服務：
```bash
# Windows
net start MongoDB
```

### 2. 設定資料庫連接

編輯 `appsettings.json` 檔案，確認 MongoDB 連接字串：

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "MovieReviewDB"
  }
}
```

### 3. 開啟專案

1. 使用 Visual Studio 2022 開啟 `MovieReviewSite.csproj`
2. 還原 NuGet 套件（Visual Studio 會自動處理）
3. 按 F5 執行專案

## 預設管理員帳號

- **帳號**: admin
- **密碼**: admin123

## 專案結構

```
demosite-1/
├── Controllers/          # 控制器
│   ├── AccountController.cs    # 登入管理
│   ├── HomeController.cs       # 前台功能
│   └── MovieController.cs      # 電影管理
├── Models/              # 資料模型
│   ├── Movie.cs
│   ├── Review.cs
│   └── Admin.cs
├── Services/            # 服務層
│   └── MongoDBService.cs
├── Views/               # 視圖
│   ├── Home/           # 前台頁面
│   ├── Movie/          # 管理後台
│   └── Account/        # 登入頁面
├── wwwroot/            # 靜態資源
│   ├── css/
│   └── js/
└── Program.cs          # 應用程式入口
```

## 使用說明

### 管理員功能

1. 點選「管理員登入」進入登入頁面
2. 使用預設帳號密碼登入
3. 進入「電影管理」可以：
   - 新增電影（需填寫電影名稱、簡介、圖片網址、分類、年度等）
   - 編輯現有電影
   - 刪除電影
   - 依分類或年度篩選電影

### 前台功能

1. **首頁**：瀏覽所有電影，可依分類或年度篩選
2. **電影詳情**：查看電影完整資訊並發表評論
3. **年度票選排行**：查看評分最高的電影排行

### 圖片使用

- 電影圖片使用網址方式儲存
- 支援外部圖片 URL
- 圖片會自動統一尺寸顯示
- 如果圖片載入失敗，會顯示預設佔位圖

## 技術架構

- **後端**: ASP.NET Core 6.0 MVC
- **資料庫**: MongoDB
- **前端**: Bootstrap 5.3, jQuery 3.7
- **認證**: Cookie Authentication
- **密碼加密**: BCrypt

## 注意事項

- 首次執行時會自動建立預設管理員帳號
- 確保 MongoDB 服務正在運行
- 圖片網址必須是完整的 HTTP/HTTPS URL

## 授權

此專案僅供學習使用。
