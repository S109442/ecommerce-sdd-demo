# eCommerce MVP - Tasks Breakdown

> **Status**: Ready for Implementation  
> **Owner**: @your-name  
> **Created**: 2025-11-26  
> **Last Updated**: 2025-11-27  
> **Source Spec**: specs/001-ecommerce-mvp/spec.md (Ratified)  
> **Source Plan**: specs/001-ecommerce-mvp/plan.md

---

## Overview

本文件將 eCommerce MVP 的需求（spec.md）與實作計畫（plan.md）拆解為可執行的工程任務。

- 任務按 **User Story** 分組
- 排序遵循依賴關係：Domain → Infrastructure → Application → Web → Tests
- 可平行執行的任務標記 **[P]**
- 所有任務遵循 TDD 原則，Service/Domain 測試覆蓋率需 ≥80%

---

## Sprint 0 - Project Skeleton & Infrastructure

### Tasks

- [x] **T-001**: 建立 Multi-Project Solution 骨架  
  **Goal**: 建立 `eCommerce.sln` 及四個專案（Web/Application/Domain/Infrastructure）與測試專案  
  **Files**:
  - `eCommerce.sln`
  - `src/eCommerce.Web/eCommerce.Web.csproj`
  - `src/eCommerce.Application/eCommerce.Application.csproj`
  - `src/eCommerce.Domain/eCommerce.Domain.csproj`
  - `src/eCommerce.Infrastructure/eCommerce.Infrastructure.csproj`
  - `tests/eCommerce.Application.Tests/eCommerce.Application.Tests.csproj`
  - `tests/eCommerce.Infrastructure.Tests/eCommerce.Infrastructure.Tests.csproj`
  - `tests/eCommerce.Web.Tests/eCommerce.Web.Tests.csproj`
  
  **Acceptance Criteria**:
  - 專案間依賴正確：Web → Application → Domain ← Infrastructure
  - 測試專案引用 xUnit + Moq + FluentAssertions
  - `dotnet build` 成功

- [x] **T-002**: 設定 EF Core + SQL Server LocalDB  
  **Goal**: 配置 `ApplicationDbContext` 與資料庫連線字串  
  **Files**:
  - `src/eCommerce.Infrastructure/Data/ApplicationDbContext.cs`
  - `src/eCommerce.Web/appsettings.json`
  - `src/eCommerce.Web/Program.cs`
  
  **Acceptance Criteria**:
  - `ApplicationDbContext` 繼承 `DbContext`
  - ConnectionString 配置在 `appsettings.json`
  - DI 註冊 `AddDbContext<ApplicationDbContext>`

- [x] **T-003**: 設定 ASP.NET Core Identity  
  **Goal**: 整合 Identity 與 `ApplicationUser`  
  **Files**:
  - `src/eCommerce.Infrastructure/Identity/ApplicationUser.cs`
  - `src/eCommerce.Web/Program.cs`
  
  **Acceptance Criteria**:
  - `ApplicationUser` 繼承 `IdentityUser`，新增 `FullName`、`PhoneNumber` 屬性
  - `AddDefaultIdentity<ApplicationUser>` 註冊
  - 密碼策略：RequireDigit=true, RequiredLength=8

- [x] **T-004**: 設定 Session Middleware  
  **Goal**: 啟用 Session 支援訪客購物車  
  **Files**:
  - `src/eCommerce.Web/Program.cs`
  
  **Acceptance Criteria**:
  - 註冊 `builder.Services.AddSession()`
  - 設定 Session Cookie（SameSite, HttpOnly, Secure）
  - 啟用 `app.UseSession()`

- [ ] **T-005**: 設定 CI/CD Pipeline (GitHub Actions)  
  **Goal**: 自動化建置、測試與覆蓋率檢查  
  **Files**:
  - `.github/workflows/ci.yml`
  
  **Acceptance Criteria**:
  - dotnet build + dotnet test 執行
  - Coverlet 產生覆蓋率報告
  - 覆蓋率 ≥80% 才能合併

- [ ] **T-006**: 建立 Enums 與 Domain Exceptions  
  **Goal**: 定義 `OrderStatus` 與自訂例外  
  **Files**:
  - `src/eCommerce.Domain/Enums/OrderStatus.cs`
  - `src/eCommerce.Domain/Exceptions/InsufficientStockException.cs`
  - `src/eCommerce.Domain/Exceptions/ConcurrencyException.cs`
  
  **Acceptance Criteria**:
  - `OrderStatus` 包含 Pending/Shipped/Completed/Cancelled
  - 自訂 Exception 繼承 `Exception`

---

## Sprint 1 - Catalog + Admin CRUD

### US-001: 訪客可以瀏覽商品列表與詳細資訊

#### Tasks

- [ ] **T-007**: 定義 Category Entity  
  **Goal**: 建立分類實體  
  **Files**:
  - `src/eCommerce.Domain/Entities/Category.cs`
  
  **Acceptance Criteria**:
  - 屬性：`Id` (int PK), `Name` (string, required), `Description` (string?, optional)
  - 導航屬性：`ICollection<Product> Products`

- [ ] **T-008**: 定義 Product Entity  
  **Goal**: 建立商品實體  
  **Files**:
  - `src/eCommerce.Domain/Entities/Product.cs`
  
  **Acceptance Criteria**:
  - 屬性：`Id`, `Name`, `Description`, `Price`, `Stock`, `RowVersion` (byte[]), `CategoryId`, `ImageUrl?`, `IsActive`
  - 導航屬性：`Category`
  - `RowVersion` 使用 `[Timestamp]`

- [ ] **T-009**: 設定 EF Core Fluent API for Category & Product  
  **Goal**: 配置 Entity Mapping  
  **Files**:
  - `src/eCommerce.Infrastructure/Data/ApplicationDbContext.cs`
  
  **Acceptance Criteria**:
  - `Product.Price` 使用 `decimal(18,2)`
  - `Product.RowVersion` 配置為 `IsRowVersion()`
  - `Product.Name` 與 `Category.Name` 設為 required

- [ ] **T-010**: 建立並執行 EF Core Migration (Category + Product)  
  **Goal**: 產生初始資料表  
  **Files**:
  - `src/eCommerce.Infrastructure/Migrations/xxxxxx_InitialCreate.cs`
  
  **Acceptance Criteria**:
  - `dotnet ef migrations add InitialCreate` 成功
  - `dotnet ef database update` 成功
  - LocalDB 存在 Categories、Products 資料表

