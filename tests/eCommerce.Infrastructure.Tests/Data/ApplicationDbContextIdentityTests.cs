using eCommerce.Infrastructure.Data;
using eCommerce.Infrastructure.Identity;
using FluentAssertions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure.Tests.Data;

public class ApplicationDbContextIdentityTests
{
    [Fact]
    public void ApplicationDbContext_ShouldInheritFromIdentityDbContext()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
            .Options;

        // Act
        using var context = new ApplicationDbContext(options);

        // Assert
        context.Should().BeAssignableTo<IdentityDbContext<ApplicationUser>>();
    }

    [Fact]
    public async Task ApplicationDbContext_ShouldAddAndRetrieveApplicationUser()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
            .Options;

        var testUser = new ApplicationUser
        {
            UserName = "testuser@example.com",
            Email = "testuser@example.com",
            FullName = "測試使用者",
            PhoneNumber = "0912345678",
            Address = "台北市信義區"
        };

        // Act
        using (var context = new ApplicationDbContext(options))
        {
            context.Users.Add(testUser);
            await context.SaveChangesAsync();
        }

        // Assert
        using (var context = new ApplicationDbContext(options))
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == testUser.UserName);
            user.Should().NotBeNull();
            user!.FullName.Should().Be("測試使用者");
            user.PhoneNumber.Should().Be("0912345678");
            user.Address.Should().Be("台北市信義區");
        }
    }
}