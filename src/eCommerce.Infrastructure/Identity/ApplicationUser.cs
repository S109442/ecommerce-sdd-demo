using Microsoft.AspNetCore.Identity;

namespace eCommerce.Infrastructure.Identity;

/// <summary>
/// 應用程式使用者實體，擴充 ASP.NET Core Identity 的 IdentityUser
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// 使用者全名
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// 聯絡地址
    /// </summary>
    public string? Address { get; set; }

    // 注意：PhoneNumber 已由 IdentityUser 提供，無需重複定義
}