- [ ] **T-011**: 實作 ICategoryRepository 介面  
  **Goal**: 定義 Category Repository Contract  
  **Files**:
  - `src/eCommerce.Application/Repositories/ICategoryRepository.cs`
  
  **Acceptance Criteria**:
  - 方法：`GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`

- [ ] **T-012**: 實作 CategoryRepository  
  **Goal**: 實作 Category Repository 邏輯  
  **Files**:
  - `src/eCommerce.Infrastructure/Repositories/CategoryRepository.cs`
  
  **Acceptance Criteria**:
  - CRUD 基本操作
  - Delete 檢查是否有關聯 Products（若有則不可刪除）
  - 使用 `AsNoTracking()` 查詢

- [ ] **T-013 (Test)**: 撰寫 CategoryRepository Integration Tests  
  **Goal**: 驗證 Repository 正確性  
  **Files**:
  - `tests/eCommerce.Infrastructure.Tests/Repositories/CategoryRepositoryTests.cs`
  
  **Acceptance Criteria**:
  - 測試 CRUD 操作
  - 測試刪除關聯分類時拋錯
  - 使用 InMemory/SQLite

- [ ] **T-014**: 實作 IProductRepository 介面  
  **Goal**: 定義 Product Repository Contract  
  **Files**:
  - `src/eCommerce.Application/Repositories/IProductRepository.cs`
  
  **Acceptance Criteria**:
  - 方法：`GetActiveProductsAsync(page, size, categoryId?)`, `GetByIdAsync(id)`, `SearchAsync(query, page, size)`, `GetAllAsync(page, size)`
  - `GetAllAsync` 用於 Admin（含 inactive 商品）

- [ ] **T-015**: 實作 ProductRepository  
  **Goal**: 實作 Product Repository 邏輯  
  **Files**:
  - `src/eCommerce.Infrastructure/Repositories/ProductRepository.cs`
  
  **Acceptance Criteria**:
  - `GetActiveProductsAsync` 使用 `AsNoTracking()`，只回傳 `IsActive = true`
  - 支援分頁與 categoryId 篩選
  - `SearchAsync` 支援關鍵字搜尋（Name/Description）
  - `GetAllAsync` 回傳所有商品（含 inactive）

- [ ] **T-016 (Test)**: 撰寫 ProductRepository Integration Tests  
  **Goal**: 驗證 Repository 正確性  
  **Files**:
  - `tests/eCommerce.Infrastructure.Tests/Repositories/ProductRepositoryTests.cs`
  
  **Acceptance Criteria**:
  - 測試分頁邏輯
  - 測試 categoryId 篩選
  - 測試 Search 關鍵字
  - 測試 `GetAllAsync` 回傳 inactive 商品
  - 使用 InMemory/SQLite

- [ ] **[P] T-017**: 定義 CategoryDto  
  **Goal**: 定義分類資料傳輸物件  
  **Files**:
  - `src/eCommerce.Application/DTOs/CategoryDto.cs`
  
  **Acceptance Criteria**:
  - 包含 Id, Name, Description

- [ ] **[P] T-018**: 定義 ProductDto 與 PagedResult<T>  
  **Goal**: 定義商品資料傳輸物件  
  **Files**:
  - `src/eCommerce.Application/DTOs/ProductDto.cs`
  - `src/eCommerce.Application/DTOs/PagedResult.cs`
  
  **Acceptance Criteria**:
  - `ProductDto` 包含所有展示欄位（不含敏感欄位如 RowVersion）
  - `PagedResult<T>` 包含 Items, TotalCount, Page, PageSize

- [ ] **[P] T-019**: 實作 ICategoryService 介面  
  **Goal**: 定義 Category Service Contract  
  **Files**:
  - `src/eCommerce.Application/Services/ICategoryService.cs`
  
  **Acceptance Criteria**:
  - 方法：`GetAllCategoriesAsync`, `GetCategoryByIdAsync`, `CreateCategoryAsync`, `UpdateCategoryAsync`, `DeleteCategoryAsync`

- [ ] **T-020**: 實作 CategoryService  
  **Goal**: 實作 Category Service 邏輯  
  **Files**:
  - `src/eCommerce.Application/Services/CategoryService.cs`
  
  **Acceptance Criteria**:
  - 注入 `ICategoryRepository`
  - 實作 Entity → DTO 轉換
  - 處理刪除時的關聯檢查

- [ ] **T-021 (Test)**: 撰寫 CategoryService Unit Tests  
  **Goal**: 驗證 Service 邏輯（覆蓋率 ≥80%）  
  **Files**:
  - `tests/eCommerce.Application.Tests/Services/CategoryServiceTests.cs`
  
  **Acceptance Criteria**:
  - Mock `ICategoryRepository`
  - 測試 CRUD 邏輯
  - 測試刪除關聯分類時拋錯
  - 覆蓋率 ≥80%

- [ ] **[P] T-022**: 實作 IProductService 介面  
  **Goal**: 定義 Product Service Contract  
  **Files**:
  - `src/eCommerce.Application/Services/IProductService.cs`
  
  **Acceptance Criteria**:
  - 前台方法：`GetActiveProductsAsync`, `GetProductByIdAsync`, `SearchAsync`
  - Admin 方法：`GetAllProductsAsync` (含 inactive), `CreateProductAsync`, `UpdateProductAsync`, `DeactivateProductAsync`

- [ ] **T-023**: 實作 ProductService  
  **Goal**: 實作 Product Service 商業邏輯  
  **Files**:
  - `src/eCommerce.Application/Services/ProductService.cs`
  
  **Acceptance Criteria**:
  - 注入 `IProductRepository`, `ICategoryRepository`
  - 實作 Entity → DTO 轉換
  - 處理 null 回傳
  - `DeactivateProductAsync` 檢查是否有未完成訂單（OrderItems），若有則不可刪除

