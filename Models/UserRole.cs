namespace MaterialDesignFramework.Models;

/// <summary>
/// 系统内置角色定义。
/// </summary>
public enum UserRole
{
    /// <summary>
    /// 系统管理员：拥有全部权限。
    /// </summary>
    Admin,
    /// <summary>
    /// 项目经理：可管理项目、任务、日程、团队。
    /// </summary>
    Manager,
    /// <summary>
    /// 设计成员：可管理项目与任务。
    /// </summary>
    Designer,
    /// <summary>
    /// 访客：只读权限。
    /// </summary>
    Viewer
}
