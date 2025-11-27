# eCommerce MVP - Implementation Plan (Plan)
> **Status**: Draft (derived from ratified spec)  
> **Owner**: @your-name  
> **Created**: 2025-11-26  
> **Last Updated**: 2025-11-27  
> **Source Spec**: specs/001-ecommerce-mvp/spec.md (Ratified)

## Summary
使用 ASP.NET Core 8 MVC + EF Core + Identity 實作多專案分層架構的電商 MVP，涵蓋商品瀏覽、訪客/會員購物車、COD 結帳、訂單查詢與後台商品/分類 CRUD，透過 TDD 確保交易一致性與 ≥80% 商業邏輯測試覆蓋率。

---

## Technical Context

### Technology Stack
- **Framework**: ASP.NET Core 8.0 MVC
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server 2019+ (LocalDB for development)
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Razor Views + Bootstrap 5.3+ (CDN 或 libman)
- **Testing**: xUnit + Moq + FluentAssertions
- **Coverage**: Coverlet (≥80% for business logic)
- **CI/CD**: GitHub Actions
- **Version Control**: Git (GitHub)

### Technical Constraints
- 單體應用架構（Monolithic）
- 禁止手動 SQL 拼接，必須使用 EF Core 參數化查詢
- 所有 Schema 變更透過 EF Core Migrations
- HTTPS 強制啟用（開發環境使用自簽憑證）
- 前端僅使用 Bootstrap 現成組件，避免自製 CSS 框架
- MVP 不引入微服務 / CQRS / Event Sourcing / 過度抽象（YAGNI）

### Performance & Quality Gates
- **Response Time (Target)**: 商品列表 < 2s（100 筆內、不含圖片），結帳作業 < 2s  
  > 以上為目標值（target），實際以監測/測試結果調整
- **Code Coverage**: Service/Domain ≥ 80%
- **Security**: CSRF Token、SQL Injection 防護、XSS 防護、Identity 密碼 Hash (PBKDF2)
- **Concurrency**: 庫存扣減使用 RowVersion 樂觀併發或原子更新
- **CI Requirements**: 所有測試通過 + 無編譯警告 + Code Review 核准

---

## Architecture & Project Structure

### Multi-Project Layered Architecture

```
eCommerce.sln
├── src/
│   ├── eCommerce.Web/                 # ASP.NET Core MVC (Controllers, Views, ViewModels)
│   │   ├── Controllers/
│   │   │   ├── HomeController.cs
│   │   │   ├── ProductsController.cs
│   │   │   ├── CartController.cs
│   │   │   ├── CheckoutController.cs
│   │   │   ├── OrdersController.cs
│   │   │   └── Admin/
│   │   │       ├── ProductsController.cs
│   │   │       ├── CategoriesController.cs
│   │   │       └── OrdersController.cs
│   │   ├── Views/
│   │   ├── ViewModels/
│   │   ├── wwwroot/
│   │   └── Program.cs
│   │
│   ├── eCommerce.Application/         # Use Cases / Services (Business Logic)
│   │   ├── Services/
│   │   │   ├── IProductService.cs / ProductService.cs
│   │   │   ├── ICartService.cs / CartService.cs
│   │   │   └── IOrderService.cs / OrderService.cs
│   │   └── DTOs/
│   │
│   ├── eCommerce.Domain/              # Entities, Enums, Business Rules
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Exceptions/
│   │
│   └── eCommerce.Infrastructure/      # EF Core, Identity, Repositories
│       ├── Data/ (DbContext, Migrations)
│       ├── Repositories/
│       └── Identity/ (ApplicationUser)
│
└── tests/
    ├── eCommerce.Application.Tests/
    ├── eCommerce.Infrastructure.Tests/
    └── eCommerce.Web.Tests/
```

### Dependency Injection Configuration

```csharp
// Infrastructure
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
}).AddEntityFrameworkStores<ApplicationDbContext>();

// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
```

---

## Data Model

### Entity Relationships (MVP)