- [ ] **T-024 (Test)**: 撰寫 ProductService Unit Tests  
  **Goal**: 驗證 Service 邏輯（覆蓋率 ≥80%）  
  **Files**:
  - `tests/eCommerce.Application.Tests/Services/ProductServiceTests.cs`
  
  **Acceptance Criteria**:
  - Mock `IProductRepository`, `ICategoryRepository`
  - 測試分頁、篩選、搜尋邏輯
  - 測試空結果處理
  - 測試 Admin CRUD（建立、更新、軟刪除）
  - 測試軟刪除時有未完成訂單拋錯
  - 覆蓋率 ≥80%

- [ ] **T-025**: 建立 ProductsController (Frontend)  
  **Goal**: 實作商品列表與詳細頁 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/ProductsController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index(page, categoryId?)`, `Details(id)`, `Search(q, page)`
  - 注入 `IProductService`, `ICategoryService`
  - `Index` 讀取分類列表供篩選使用
  - 回傳對應 ViewModel

- [ ] **[P] T-026**: 定義 ProductListViewModel 與 ProductDetailsViewModel  
  **Goal**: 定義 View Models  
  **Files**:
  - `src/eCommerce.Web/ViewModels/ProductListViewModel.cs`
  - `src/eCommerce.Web/ViewModels/ProductDetailsViewModel.cs`
  
  **Acceptance Criteria**:
  - `ProductListViewModel` 包含 Products (PagedResult), Categories (for filter)
  - `ProductDetailsViewModel` 包含 Product 詳細資訊

- [ ] **T-027**: 建立 Products/Index.cshtml  
  **Goal**: 商品列表頁面  
  **Files**:
  - `src/eCommerce.Web/Views/Products/Index.cshtml`
  
  **Acceptance Criteria**:
  - 顯示商品卡片（圖片、名稱、價格）
  - 分頁控制
  - 分類篩選下拉選單
  - 使用 Bootstrap 5.3

- [ ] **T-028**: 建立 Products/Details.cshtml  
  **Goal**: 商品詳細頁面  
  **Files**:
  - `src/eCommerce.Web/Views/Products/Details.cshtml`
  
  **Acceptance Criteria**:
  - 顯示商品完整資訊
  - 加入購物車按鈕
  - 庫存顯示

- [ ] **T-029**: 建立 Products/Search.cshtml  
  **Goal**: 搜尋結果頁  
  **Files**:
  - `src/eCommerce.Web/Views/Products/Search.cshtml`
  
  **Acceptance Criteria**:
  - 顯示搜尋關鍵字與結果數
  - 複用 Index 樣式

- [ ] **T-030 (Test)**: 撰寫 ProductsController Integration Tests  
  **Goal**: 驗證 Controller 路由與回應  
  **Files**:
  - `tests/eCommerce.Web.Tests/Controllers/ProductsControllerTests.cs`
  
  **Acceptance Criteria**:
  - 使用 `WebApplicationFactory`
  - 測試 `/Products` 回傳 200
  - 測試 `/Products/{id}` 存在與不存在情況
  - 測試 `/Products/Search?q=xxx`
  - 測試分類篩選功能

---

### US-005: 管理員可以管理商品分類（後台 CRUD）

#### Tasks

- [ ] **T-031**: 設定 Admin Role 與授權  
  **Goal**: 建立 Admin 角色與授權策略  
  **Files**:
  - `src/eCommerce.Web/Program.cs`
  - `src/eCommerce.Infrastructure/Data/SeedData.cs`
  
  **Acceptance Criteria**:
  - 建立 `Admin` Role
  - Seed 一個預設 Admin 帳號（帳密存於 User Secrets）
  - 設定 `[Authorize(Roles = "Admin")]`

- [ ] **[P] T-032**: 定義 UpsertCategoryDto  
  **Goal**: 定義資料傳輸物件  
  **Files**:
  - `src/eCommerce.Application/DTOs/UpsertCategoryDto.cs`
  
  **Acceptance Criteria**:
  - 用於建立/更新（Name, Description）
  - 驗證規則：Name required

- [ ] **T-033**: 建立 Admin/CategoriesController  
  **Goal**: 實作後台分類管理 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/Admin/CategoriesController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index()`, `Create()`, `Create(UpsertCategoryDto)`, `Edit(id)`, `Edit(id, UpsertCategoryDto)`, `Delete(id)`
  - 標記 `[Authorize(Roles = "Admin")]`
  - 注入 `ICategoryService`

- [ ] **[P] T-034**: 定義 CategoryListViewModel 與 CategoryFormViewModel  
  **Goal**: 定義 View Models  
  **Files**:
  - `src/eCommerce.Web/ViewModels/Admin/CategoryListViewModel.cs`
  - `src/eCommerce.Web/ViewModels/Admin/CategoryFormViewModel.cs`
  
  **Acceptance Criteria**:
  - `CategoryListViewModel` 包含分類列表
  - `CategoryFormViewModel` 包含表單欄位與驗證

- [ ] **T-035**: 建立 Admin/Categories/Index.cshtml  
  **Goal**: 後台分類列表頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Categories/Index.cshtml`
  
  **Acceptance Criteria**:
  - 列出所有分類（Name, Description）
  - 新增、編輯、刪除按鈕

- [ ] **T-036**: 建立 Admin/Categories/Create.cshtml  
  **Goal**: 後台新增分類頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Categories/Create.cshtml`
  
  **Acceptance Criteria**:
  - 表單包含 Name, Description
  - 使用 ModelState 驗證
  - AntiForgeryToken

- [ ] **T-037**: 建立 Admin/Categories/Edit.cshtml  
  **Goal**: 後台編輯分類頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Categories/Edit.cshtml`
  
  **Acceptance Criteria**:
  - 預填現有資料
  - 表單包含 Name, Description
  - AntiForgeryToken

- [ ] **T-038 (Test)**: 撰寫 Admin/CategoriesController Integration Tests  
  **Goal**: 驗證後台分類 CRUD  
  **Files**:
  - `tests/eCommerce.Web.Tests/Controllers/Admin/CategoriesControllerTests.cs`
  
  **Acceptance Criteria**:
  - 測試未登入或非 Admin 訪問時回傳 401/403
  - 測試 Admin 成功 CRUD
  - 測試刪除有商品的分類時失敗

---

### US-006: 管理員可以管理商品（後台 CRUD）

#### Tasks

- [ ] **[P] T-039**: 定義 UpsertProductDto  
  **Goal**: 定義資料傳輸物件  
  **Files**:
  - `src/eCommerce.Application/DTOs/UpsertProductDto.cs`
  
  **Acceptance Criteria**:
  - 包含 Name, Description, Price, Stock, CategoryId, ImageUrl, IsActive
  - 驗證規則：Name required, Price > 0, Stock ≥ 0

- [ ] **T-040**: 建立 Admin/ProductsController  
  **Goal**: 實作後台商品管理 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/Admin/ProductsController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index()`, `Create()`, `Create(UpsertProductDto)`, `Edit(id)`, `Edit(id, UpsertProductDto)`, `Delete(id)`
  - 標記 `[Authorize(Roles = "Admin")]`
  - 注入 `IProductService`, `ICategoryService`
  - `Delete` 呼叫 `DeactivateProductAsync`（軟刪除）

