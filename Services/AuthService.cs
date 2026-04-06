using System.Collections.Generic;
using System.Linq;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.Services;

/// <summary>
/// 提供演示账号认证能力。
/// </summary>
public sealed class AuthService
{
    private readonly List<UserProfile> _users =
    [
        new()
        {
            UserName = "admin",
            Password = "admin123",
            DisplayName = "方晨",
            Title = "系统管理员",
            Email = "admin@aurora.local",
            Role = UserRole.Admin,
            AccentHex = "#5B8CFF"
        },
        new()
        {
            UserName = "manager",
            Password = "manager123",
            DisplayName = "林然",
            Title = "项目经理",
            Email = "manager@aurora.local",
            Role = UserRole.Manager,
            AccentHex = "#7C4DFF"
        },
        new()
        {
            UserName = "designer",
            Password = "designer123",
            DisplayName = "顾棠",
            Title = "品牌设计师",
            Email = "designer@aurora.local",
            Role = UserRole.Designer,
            AccentHex = "#00B8A9"
        },
        new()
        {
            UserName = "viewer",
            Password = "viewer123",
            DisplayName = "访客用户",
            Title = "只读访客",
            Email = "viewer@aurora.local",
            Role = UserRole.Viewer,
            AccentHex = "#FF8A65"
        }
    ];

    /// <summary>
    /// 当前可登录的演示账号集合。
    /// </summary>
    public IReadOnlyList<UserProfile> Users => _users;

    /// <summary>
    /// 校验用户名密码并返回匹配的用户资料。
    /// </summary>
    /// <param name="userName">输入用户名。</param>
    /// <param name="password">输入密码。</param>
    /// <param name="profile">登录成功时输出用户信息。</param>
    /// <returns>认证通过返回 <see langword="true"/>。</returns>
    public bool TryLogin(string? userName, string? password, out UserProfile? profile)
    {
        profile = _users.FirstOrDefault(user =>
            string.Equals(user.UserName, userName?.Trim(), System.StringComparison.OrdinalIgnoreCase) &&
            user.Password == (password ?? string.Empty));

        return profile is not null;
    }
}
