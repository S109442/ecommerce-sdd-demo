using eCommerce.Infrastructure.Identity;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;

namespace eCommerce.Infrastructure.Tests.Identity;

public class ApplicationUserTests
{
    [Fact]
    public void ApplicationUser_ShouldInheritFromIdentityUser()
    {
        // Arrange & Act
        var user = new ApplicationUser();

        // Assert
        user.Should().BeAssignableTo<IdentityUser>();
    }

    [Fact]
    public void ApplicationUser_ShouldHaveFullNameProperty()
    {
        // Arrange
        var user = new ApplicationUser();
        var expectedFullName = "張三";

        // Act
        user.FullName = expectedFullName;

        // Assert
        user.FullName.Should().Be(expectedFullName);
    }

    [Fact]
    public void ApplicationUser_ShouldHavePhoneNumberProperty()
    {
        // Arrange
        var user = new ApplicationUser();
        var expectedPhone = "0912345678";

        // Act
        user.PhoneNumber = expectedPhone;

        // Assert
        user.PhoneNumber.Should().Be(expectedPhone);
    }

    [Fact]
    public void ApplicationUser_ShouldHaveAddressProperty()
    {
        // Arrange
        var user = new ApplicationUser();
        var expectedAddress = "台北市信義區信義路五段7號";

        // Act
        user.Address = expectedAddress;

        // Assert
        user.Address.Should().Be(expectedAddress);
    }

    [Fact]
    public void ApplicationUser_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var user = new ApplicationUser();

        // Assert
        user.FullName.Should().NotBeNull();
        user.FullName.Should().Be(string.Empty);
    }
}