- [ ] **[P] T-041**: 定義 ProductListViewModel 與 ProductFormViewModel (Admin)  
  **Goal**: 定義 View Models  
  **Files**:
  - `src/eCommerce.Web/ViewModels/Admin/ProductListViewModel.cs`
  - `src/eCommerce.Web/ViewModels/Admin/ProductFormViewModel.cs`
  
  **Acceptance Criteria**:
  - `ProductListViewModel` 包含商品列表（含 inactive）
  - `ProductFormViewModel` 包含表單欄位與分類下拉選單

- [ ] **T-042**: 建立 Admin/Products/Index.cshtml  
  **Goal**: 後台商品列表頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Products/Index.cshtml`
  
  **Acceptance Criteria**:
  - 列出所有商品（Name, Price, Stock, Category, IsActive）
  - 新增、編輯、刪除按鈕
  - 顯示 inactive 商品（標記為灰色或備註）

- [ ] **T-043**: 建立 Admin/Products/Create.cshtml  
  **Goal**: 後台新增商品頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Products/Create.cshtml`
  
  **Acceptance Criteria**:
  - 表單包含 Name, Description, Price, Stock, CategoryId, ImageUrl
  - 分類下拉選單
  - ModelState 驗證
  - AntiForgeryToken

- [ ] **T-044**: 建立 Admin/Products/Edit.cshtml  
  **Goal**: 後台編輯商品頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Products/Edit.cshtml`
  
  **Acceptance Criteria**:
  - 預填現有資料
  - 表單包含所有欄位（含 IsActive checkbox）
  - AntiForgeryToken

- [ ] **T-045 (Test)**: 撰寫 Admin/ProductsController Integration Tests  
  **Goal**: 驗證後台商品 CRUD  
  **Files**:
  - `tests/eCommerce.Web.Tests/Controllers/Admin/ProductsControllerTests.cs`
  
  **Acceptance Criteria**:
  - 測試未登入或非 Admin 訪問時回傳 401/403
  - 測試 Admin 成功 CRUD
  - 測試建立商品後前台可見
  - 測試軟刪除商品後前台不可見
  - 測試軟刪除有未完成訂單的商品時失敗

---

## Sprint 2 - Cart + Merge

### US-002: 訪客可以將商品加入購物車並管理購物車內容

#### Tasks

- [ ] **T-046**: 定義 Cart & CartItem Entity  
  **Goal**: 建立購物車實體  
  **Files**:
  - `src/eCommerce.Domain/Entities/Cart.cs`
  - `src/eCommerce.Domain/Entities/CartItem.cs`
  
  **Acceptance Criteria**:
  - `Cart`: `Id`, `UserId?`, `SessionId?`, `CreatedAt`, `UpdatedAt`
  - `CartItem`: `Id`, `CartId`, `ProductId`, `Quantity`, `UnitPrice?` (snapshot)
  - 導航屬性：`Cart.CartItems`, `CartItem.Product`

- [ ] **T-047**: 設定 EF Core Fluent API for Cart & CartItem  
  **Goal**: 配置 Entity Mapping  
  **Files**:
  - `src/eCommerce.Infrastructure/Data/ApplicationDbContext.cs`
  
  **Acceptance Criteria**:
  - `Cart.UserId` 與 `Cart.SessionId` 可 nullable
  - `CartItem.UnitPrice` 使用 `decimal(18,2)`

- [ ] **T-048**: 建立 EF Core Migration (Cart + CartItem)  
  **Goal**: 產生購物車資料表  
  **Files**:
  - `src/eCommerce.Infrastructure/Migrations/xxxxxx_AddCart.cs`
  
  **Acceptance Criteria**:
  - `dotnet ef migrations add AddCart` 成功
  - `dotnet ef database update` 成功

- [ ] **T-049**: 實作 ICartRepository 介面  
  **Goal**: 定義 Cart Repository Contract  
  **Files**:
  - `src/eCommerce.Application/Repositories/ICartRepository.cs`
  
  **Acceptance Criteria**:
  - 方法：`GetCartAsync(userId?, sessionId)`, `AddOrUpdateItemAsync`, `RemoveItemAsync`, `ClearCartAsync`, `MergeCartAsync`

- [ ] **T-050**: 實作 CartRepository  
  **Goal**: 實作 Cart Repository 邏輯  
  **Files**:
  - `src/eCommerce.Infrastructure/Repositories/CartRepository.cs`
  
  **Acceptance Criteria**:
  - 支援訪客（sessionId）與會員（userId）查詢
  - Upsert CartItem（同商品累加數量）
  - MergeCart 邏輯（數量上限為庫存）

- [ ] **T-051 (Test)**: 撰寫 CartRepository Integration Tests  
  **Goal**: 驗證 Repository 正確性  
  **Files**:
  - `tests/eCommerce.Infrastructure.Tests/Repositories/CartRepositoryTests.cs`
  
  **Acceptance Criteria**:
  - 測試訪客購物車建立
  - 測試會員購物車建立
  - 測試 MergeCart 邏輯
  - 測試同商品累加數量

- [ ] **[P] T-052**: 定義 CartDto 與 CartItemDto  
  **Goal**: 定義資料傳輸物件  
  **Files**:
  - `src/eCommerce.Application/DTOs/CartDto.cs`
  - `src/eCommerce.Application/DTOs/CartItemDto.cs`
  
  **Acceptance Criteria**:
  - `CartDto` 包含 Items, TotalAmount, ItemCount
  - `CartItemDto` 包含 ProductId, ProductName, Quantity, UnitPrice, Subtotal

- [ ] **[P] T-053**: 實作 ICartService 介面  
  **Goal**: 定義 Cart Service Contract  
  **Files**:
  - `src/eCommerce.Application/Services/ICartService.cs`
  
  **Acceptance Criteria**:
  - 方法：`GetCartAsync`, `AddItemAsync`, `UpdateQuantityAsync`, `RemoveItemAsync`, `MergeCartAsync`, `ClearCartAsync`

- [ ] **T-054**: 實作 CartService  
  **Goal**: 實作 Cart Service 商業邏輯  
  **Files**:
  - `src/eCommerce.Application/Services/CartService.cs`
  
  **Acceptance Criteria**:
  - 注入 `ICartRepository`, `IProductRepository`
  - 驗證庫存是否足夠
  - 計算購物車總金額
  - MergeCart 數量上限檢查

- [ ] **T-055 (Test)**: 撰寫 CartService Unit Tests  
  **Goal**: 驗證 Service 邏輯（覆蓋率 ≥80%）  
  **Files**:
  - `tests/eCommerce.Application.Tests/Services/CartServiceTests.cs`
  
  **Acceptance Criteria**:
  - Mock Repositories
  - 測試 AddItem 庫存不足拋錯
  - 測試 UpdateQuantity 邊界條件
  - 測試 MergeCart 數量合併邏輯
  - 覆蓋率 ≥80%

- [ ] **T-056**: 實作 SessionHelper  
  **Goal**: 管理訪客 SessionId  
  **Files**:
  - `src/eCommerce.Web/Helpers/SessionHelper.cs`
  
  **Acceptance Criteria**:
  - 產生/取得 SessionId（存入 Session）
  - 提供 `GetOrCreateSessionId(HttpContext)` 方法
  - 使用 GUID 或類似唯一識別

- [ ] **T-057**: 建立 CartController  
  **Goal**: 實作購物車 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/CartController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index()`, `AddItem(productId, qty)`, `UpdateQuantity(itemId, qty)`, `RemoveItem(itemId)`
  - 注入 `ICartService`
  - 支援訪客與會員（從 HttpContext 取得 UserId/SessionId，使用 SessionHelper）

