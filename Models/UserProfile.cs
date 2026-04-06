using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 登录用户资料模型。
/// </summary>
public sealed class UserProfile
{
    /// <summary>
    /// 登录用户名。
    /// </summary>
    public required string UserName { get; init; }

    /// <summary>
    /// 登录密码（演示项目中明文存储）。
    /// </summary>
    public required string Password { get; init; }

    /// <summary>
    /// 展示姓名。
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// 职务名称。
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// 联系邮箱。
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// 角色枚举。
    /// </summary>
    public required UserRole Role { get; init; }

    /// <summary>
    /// 用户主题色十六进制值。
    /// </summary>
    public required string AccentHex { get; init; }

    /// <summary>
    /// 用户主题画刷。
    /// </summary>
    public Brush AccentBrush => BrushHelper.FromHex(AccentHex);

    /// <summary>
    /// 展示用姓名缩写。
    /// </summary>
    public string Initials
    {
        get
        {
            if (string.IsNullOrWhiteSpace(DisplayName))
            {
                return "--";
            }

            return DisplayName.Length >= 2 ? DisplayName[..2].ToUpperInvariant() : DisplayName.ToUpperInvariant();
        }
    }

    /// <summary>
    /// 本地化角色名称。
    /// </summary>
    public string RoleText => Role switch
    {
        UserRole.Admin => "系统管理员",
        UserRole.Manager => "项目经理",
        UserRole.Designer => "设计成员",
        _ => "访客"
    };
}