```mermaid
erDiagram
    Category ||--o{ Product : "has many"
    Product ||--o{ CartItem : "in cart"
    Cart ||--o{ CartItem : "contains"
    ApplicationUser ||--o{ Order : "places"
    Order ||--o{ OrderItem : "contains"
    Product ||--o{ OrderItem : "ordered"

    Category {
        int Id PK
        string Name
        string? Description "Optional"
    }

    Product {
        int Id PK
        string Name
        string Description
        decimal Price
        int Stock
        byte RowVersion
        int CategoryId FK
        string? ImageUrl
        bool IsActive
    }

    Cart {
        int Id PK
        string? UserId FK "Member cart"
        string? SessionId "Guest cart"
        DateTime CreatedAt
        DateTime UpdatedAt
    }

    CartItem {
        int Id PK
        int CartId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice "snapshot optional"
    }

    Order {
        int Id PK
        string OrderNumber
        string UserId FK
        decimal Subtotal
        decimal ShippingFee
        decimal TotalAmount
        string ShippingAddress
        OrderStatus Status
        DateTime CreatedAt
        DateTime UpdatedAt
    }

    OrderItem {
        int Id PK
        int OrderId FK
        int ProductId FK
        string ProductName "snapshot"
        int Quantity
        decimal UnitPrice "snapshot"
        decimal Subtotal
    }

    ApplicationUser {
        string Id PK
        string FullName
        string Email
        string PhoneNumber
        string? Address "Optional (not required in MVP)"
    }
```

### Guest Cart Strategy
- 訪客購物車使用 `SessionId`（或 CookieId）識別
- 會員購物車使用 `UserId` 識別
- 登入成功後執行 **MergeCart(sessionId → userId)**：
  - 同商品存在 → 數量相加但不超過庫存
  - 合併後清除 session cart

### Key Entities (MVP subset)
- Category: `Name` 必填；`Description` optional
- Product: `Name/Price/Stock/CategoryId/IsActive` 必填；`ImageUrl` optional
- Order: 只需基本收件欄位（姓名/電話/地址），不做物流 API
- ApplicationUser: 註冊必填 `Email/Password/FullName/PhoneNumber`，地址不強制

### OrderStatus Enum (MVP)
```csharp
public enum OrderStatus
{
    Pending,     // 待處理
    Shipped,     // 已出貨
    Completed,   // 已完成
    Cancelled    // 已取消
}
```

### Concurrency Strategy (庫存防超賣)
- 優先採 **RowVersion 樂觀併發**
- 下單流程必須交易包裹（Order + Stock + Cart clear)
- 如需更強「單 SQL 扣庫存」則切原子更新

---

## API / Routes

### Frontend Routes (客戶/訪客)
> Cart 允許訪客使用，因此不需登入。

| Method | Route | Controller | Action | Auth |
|--------|-------|------------|--------|------|
| GET | `/` | Home | Index | ❌ |
| GET | `/Products` | Products | Index | ❌ |
| GET | `/Products/{id}` | Products | Details | ❌ |
| GET | `/Products?categoryId={id}` | Products | Index | ❌ |
| GET | `/Products/Search?q=` | Products | Search | ❌ |
| GET | `/Cart` | Cart | Index | ❌ |
| POST | `/Cart/Add` | Cart | AddItem | ❌ |
| POST | `/Cart/Update` | Cart | UpdateQuantity | ❌ |
| POST | `/Cart/Remove/{id}` | Cart | RemoveItem | ❌ |
| GET | `/Checkout` | Checkout | Index | ✅ |
| POST | `/Checkout/Confirm` | Checkout | ConfirmOrder | ✅ |
| GET | `/Orders` | Orders | Index | ✅ |
| GET | `/Orders/{id}` | Orders | Details | ✅ |

### Backend Routes (後台管理)

| Method | Route | Controller | Action | Auth |
|--------|-------|------------|--------|------|
| GET | `/Admin/Products` | Admin/Products | Index | ✅ Admin |
| GET | `/Admin/Products/Create` | Admin/Products | Create | ✅ Admin |
| POST | `/Admin/Products/Create` | Admin/Products | Create | ✅ Admin |
| GET | `/Admin/Products/Edit/{id}` | Admin/Products | Edit | ✅ Admin |
| POST | `/Admin/Products/Edit/{id}` | Admin/Products | Edit | ✅ Admin |
| POST | `/Admin/Products/Delete/{id}` | Admin/Products | Delete/Deactivate | ✅ Admin |
| GET | `/Admin/Categories` | Admin/Categories | Index | ✅ Admin |
| GET | `/Admin/Categories/Create` | Admin/Categories | Create | ✅ Admin |
| POST | `/Admin/Categories/Create` | Admin/Categories | Create | ✅ Admin |
| POST | `/Admin/Categories/Delete/{id}` | Admin/Categories | Delete | ✅ Admin |
| GET | `/Admin/Orders` | Admin/Orders | Index | ✅ Admin |
| GET | `/Admin/Orders/{id}` | Admin/Orders | Details | ✅ Admin |
| POST | `/Admin/Orders/{id}/UpdateStatus` | Admin/Orders | UpdateStatus | ✅ Admin *(Optional)* |