- [ ] **[P] T-058**: 定義 CartViewModel  
  **Goal**: 定義 View Model  
  **Files**:
  - `src/eCommerce.Web/ViewModels/CartViewModel.cs`
  
  **Acceptance Criteria**:
  - 包含 CartDto 資料
  - 包含訊息提示（如「已加入購物車」）

- [ ] **T-059**: 建立 Cart/Index.cshtml  
  **Goal**: 購物車頁面  
  **Files**:
  - `src/eCommerce.Web/Views/Cart/Index.cshtml`
  
  **Acceptance Criteria**:
  - 列出購物車商品（名稱、單價、數量、小計）
  - 數量更新按鈕（AJAX 或 form post）
  - 移除按鈕
  - 顯示總金額
  - 前往結帳按鈕

- [ ] **T-060 (Test)**: 撰寫 CartController Integration Tests  
  **Goal**: 驗證 Controller 路由與回應  
  **Files**:
  - `tests/eCommerce.Web.Tests/Controllers/CartControllerTests.cs`
  
  **Acceptance Criteria**:
  - 測試訪客 `/Cart/Add` 成功
  - 測試 `/Cart` 頁面顯示商品
  - 測試 `/Cart/Remove` 成功
  - 測試 SessionId 正確產生與使用

---

### US-003: 會員登入後購物車自動合併

#### Tasks

- [ ] **T-061**: 建立 Account/Login & Register Views (Scaffolding)  
  **Goal**: 使用 Identity Scaffolding 產生登入/註冊頁面  
  **Files**:
  - `src/eCommerce.Web/Areas/Identity/Pages/Account/Login.cshtml`
  - `src/eCommerce.Web/Areas/Identity/Pages/Account/Register.cshtml`
  
  **Acceptance Criteria**:
  - 使用 `dotnet aspnet-codegenerator identity` 產生
  - 客製化 `ApplicationUser` 欄位（FullName, PhoneNumber）

- [ ] **T-062**: 實作登入後購物車合併邏輯  
  **Goal**: 在登入成功後觸發 MergeCart  
  **Files**:
  - `src/eCommerce.Web/Areas/Identity/Pages/Account/Login.cshtml.cs`
  
  **Acceptance Criteria**:
  - 在 `OnPostAsync` 登入成功後呼叫 `CartService.MergeCartAsync(sessionId, userId)`
  - 合併後清除 session cart

- [ ] **T-063 (Test)**: 撰寫購物車合併 Integration Tests  
  **Goal**: 驗證合併邏輯  
  **Files**:
  - `tests/eCommerce.Web.Tests/Integration/CartMergeTests.cs`
  
  **Acceptance Criteria**:
  - 測試訪客加入商品後登入，購物車商品保留
  - 測試同商品數量合併上限
  - 測試合併後 session cart 被清除
  - 測試不同商品合併後兩筆商品都存在
  - 測試訪客購物車為空時登入不影響會員購物車

---

## Sprint 3 - Checkout + Orders

### US-004: 會員可以完成結帳並產生訂單（COD）

#### Tasks

- [ ] **T-064**: 定義 Order & OrderItem Entity  
  **Goal**: 建立訂單實體  
  **Files**:
  - `src/eCommerce.Domain/Entities/Order.cs`
  - `src/eCommerce.Domain/Entities/OrderItem.cs`
  
  **Acceptance Criteria**:
  - `Order`: `Id`, `OrderNumber` (unique), `UserId`, `Subtotal`, `ShippingFee`, `TotalAmount`, `ShippingAddress`, `Status`, `CreatedAt`, `UpdatedAt`
  - `OrderItem`: `Id`, `OrderId`, `ProductId`, `ProductName` (snapshot), `Quantity`, `UnitPrice` (snapshot), `Subtotal`
  - 導航屬性：`Order.OrderItems`, `OrderItem.Product`

