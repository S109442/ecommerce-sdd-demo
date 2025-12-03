using eCommerce.Infrastructure.Identity;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Web.Tests.Identity;

public class IdentityServiceRegistrationTests
{
    [Fact]
    public void ServiceProvider_ShouldResolveUserManager()
    {
        // Arrange
        var serviceCollection = new ServiceCollection();
        ConfigureTestServices(serviceCollection);
        var serviceProvider = serviceCollection.BuildServiceProvider();

        // Act
        var userManager = serviceProvider.GetService<UserManager<ApplicationUser>>();

        // Assert
        userManager.Should().NotBeNull();
    }

    [Fact]
    public void ServiceProvider_ShouldResolveSignInManager()
    {
        // Arrange
        var serviceCollection = new ServiceCollection();
        ConfigureTestServices(serviceCollection);
        var serviceProvider = serviceCollection.BuildServiceProvider();

        // Act
        var signInManager = serviceProvider.GetService<SignInManager<ApplicationUser>>();

        // Assert
        signInManager.Should().NotBeNull();
    }

    [Fact]
    public void IdentityOptions_ShouldHaveCorrectPasswordPolicy()
    {
        // Arrange
        var serviceCollection = new ServiceCollection();
        ConfigureTestServices(serviceCollection);
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<IdentityOptions>>().Value;

        // Assert
        options.Password.RequireDigit.Should().BeTrue();
        options.Password.RequiredLength.Should().Be(8);
    }

    private static void ConfigureTestServices(IServiceCollection services)
    {
        services.AddDbContext<eCommerce.Infrastructure.Data.ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("TestIdentityDb"));

        services.AddDefaultIdentity<ApplicationUser>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
        })
        .AddEntityFrameworkStores<eCommerce.Infrastructure.Data.ApplicationDbContext>();

        services.AddLogging();
        services.AddHttpContextAccessor();
    }
}