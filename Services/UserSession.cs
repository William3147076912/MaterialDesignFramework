using MaterialDesignFramework.Infrastructure;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.Services;

/// <summary>
/// 表示当前登录会话，并对外暴露角色权限与用户展示字段。
/// </summary>
public sealed class UserSession : ObservableObject
{
    private UserProfile? _currentUser;

    /// <summary>
    /// 当前登录用户。更新时会联动刷新所有依赖属性。
    /// </summary>
    public UserProfile? CurrentUser
    {
        get => _currentUser;
        private set
        {
            if (SetProperty(ref _currentUser, value))
            {
                OnPropertyChanged(nameof(IsAuthenticated));
                OnPropertyChanged(nameof(DisplayName));
                OnPropertyChanged(nameof(RoleText));
                OnPropertyChanged(nameof(Initials));
                OnPropertyChanged(nameof(Email));
                OnPropertyChanged(nameof(Title));
                OnPropertyChanged(nameof(AccentBrush));
                OnPropertyChanged(nameof(CanManageProjects));
                OnPropertyChanged(nameof(CanManageTasks));
                OnPropertyChanged(nameof(CanManageSchedule));
                OnPropertyChanged(nameof(CanManageTeam));
                OnPropertyChanged(nameof(CanManageSettings));
            }
        }
    }

    /// <summary>
    /// 当前是否已认证。
    /// </summary>
    public bool IsAuthenticated => CurrentUser is not null;

    public string DisplayName => CurrentUser?.DisplayName ?? "未登录";

    public string RoleText => CurrentUser?.RoleText ?? "未分配角色";

    public string Initials => CurrentUser?.Initials ?? "--";

    public string Email => CurrentUser?.Email ?? string.Empty;

    public string Title => CurrentUser?.Title ?? string.Empty;

    public System.Windows.Media.Brush? AccentBrush => CurrentUser?.AccentBrush;

    public bool CanManageProjects => CurrentUser?.Role is UserRole.Admin or UserRole.Manager or UserRole.Designer;

    public bool CanManageTasks => CurrentUser?.Role is UserRole.Admin or UserRole.Manager or UserRole.Designer;

    public bool CanManageSchedule => CurrentUser?.Role is UserRole.Admin or UserRole.Manager;

    public bool CanManageTeam => CurrentUser?.Role is UserRole.Admin or UserRole.Manager;

    public bool CanManageSettings => CurrentUser?.Role is UserRole.Admin;

    /// <summary>
    /// 写入登录用户并触发相关绑定刷新。
    /// </summary>
    public void SignIn(UserProfile profile)
    {
        CurrentUser = profile;
    }

    /// <summary>
    /// 清空会话，回到未登录状态。
    /// </summary>
    public void SignOut()
    {
        CurrentUser = null;
    }
}