- [ ] **T-065**: 設定 EF Core Fluent API for Order & OrderItem  
  **Goal**: 配置 Entity Mapping  
  **Files**:
  - `src/eCommerce.Infrastructure/Data/ApplicationDbContext.cs`
  
  **Acceptance Criteria**:
  - `Order.OrderNumber` 設為 unique index
  - `Order.Status` 使用 Enum conversion
  - `OrderItem.UnitPrice`, `Subtotal`, `TotalAmount` 使用 `decimal(18,2)`

- [ ] **T-066**: 建立 EF Core Migration (Order + OrderItem)  
  **Goal**: 產生訂單資料表  
  **Files**:
  - `src/eCommerce.Infrastructure/Migrations/xxxxxx_AddOrder.cs`
  
  **Acceptance Criteria**:
  - `dotnet ef migrations add AddOrder` 成功
  - `dotnet ef database update` 成功

- [ ] **T-067**: 實作 IOrderRepository 介面  
  **Goal**: 定義 Order Repository Contract  
  **Files**:
  - `src/eCommerce.Application/Repositories/IOrderRepository.cs`
  
  **Acceptance Criteria**:
  - 方法：`CreateOrderAsync`, `GetOrdersByUserIdAsync`, `GetOrderByIdAsync`

- [ ] **T-068**: 實作 OrderRepository  
  **Goal**: 實作 Order Repository 邏輯  
  **Files**:
  - `src/eCommerce.Infrastructure/Repositories/OrderRepository.cs`
  
  **Acceptance Criteria**:
  - 使用 Transaction 包裹訂單建立
  - 支援訂單查詢（含 OrderItems）
  - 使用 `Include` 載入 OrderItems

- [ ] **T-069 (Test)**: 撰寫 OrderRepository Integration Tests  
  **Goal**: 驗證 Repository 正確性  
  **Files**:
  - `tests/eCommerce.Infrastructure.Tests/Repositories/OrderRepositoryTests.cs`
  
  **Acceptance Criteria**:
  - 測試訂單建立與 Transaction
  - 測試訂單查詢（含 OrderItems）
  - 測試 OrderNumber 唯一性

- [ ] **[P] T-070**: 定義 CreateOrderDto, OrderDto, OrderSummaryDto, OrderItemDto  
  **Goal**: 定義資料傳輸物件  
  **Files**:
  - `src/eCommerce.Application/DTOs/CreateOrderDto.cs`
  - `src/eCommerce.Application/DTOs/OrderDto.cs`
  - `src/eCommerce.Application/DTOs/OrderSummaryDto.cs`
  - `src/eCommerce.Application/DTOs/OrderItemDto.cs`
  
  **Acceptance Criteria**:
  - `CreateOrderDto` 包含收件資訊（FullName, PhoneNumber, ShippingAddress）、UserId
  - `OrderDto` 包含完整訂單明細（含 OrderItems）
  - `OrderSummaryDto` 用於訂單列表（簡化資訊）
  - `OrderItemDto` 包含 ProductId, ProductName, Quantity, UnitPrice, Subtotal

- [ ] **[P] T-071**: 實作 IOrderService 介面  
  **Goal**: 定義 Order Service Contract  
  **Files**:
  - `src/eCommerce.Application/Services/IOrderService.cs`
  
  **Acceptance Criteria**:
  - 方法：`CreateOrderAsync`, `GetMyOrdersAsync`, `GetOrderDetailAsync`

- [ ] **T-072**: 實作 OrderService - CreateOrder 邏輯  
  **Goal**: 實作訂單建立商業邏輯  
  **Files**:
  - `src/eCommerce.Application/Services/OrderService.cs`
  
  **Acceptance Criteria**:
  - 注入 `IOrderRepository`, `ICartRepository`, `IProductRepository`
  - 驗證購物車不為空
  - 驗證庫存（RowVersion 樂觀併發）
  - 扣減庫存（原子更新或 RowVersion check）
  - **產生唯一 OrderNumber**（如：`ORD{yyyyMMddHHmmss}{random}`）
  - 建立訂單與訂單明細（產品名稱、價格 snapshot）
  - 清空購物車
  - 所有操作在同一 Transaction
  - 捕捉 `DbUpdateConcurrencyException` 並拋 `ConcurrencyException`

- [ ] **T-073 (Test)**: 撰寫 OrderService Unit Tests  
  **Goal**: 驗證 Service 邏輯（覆蓋率 ≥80%）  
  **Files**:
  - `tests/eCommerce.Application.Tests/Services/OrderServiceTests.cs`
  
  **Acceptance Criteria**:
  - Mock Repositories
  - 測試 CreateOrder 成功流程
  - 測試庫存不足拋 `InsufficientStockException`
  - 測試併發衝突拋 `ConcurrencyException`
  - 測試購物車為空拋錯
  - 測試 OrderNumber 產生正確且唯一
  - 測試訂單明細 snapshot 正確
  - 覆蓋率 ≥80%

- [ ] **T-074**: 建立 CheckoutController  
  **Goal**: 實作結帳 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/CheckoutController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index()` [Authorize], `ConfirmOrder(CreateOrderDto)` [Authorize]
  - 注入 `ICartService`, `IOrderService`
  - `Index` 顯示購物車摘要與收件表單
  - `ConfirmOrder` 呼叫 `OrderService.CreateOrderAsync`

- [ ] **[P] T-075**: 定義 CheckoutViewModel  
  **Goal**: 定義 View Model  
  **Files**:
  - `src/eCommerce.Web/ViewModels/CheckoutViewModel.cs`
  
  **Acceptance Criteria**:
  - 包含 CartDto
  - 包含收件人資訊欄位（FullName, PhoneNumber, ShippingAddress）

- [ ] **T-076**: 建立 Checkout/Index.cshtml  
  **Goal**: 結帳頁面  
  **Files**:
  - `src/eCommerce.Web/Views/Checkout/Index.cshtml`
  
  **Acceptance Criteria**:
  - 顯示購物車摘要（商品、數量、總金額）
  - 收件表單（姓名、電話、地址）
  - 確認訂單按鈕
  - 使用 AntiForgeryToken

- [ ] **T-077**: 建立 OrdersController (Member)  
  **Goal**: 實作會員訂單查詢 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/OrdersController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index()` [Authorize], `Details(id)` [Authorize]
  - 注入 `IOrderService`
  - 驗證訂單 ownership（只能查看自己的訂單）