---

## Key Workflows (with Service Interfaces)

### Workflow 1: Browse Products → Add to Cart → Checkout → Place Order

**Controllers**
- ProductsController
- CartController
- CheckoutController
- OrdersController

**Primary services / interfaces**
```csharp
public interface IProductService
{
    Task<PagedResult<ProductDto>> GetActiveProductsAsync(int page, int pageSize, int? categoryId);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<PagedResult<ProductDto>> SearchAsync(string q, int page, int pageSize);
}

public interface ICartService
{
    Task<CartDto> GetCartAsync(string? userId, string sessionId);
    Task AddItemAsync(string? userId, string sessionId, int productId, int qty);
    Task UpdateQuantityAsync(string? userId, string sessionId, int cartItemId, int qty);
    Task RemoveItemAsync(string? userId, string sessionId, int cartItemId);
    Task MergeCartAsync(string sessionId, string userId);
    Task ClearCartAsync(string userId);
}

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
    Task<IReadOnlyList<OrderSummaryDto>> GetMyOrdersAsync(string userId);
    Task<OrderDto?> GetOrderDetailAsync(string userId, int orderId);
}
```

**DTO/VM flow**
- ProductDto → Products/Index VM、Products/Details VM  
- CartDto → Cart/Index VM、Checkout/Index VM  
- CreateOrderDto (Checkout form) → OrderDto → Orders/Details VM

**Sequence**
```mermaid
sequenceDiagram
    participant U as Guest/Member
    participant PC as ProductsController
    participant PS as ProductService
    participant CC as CartController
    participant CS as CartService
    participant CKC as CheckoutController
    participant OS as OrderService
    participant DB as Database

    U->>PC: GET /Products
    PC->>PS: GetActiveProducts(page, size, category)
    PS->>DB: SELECT Products (paged, active)
    DB-->>PS: Product[]
    PS-->>PC: ProductDto[]
    PC-->>U: Render list

    U->>CC: POST /Cart/Add(productId, qty)
    CC->>CS: AddItem(userId?, sessionId, productId, qty)
    CS->>DB: Upsert Cart + CartItem
    DB-->>CS: OK
    CS-->>CC: CartDto
    CC-->>U: Redirect /Cart

    U->>CKC: GET /Checkout
    CKC->>CS: GetCart(userId, sessionId)
    CS->>DB: SELECT Cart + Items
    DB-->>CS: CartDto
    CS-->>CKC: CartDto
    CKC-->>U: Render checkout

    U->>CKC: POST /Checkout/Confirm(form)
    CKC->>OS: CreateOrder(CreateOrderDto)
    OS->>DB: BEGIN TX
    OS->>DB: Validate stock (RowVersion/atomic)
    OS->>DB: UPDATE Product.Stock
    OS->>DB: INSERT Order + OrderItems (snapshots)
    OS->>DB: DELETE CartItems
    OS->>DB: COMMIT
    DB-->>OS: OrderDto
    OS-->>CKC: OrderDto
    CKC-->>U: Redirect /Orders/{id}
```

---

### Workflow 2: Guest Cart → Login → Merge Cart

**Controllers**
- AccountController (Login)
- CartController (redirect)

**Service**
- ICartService.MergeCartAsync(sessionId, userId)

**Rules**
- 同商品數量相加上限為庫存
- 合併後清除 session cart

```mermaid
sequenceDiagram
    participant G as Guest
    participant AC as AccountController
    participant CS as CartService
    participant DB as Database

    G->>AC: POST /Account/Login
    AC-->>G: Login success, get userId
    AC->>CS: MergeCart(sessionId, userId)
    CS->>DB: Load session cart + member cart
    CS->>DB: Merge items (cap by stock)
    CS->>DB: Delete session cart
    DB-->>CS: OK
    CS-->>AC: OK
    AC-->>G: Redirect back to Checkout/Cart
```

