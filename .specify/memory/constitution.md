# eCommerce MVP Constitution

## Core Principles

### I. 使用者優先 (User-First)
所有功能開發必須從使用者需求出發，優先實現核心購物流程（瀏覽商品 → 加入購物車 → 結帳 → 訂單管理）。UI/UX 必須簡潔直觀，文案使用繁體中文，符合台灣使用者習慣。任何新功能需先驗證是否為 MVP 必要功能。

### II. MVC 架構分層 (MVC Separation of Concerns)
嚴格遵循 ASP.NET Core MVC 三層架構：
- **Controller**: 負責路由與請求處理，不包含商業邏輯
- **Service Layer**: 封裝商業邏輯，可獨立測試
- **Repository Pattern**: 使用 EF Core 進行資料存取，抽象化資料庫操作
- **View**: Razor 視圖僅負責呈現，避免複雜邏輯

### III. 測試先行 (Test-First - NON-NEGOTIABLE)
採用 TDD 流程，所有商業邏輯必須先撰寫測試：
1. 撰寫 xUnit 測試案例 → 使用者/團隊審核 → 測試失敗（Red）
2. 實作最小可行代碼使測試通過（Green）
3. 重構優化（Refactor）

**必測項目**:
- Service Layer 單元測試（商業邏輯覆蓋率 ≥ 80%）
- Controller 整合測試（關鍵流程：購物車、結帳、訂單）
- Repository 資料存取測試（使用 InMemory Database）

### IV. 安全與身份驗證 (Security & Identity)
所有使用者操作必須通過 ASP.NET Core Identity 進行身份驗證與授權：
- 使用 `[Authorize]` 屬性保護需登入的端點
- 密碼必須符合強度要求（Identity 預設策略）
- 敏感資料（如信用卡資訊）禁止明文儲存
- 使用 HTTPS（開發環境可用自簽憑證）
- 防範 CSRF 攻擊（Razor 自動生成 AntiForgeryToken）

## V. 資料完整性與交易 (Data Integrity)
涉及庫存或訂單狀態變更的操作必須在同一交易內完成：
- 結帳流程：訂單建立 + 庫存扣減 + 購物車清空必須為單一交易
- 交易失敗需 Rollback 並記錄 Error log
- 庫存扣減需避免競態/超賣：
- 使用 EF Core 樂觀併發（RowVersion）或 DB 原子更新（Stock >= qty 才扣減）
- 若扣減失敗，回報「庫存不足」並中止下單

### VI. 簡潔優先 (Simplicity & YAGNI)
MVP 階段避免過度設計：
- 不引入微服務架構，單體應用優先
- 不使用複雜的 CQRS 或 Event Sourcing
- 暫不實作複雜的促銷規則引擎（折扣可用簡單百分比/固定金額）
- 優先使用 Bootstrap 5 現成組件，避免自製 CSS 框架

## VII. 可觀測性 (Observability)
所有關鍵操作必須記錄日誌（使用 ASP.NET Core 內建 ILogger）：
- Info：訂單建立、庫存扣減、後台商品/分類 CRUD
- Warning：庫存不足、無效數量/價格、訂單狀態非法轉移
- Error：交易失敗、資料存取異常
- 日誌需包含 CorrelationId 以利追蹤

## Technical Constraints

### 技術棧
- **框架**: ASP.NET Core 8.0 MVC
- **ORM**: Entity Framework Core 8.0
- **資料庫**: SQL Server 2019+（開發環境可用 LocalDB）
- **身份驗證**: ASP.NET Core Identity
- **前端**: Razor Views + Bootstrap 5.3+ (CDN 或 libman)
- **測試框架**: xUnit + Moq + FluentAssertions
- **版本控制**: Git (GitHub)

### 命名與程式風格
- 遵循 C#/.NET 官方命名慣例與專案 .editorconfig
- 不允許在 Controller/View 放置商業邏輯

### 專案分層結構
- 採用多專案分層（Web / Application / Domain / Infrastructure / Tests）
- Web 僅處理 HTTP 與 ViewModel
- Application 放 Use Cases/Services
- Domain 放 Entities/Enums/規則
- Infrastructure 放 EF Core/Identity/外部整合