- [ ] **[P] T-078**: 定義 OrderListViewModel 與 OrderDetailsViewModel  
  **Goal**: 定義 View Models  
  **Files**:
  - `src/eCommerce.Web/ViewModels/OrderListViewModel.cs`
  - `src/eCommerce.Web/ViewModels/OrderDetailsViewModel.cs`
  
  **Acceptance Criteria**:
  - `OrderListViewModel` 包含訂單列表（OrderSummaryDto）
  - `OrderDetailsViewModel` 包含完整訂單明細（OrderDto + OrderItems）

- [ ] **T-079**: 建立 Orders/Index.cshtml  
  **Goal**: 會員訂單列表頁  
  **Files**:
  - `src/eCommerce.Web/Views/Orders/Index.cshtml`
  
  **Acceptance Criteria**:
  - 顯示訂單編號、日期、狀態、總金額
  - 連結至訂單詳細頁

- [ ] **T-080**: 建立 Orders/Details.cshtml  
  **Goal**: 訂單詳細頁  
  **Files**:
  - `src/eCommerce.Web/Views/Orders/Details.cshtml`
  
  **Acceptance Criteria**:
  - 顯示訂單明細（商品、數量、單價、小計）
  - 顯示收件資訊與訂單狀態

- [ ] **T-081 (Test)**: 撰寫 CheckoutController Integration Tests  
  **Goal**: 驗證結帳流程  
  **Files**:
  - `tests/eCommerce.Web.Tests/Controllers/CheckoutControllerTests.cs`
  
  **Acceptance Criteria**:
  - 測試未登入訪問 `/Checkout` 重導向登入
  - 測試登入會員成功建立訂單
  - 測試庫存不足時顯示錯誤
  - 測試購物車為空時無法結帳

- [ ] **T-082 (Test)**: 撰寫併發處理 Integration Tests  
  **Goal**: 驗證 RowVersion 樂觀併發  
  **Files**:
  - `tests/eCommerce.Infrastructure.Tests/Concurrency/StockConcurrencyTests.cs`
  
  **Acceptance Criteria**:
  - 模擬兩筆訂單同時扣減庫存
  - 驗證一筆成功、一筆拋 `ConcurrencyException`
  - 驗證庫存數值正確（扣減一次）
  - 驗證失敗訂單未建立
  - 驗證成功訂單完整正確

---

## Sprint 4 - Hardening & Release Preparation

### Tasks

- [ ] **T-083**: 建立開發環境 Seed Data Script  
  **Goal**: 提供測試資料腳本  
  **Files**:
  - `src/eCommerce.Infrastructure/Data/SeedData.cs`
  
  **Acceptance Criteria**:
  - Seed Categories（3C、服飾、食品）
  - Seed Products（至少 10 筆）
  - Seed Admin 帳號（帳密從 User Secrets 讀取）
  - 在 `Program.cs` 中呼叫（僅開發環境）

- [ ] **T-084**: 實作全域錯誤處理與 Logger  
  **Goal**: 統一錯誤處理與日誌記錄  
  **Files**:
  - `src/eCommerce.Web/Middleware/ExceptionHandlingMiddleware.cs`
  - `src/eCommerce.Web/Program.cs`
  
  **Acceptance Criteria**:
  - 捕捉未處理例外並記錄
  - 回傳友善錯誤頁面（不洩漏敏感資訊）
  - 整合 `ILogger`

- [ ] **T-085**: 配置 HTTPS 強制啟用  
  **Goal**: 確保所有請求使用 HTTPS  
  **Files**:
  - `src/eCommerce.Web/Program.cs`
  
  **Acceptance Criteria**:
  - 啟用 `app.UseHttpsRedirection()`
  - 開發環境使用自簽憑證

- [ ] **T-086**: 實作 XSS 與 CSRF 防護檢查  
  **Goal**: 確保安全性最佳實踐  
  **Files**:
  - `src/eCommerce.Web/Program.cs`
  - 所有 POST form 使用 `@Html.AntiForgeryToken()`
  
  **Acceptance Criteria**:
  - 所有表單啟用 AntiForgeryToken
  - Razor 預設 HTML Encode
  - 通過安全性檢查清單

- [ ] **T-087**: 撰寫端到端 Happy Path Integration Test  
  **Goal**: 完整流程測試  
  **Files**:
  - `tests/eCommerce.Web.Tests/Integration/E2EHappyPathTests.cs`
  
  **Acceptance Criteria**:
  - 測試：瀏覽商品 → 加入購物車 → 註冊 → 登入 → 結帳 → 查看訂單
  - 使用 `WebApplicationFactory`
  - 測試通過

- [ ] **T-088**: 撰寫性能測試腳本（Optional）  
  **Goal**: 驗證效能目標  
  **Files**:
  - `tests/eCommerce.Performance.Tests/ProductListPerformanceTests.cs`
  
  **Acceptance Criteria**:
  - 商品列表頁載入時間 < 2s（100 筆資料）
  - 結帳流程完成時間 < 2s
  - 使用 BenchmarkDotNet 或類似工具

- [ ] **T-089**: 撰寫部署文件與環境變數設定指南  
  **Goal**: 提供部署 SOP  
  **Files**:
  - `docs/DEPLOYMENT.md`
  
  **Acceptance Criteria**:
  - 說明 ConnectionString 配置
  - 說明 Admin 帳號建立流程
  - 說明 EF Core Migration 執行步驟
  - 說明 HTTPS 憑證配置

- [ ] **T-090**: 執行完整測試覆蓋率報告  
  **Goal**: 確認覆蓋率達標  
  **Files**:
  - CI/CD Pipeline
  
  **Acceptance Criteria**:
  - Service/Domain 覆蓋率 ≥ 80%
  - 產生 HTML 覆蓋率報告
  - CI gate 檢查通過

- [ ] **T-091**: Code Review & Refactoring  
  **Goal**: 程式碼品質檢查  
  **Files**:
  - 全專案
  
  **Acceptance Criteria**:
  - 遵循 C# Coding Conventions
  - 無編譯警告
  - 通過團隊 Code Review

- [ ] **T-092**: 建立 README.md 與專案說明文件  
  **Goal**: 提供專案概覽與快速開始指南  
  **Files**:
  - `README.md`
  
  **Acceptance Criteria**:
  - 專案簡介與技術堆疊
  - 快速開始指南（clone → restore → migrate → run）
  - 測試執行指令
  - 授權與貢獻說明

