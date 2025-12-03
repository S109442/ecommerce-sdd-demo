using eCommerce.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure.Tests.Data;

public class ApplicationDbContextTests
{
    [Fact]
    public void ApplicationDbContext_ShouldBeCreated_WithInMemoryDatabase()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
            .Options;

        // Act
        using var context = new ApplicationDbContext(options);

        // Assert
        context.Should().NotBeNull();
        context.Database.Should().NotBeNull();
        context.Database.IsInMemory().Should().BeTrue();
    }

    [Fact]
    public void ApplicationDbContext_ShouldEnsureCreated_Successfully()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
            .Options;

        // Act
        using var context = new ApplicationDbContext(options);
        var created = context.Database.EnsureCreated();

        // Assert
        created.Should().BeTrue();
    }

    [Fact]
    public async Task ApplicationDbContext_ShouldSaveChanges_WithoutEntities()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
            .Options;

        // Act
        using var context = new ApplicationDbContext(options);
        var result = await context.SaveChangesAsync();

        // Assert
        result.Should().Be(0); // 沒有 Entity 時應該回傳 0
    }
}