### 相依性注入
所有服務必須透過建構函式注入（Constructor Injection），並在 `Program.cs` 註冊：
builder.Services.AddScoped<IProductService, ProductService>(); builder.Services.AddScoped<IOrderRepository, OrderRepository>();

### 資料庫遷移
- 所有 Schema 變更必須透過 EF Core Migrations
- Migration 檔案必須提交至 Git
- 禁止手動修改資料庫 Schema

## Quality Gates / Definition of Done

### Pull Request 門檻
PR 必須滿足以下條件才可合併：
1. ✅ 所有 xUnit 測試通過（CI Pipeline 自動執行）
2. ✅ 新增代碼有對應單元測試或整合測試
3. ✅ Code Review 至少 1 人核准
4. ✅ 無未解決的 Code Review 意見
5. ✅ 商業邏輯測試覆蓋率 ≥ 80%（使用 Coverlet）
6. ✅ 無編譯警告（Treat Warnings as Errors）

### 測試要求
#### 單元測試（必須）
- Service Layer 所有 public 方法
- 商業規則驗證（如：庫存檢查、價格計算）
- 使用 Moq 模擬相依性

#### 整合測試（關鍵流程必須）
- 購物車：新增/移除/更新商品
- 結帳：建立訂單 + 扣庫存
- 訂單查詢：列表 + 詳情
- 使用 `WebApplicationFactory<Program>` 測試完整 HTTP Pipeline

#### UI 測試（可選，MVP 階段不強制）
- Playwright 或 Selenium 測試關鍵流程

### 資安門檻
1. ✅ 所有表單使用 `@Html.AntiForgeryToken()` 防 CSRF
2. ✅ 敏感操作（結帳、個資修改）必須加 `[Authorize]`
3. ✅ 輸入驗證：使用 Data Annotations + ModelState 驗證
4. ✅ SQL Injection 防護：使用 EF Core 參數化查詢，禁止拼接 SQL
5. ✅ XSS 防護：Razor 自動編碼，禁用 `@Html.Raw()` 處理使用者輸入
6. ✅ 密碼儲存：使用 Identity 預設 Hash 機制（PBKDF2）

### Definition of Done
功能視為「完成」必須滿足：
- [ ] 代碼已合併至 `main` 分支
- [ ] 所有自動化測試通過（單元測試 + 整合測試）
- [ ] UI 文案為繁體中文，無簡體字或英文殘留
- [ ] 在本機環境手動驗證功能正常
- [ ] 資料庫 Migration 已套用且可 Rollback
- [ ] 相關文檔已更新（如 API 端點、資料庫 Schema）

## Governance

### 憲法權威
本 Constitution 為專案最高開發準則，優先於所有其他慣例或口頭約定。

### 修訂流程
1. 提出修訂需求（GitHub Issue）並說明理由
2. 團隊討論並達成共識（至少 2/3 成員同意）
3. 更新 Constitution 文件並記錄版本
4. 通知所有成員，提供遷移指南（如有破壞性變更）

### 合規檢查
- 所有 PR 必須自我檢查是否符合本憲法
- Code Reviewer 有責任驗證合規性
- CI Pipeline 自動執行測試覆蓋率與資安掃描

### 複雜度豁免
若需偏離原則（如引入新技術或架構），必須：
1. 在 PR 描述中說明理由與權衡（Trade-offs）
2. 取得至少 2 位資深成員核准
3. 更新相關文檔與測試策略

---

**Version**: 1.0.0 | **Ratified**: 2025-11-26 | **Last Amended**: 2025-11-26
---
主要變更說明：
1.	產品原則：聚焦於使用者優先、MVC 分層、繁體中文 UI
2.	技術原則：明確定義 ASP.NET Core 8 + EF Core + Identity 技術棧與專案結構
3.	品質門檻：設定 80% 測試覆蓋率、PR Review 流程、資安檢查清單
4.	交易完整性：針對電商場景強調訂單/庫存的交易一致性
5.	簡潔優先：避免 MVP 階段過度設計（如微服務、複雜促銷引擎）