- [ ] **T-093**: Release Checklist 驗證  
  **Goal**: 確認所有 MVP 功能完成  
  **Files**:
  - `.specify/specs/001-ecommerce-mvp/RELEASE_CHECKLIST.md`
  
  **Acceptance Criteria**:
  - 所有 User Stories 驗收通過
  - 測試覆蓋率達標
  - 安全性檢查通過
  - 部署文件完成
  - 準備 MVP Release

---

## Post-MVP / Optional Features

### US-007: 管理員可以查看所有訂單（後台）- Optional

> **Note**: 此功能為 Post-MVP，可於 MVP 完成後實作。

#### Tasks (Optional)

- [ ] **T-094 (Optional)**: 擴充 IOrderService 介面（Admin 用）  
  **Goal**: 新增 Admin 訂單查詢方法  
  **Files**:
  - `src/eCommerce.Application/Services/IOrderService.cs`
  
  **Acceptance Criteria**:
  - 方法：`GetAllOrdersAsync(page, size)`, `GetOrderByIdAsync(orderId)` (無 ownership check)

- [ ] **T-095 (Optional)**: 擴充 OrderService（Admin 用）  
  **Goal**: 實作 Admin 訂單邏輯  
  **Files**:
  - `src/eCommerce.Application/Services/OrderService.cs`
  
  **Acceptance Criteria**:
  - `GetAllOrdersAsync` 回傳所有訂單（分頁）
  - `GetOrderByIdAsync` 回傳任意訂單（無 ownership check）

- [ ] **T-096 (Optional - Test)**: 撰寫 OrderService Admin Unit Tests  
  **Goal**: 驗證 Admin 邏輯（覆蓋率 ≥80%）  
  **Files**:
  - `tests/eCommerce.Application.Tests/Services/OrderServiceAdminTests.cs`
  
  **Acceptance Criteria**:
  - 測試 GetAllOrders 分頁
  - 覆蓋率 ≥80%

- [ ] **T-097 (Optional)**: 建立 Admin/OrdersController  
  **Goal**: 實作後台訂單管理 Controller  
  **Files**:
  - `src/eCommerce.Web/Controllers/Admin/OrdersController.cs`
  
  **Acceptance Criteria**:
  - Actions: `Index(page)`, `Details(id)`
  - 標記 `[Authorize(Roles = "Admin")]`
  - 注入 `IOrderService`

- [ ] **T-098 (Optional)**: 定義 AdminOrderListViewModel 與 AdminOrderDetailsViewModel  
  **Goal**: 定義 View Models  
  **Files**:
  - `src/eCommerce.Web/ViewModels/Admin/AdminOrderListViewModel.cs`
  - `src/eCommerce.Web/ViewModels/Admin/AdminOrderDetailsViewModel.cs`
  
  **Acceptance Criteria**:
  - `AdminOrderListViewModel` 包含訂單列表（分頁）
  - `AdminOrderDetailsViewModel` 包含完整訂單明細

- [ ] **T-099 (Optional)**: 建立 Admin/Orders/Index.cshtml  
  **Goal**: 後台訂單列表頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Orders/Index.cshtml`
  
  **Acceptance Criteria**:
  - 列出所有訂單（OrderNumber, UserId, TotalAmount, Status, CreatedAt）
  - 分頁控制
  - 連結至訂單詳細頁

- [ ] **T-100 (Optional)**: 建立 Admin/Orders/Details.cshtml  
  **Goal**: 後台訂單詳細頁  
  **Files**:
  - `src/eCommerce.Web/Views/Admin/Orders/Details.cshtml`
  
  **Acceptance Criteria**:
  - 顯示訂單完整資訊（明細、收件人、狀態）

- [ ] **T-101 (Optional - Test)**: 撰寫 Admin/OrdersController Integration Tests  
  **Goal**: 驗證後台訂單管理  
  **Files**:
  - `tests/eCommerce.Web.Tests/Controllers/Admin/OrdersControllerTests.cs`
  
  **Acceptance Criteria**:
  - 測試未登入或非 Admin 訪問時回傳 401/403
  - 測試 Admin 可查看所有訂單

---

## Summary

**Total Tasks (MVP)**: 93  
**Optional Tasks (Post-MVP)**: 8  
**Estimated Sprints**: 4 (MVP only)  
**Test Tasks (MVP)**: 24 (包含 Unit / Integration / E2E)  
**Test Coverage Target**: Service/Domain ≥ 80%

**Dependencies Flow**:
1. Sprint 0 → Sprint 1 (Entities + Repos + Services)
2. Sprint 1 → Sprint 2 (Cart depends on Product + Category)
3. Sprint 2 → Sprint 3 (Checkout depends on Cart)
4. Sprint 3 → Sprint 4 (Hardening depends on all features)

**Parallel Work Opportunities**:
- 同 Sprint 內的 DTO 定義可與 Service 實作平行
- View 與 ViewModel 可在 Controller 完成後平行
- 不同 User Story 間可部分平行（如 Admin CRUD 與 Member Checkout）
- Category 與 Product Repository/Service 可部分平行開發

**Key Changes from Original**:
1. ✅ US-007 移至 Post-MVP/Optional 區段（T-094 ~ T-101）
2. ✅ 新增 T-004 Session Middleware 設定
3. ✅ 新增 T-011~T-013 Category Repository/Service 支援前台篩選
4. ✅ T-025 ProductsController 注入 ICategoryService 讀取分類列表
5. ✅ OrderNumber 生成移至 OrderService (T-072)
6. ✅ T-023 ProductService 軟刪除檢查未完成訂單
7. ✅ T-045 Admin ProductsController 測試包含刪除未完成訂單商品失敗情境
8. ✅ T-063 購物車合併測試補充完整 AC
9. ✅ T-082 併發測試補充完整 AC
10. ✅ 調整 Interfaces 路徑為 `src/eCommerce.Application/Repositories/`
11. ✅ 統一命名為 OrderItem（複數 OrderItems）
12. ✅ Sprint 章節標題對齊 plan.md

---

**Document Version**: 1.1.0  
**Status**: Draft - Ready for Development  
**Next Step**: Sprint 0 Kickoff - Task T-001