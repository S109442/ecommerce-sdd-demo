# Copilot Chat Prompt Template (Spec-Driven Development)

> 用途：把 `.specify/specs/<feature>/tasks.md` 的單一 Task 轉成 **高命中 Copilot Chat prompt**。  
> 用法：每次做一個 Task，就複製此模板，填入括號中的內容後貼到 Copilot Chat。

---

## Prompt

你是 ASP.NET Core 8 MVC 電商專案的資深工程師，熟悉 Spec-Driven Development 與 TDD。  
我正在執行 tasks.md 的 **{T-xxx：Task 名稱}**。

**Goal：**  
{貼 tasks.md 的 Goal 原文}  
白話重述：{用一句話說明要 Copilot 交付什麼}  

**Files（必須產生/修改）：**
- {file path 1}
- {file path 2}
- {file path 3}

**Acceptance Criteria（請逐條符合）：**
1) {AC1 → 改寫成具體交付，例如：某類別要繼承誰、某設定放哪裡}  
2) {AC2}  
3) {AC3}  
…

**實作限制 / 架構要求（若 tasks / plan / constitution 有提）：**
- {限制 1，例如：DbContext 先不要加 DbSet、Migration 等 T-009}  
- {限制 2，例如：不可引入 CQRS/微服務、UI 必須繁中}  
- {限制 3}  

**約束來源（永遠要寫）：**
- `.specify/memory/constitution.md`（分層 / TDD / 命名 / 安全 / 品質門檻）  
- `.specify/specs/{feature}/spec.md`（技術棧 / MVP 範圍）  
- `.specify/specs/{feature}/plan.md`（若有指定做法）  
請勿偏離。

**請輸出：**
1. 需要的檔案 **完整內容** 或 **要新增/修改的程式碼片段**（請附路徑）。  
2. 若缺套件，請列出必須安裝的 **NuGet 套件與指令**（含版本）。  
3. 最後給我 **驗證步驟**（dotnet build / test / run 的檢查點）。  

---

## Optional Add‑ons（視情況加在 Prompt 後面）

### A. 先請 Copilot 產生 Task Prompt 再實作
> 當你不想自己改寫 AC/Goal 時用。

請先把下面 Task 原文轉成一段 **可直接貼到 Copilot Chat 的實作 prompt**，需包含：  
Goal / Files / Acceptance Criteria / 約束來源 / 請輸出格式。

Task 原文：  
{貼上 tasks.md 的整段 task}

---

### B. 反向限制（強烈建議）
> 用「不要做什麼」避免 Copilot 跑偏。

請注意：  
- 不要 {不該做的事 1}  
- 不要 {不該做的事 2}  
- 暫時不要 {不該提前做的事 3}  

---

### C. TDD 提醒
> 當該 Task 需要測試先行時加。

依 constitution 的 Test‑First 原則：  
請先給我 **Red 的測試檔案**（含路徑），再給我通過測試的最小實作（Green），最後必要重構建議（Refactor）。

---

## Example（示意）

你是 ASP.NET Core 8 MVC 電商專案的資深工程師，熟悉 Spec‑Driven Development 與 TDD。  
我正在執行 tasks.md 的 **T‑003：設定 ASP.NET Core Identity**。

Goal：  
整合 Identity 與 ApplicationUser，讓專案具備會員註冊/登入基礎能力。

Files（必須產生/修改）：
- src/eCommerce.Infrastructure/Identity/ApplicationUser.cs
- src/eCommerce.Web/Program.cs

Acceptance Criteria（請逐條符合）：
1) ApplicationUser 繼承 IdentityUser，新增 FullName、PhoneNumber、Address。  
2) Program.cs 註冊 AddDefaultIdentity<ApplicationUser> 並 AddEntityFrameworkStores<ApplicationDbContext>()。  
3) 密碼策略 RequireDigit=true、RequiredLength=8。  

約束來源：  
- constitution.md（分層/TDD/命名/安全）  
- spec.md（ASP.NET Core 8 + EF Core 8 + Identity）  
請勿偏離。

請輸出：  
1) 兩個檔案的完整內容（含 namespace/using）。  
2) 必要 NuGet 套件與安裝指令。  
3) 驗證步驟（build/test/run）。
