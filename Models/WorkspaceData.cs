using System.Collections.ObjectModel;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 工作区持久化数据快照模型。
/// </summary>
public sealed class WorkspaceData
{
    /// <summary>
    /// 项目集合。
    /// </summary>
    public ObservableCollection<ProjectItem> Projects { get; set; } = [];
    /// <summary>
    /// 日程集合。
    /// </summary>
    public ObservableCollection<ScheduleItem> ScheduleItems { get; set; } = [];
    /// <summary>
    /// 团队成员集合。
    /// </summary>
    public ObservableCollection<TeamMemberItem> TeamMembers { get; set; } = [];
    /// <summary>
    /// 活动流集合。
    /// </summary>
    public ObservableCollection<ActivityEntry> Activities { get; set; } = [];
}
