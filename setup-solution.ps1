# 建立資料夾
New-Item -ItemType Directory -Force -Path src, tests

# 建立 Solution
dotnet new sln -n eCommerce

# 建立主專案
dotnet new classlib -n eCommerce.Domain -o src/eCommerce.Domain -f net8.0
dotnet new classlib -n eCommerce.Application -o src/eCommerce.Application -f net8.0
dotnet new classlib -n eCommerce.Infrastructure -o src/eCommerce.Infrastructure -f net8.0
dotnet new mvc -n eCommerce.Web -o src/eCommerce.Web -f net8.0

# 建立測試專案
dotnet new xunit -n eCommerce.Application.Tests -o tests/eCommerce.Application.Tests -f net8.0
dotnet new xunit -n eCommerce.Infrastructure.Tests -o tests/eCommerce.Infrastructure.Tests -f net8.0
dotnet new xunit -n eCommerce.Web.Tests -o tests/eCommerce.Web.Tests -f net8.0

# 加入專案到 Solution
dotnet sln add src/eCommerce.Domain/eCommerce.Domain.csproj
dotnet sln add src/eCommerce.Application/eCommerce.Application.csproj
dotnet sln add src/eCommerce.Infrastructure/eCommerce.Infrastructure.csproj
dotnet sln add src/eCommerce.Web/eCommerce.Web.csproj
dotnet sln add tests/eCommerce.Application.Tests/eCommerce.Application.Tests.csproj
dotnet sln add tests/eCommerce.Infrastructure.Tests/eCommerce.Infrastructure.Tests.csproj
dotnet sln add tests/eCommerce.Web.Tests/eCommerce.Web.Tests.csproj

# 設定專案依賴
dotnet add src/eCommerce.Application/eCommerce.Application.csproj reference src/eCommerce.Domain/eCommerce.Domain.csproj
dotnet add src/eCommerce.Infrastructure/eCommerce.Infrastructure.csproj reference src/eCommerce.Domain/eCommerce.Domain.csproj
dotnet add src/eCommerce.Infrastructure/eCommerce.Infrastructure.csproj reference src/eCommerce.Application/eCommerce.Application.csproj
dotnet add src/eCommerce.Web/eCommerce.Web.csproj reference src/eCommerce.Application/eCommerce.Application.csproj
dotnet add src/eCommerce.Web/eCommerce.Web.csproj reference src/eCommerce.Infrastructure/eCommerce.Infrastructure.csproj

dotnet add tests/eCommerce.Application.Tests/eCommerce.Application.Tests.csproj reference src/eCommerce.Application/eCommerce.Application.csproj
dotnet add tests/eCommerce.Infrastructure.Tests/eCommerce.Infrastructure.Tests.csproj reference src/eCommerce.Infrastructure/eCommerce.Infrastructure.csproj
dotnet add tests/eCommerce.Web.Tests/eCommerce.Web.Tests.csproj reference src/eCommerce.Web/eCommerce.Web.csproj

# 安裝測試套件
dotnet add tests/eCommerce.Application.Tests package Moq
dotnet add tests/eCommerce.Application.Tests package FluentAssertions
dotnet add tests/eCommerce.Infrastructure.Tests package Moq
dotnet add tests/eCommerce.Infrastructure.Tests package FluentAssertions
dotnet add tests/eCommerce.Web.Tests package Moq
dotnet add tests/eCommerce.Web.Tests package FluentAssertions
dotnet add tests/eCommerce.Web.Tests package Microsoft.AspNetCore.Mvc.Testing

# 清理預設檔案
Remove-Item src/eCommerce.Domain/Class1.cs -ErrorAction SilentlyContinue
Remove-Item src/eCommerce.Application/Class1.cs -ErrorAction SilentlyContinue
Remove-Item src/eCommerce.Infrastructure/Class1.cs -ErrorAction SilentlyContinue
Remove-Item tests/eCommerce.Application.Tests/UnitTest1.cs -ErrorAction SilentlyContinue
Remove-Item tests/eCommerce.Infrastructure.Tests/UnitTest1.cs -ErrorAction SilentlyContinue
Remove-Item tests/eCommerce.Web.Tests/UnitTest1.cs -ErrorAction SilentlyContinue

# 驗證建置
Write-Host "Building solution..." -ForegroundColor Green
dotnet build eCommerce.sln

Write-Host "`nSolution setup completed!" -ForegroundColor Green
Write-Host "Run 'dotnet test' to verify test projects." -ForegroundColor Yellow