---

### Workflow 3: Admin Category/Product CRUD

**Controllers**
- Admin/CategoriesController
- Admin/ProductsController

**Services**
- IProductService (Create/Update/Deactivate)
- ICategoryService（可選；若不拆服務，分類可由 Repository + Controller 處理）

**DTOs**
- UpsertCategoryDto
- UpsertProductDto

```mermaid
sequenceDiagram
    participant A as Admin
    participant APC as Admin/ProductsController
    participant PS as ProductService
    participant DB as Database

    A->>APC: POST /Admin/Products/Create(form)
    APC->>PS: CreateProduct(UpsertProductDto)
    PS->>DB: INSERT Product(IsActive=true)
    DB-->>PS: ProductDto
    PS-->>APC: ProductDto
    APC-->>A: Redirect /Admin/Products
```

---

### Workflow 4: Member Order List / Detail

**Controllers**
- OrdersController

**Service**
- IOrderService.GetMyOrdersAsync(userId)
- IOrderService.GetOrderDetailAsync(userId, orderId)

**Rule**
- 必須做 ownership check，只能看自己的訂單

---

## Testing Strategy

### Unit Tests (Application/Domain)
- Coverage ≥ 80%
- 必測：
  - ProductService: list/filter/search/details
  - CartService: add/update/remove/merge/total
  - OrderService: createOrder、stock validation、order no uniqueness
  - Concurrency handling（RowVersion conflict）

### Integration Tests (Web)
- WebApplicationFactory + InMemory/SQLite
- 必測流程：
  - Guest add cart → cart page ok
  - Guest login → cart merge ok
  - Checkout requires auth
  - Stock insufficient blocks order
  - Admin create product → frontend visible
  - Admin UpdateStatus *(Optional)*

### E2E (optional later)
- Playwright/Selenium happy path

---

## Migration & Seed Strategy

### EF Core Migrations
```sh
dotnet ef migrations add InitialCreate --project src/eCommerce.Infrastructure --startup-project src/eCommerce.Web
dotnet ef database update --project src/eCommerce.Infrastructure --startup-project src/eCommerce.Web
```

### Seed Data (Dev only)
- 開發環境 seed：
  - Category（3C、服飾）
  - Product（樣品）
  - Admin user（帳密放 secrets）

---

## Risks & Mitigations

### 1. 超賣風險
- RowVersion 樂觀併發 + 捕 DbUpdateConcurrencyException
- 需要時切原子 SQL 扣庫存
- 併發整合測試

### 2. 訪客購物車遺失
- SessionId/CookieId 綁 cart
- 登入後 merge
- 顯示明確提示與留存流程

### 3. 交易中斷
- Transaction 包 Order/Stock/Cart clear
- rollback + logger

### 4. 資安漏洞
- AntiForgeryToken + ValidateAntiForgeryToken
- Razor 預設 encode
- EF Core 防 SQLi
- Admin role 授權

### 5. 覆蓋率不足
- CI gate 覆蓋率不足不合併
- Review 檢查 tests

### 6. 效能瓶頸
- 分頁/AsNoTracking
- 避免 N+1（Include/Projection）
- Order 列表索引（UserId, CreatedAt）

---

## Next Steps (Milestones)

1. **Sprint 0 - Skeleton**
   - 建 multi-project solution
   - EF Core + Identity + LocalDB
   - CI + Coverlet + test projects

2. **Sprint 1 - Catalog + Admin CRUD**
   - Category/Product entities + repos + services
   - Frontend list/details/filter/search
   - Admin category/product CRUD
   - Tests: ProductService + admin integration

3. **Sprint 2 - Cart + Merge**
   - Guest cart by SessionId
   - Add/update/remove
   - Login mergeCart
   - Tests: CartService unit + merge integration

4. **Sprint 3 - Checkout + Orders**
   - Checkout form + CreateOrder TX
   - Stock concurrency handling
   - Member orders list/detail
   - Tests: OrderService + checkout integration + concurrency

5. **Sprint 4 - Hardening**
   - Full happy-path integration
   - Security checks
   - Seed/admin setup doc
   - Release checklist

---

**Document Version**: 1.0.1  
**Status**: Draft - Ready for Tasks Decomposition
