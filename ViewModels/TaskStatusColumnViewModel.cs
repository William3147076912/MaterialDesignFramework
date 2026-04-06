using System.Collections.ObjectModel;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 项目详情看板中的任务状态列模型。
/// </summary>
public sealed class TaskStatusColumnViewModel
{
    /// <summary>
    /// 状态名，例如“进行中”。
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// 当前状态列主题色。
    /// </summary>
    public required string AccentHex { get; init; }

    /// <summary>
    /// 当前列归属的任务集合。
    /// </summary>
    public ObservableCollection<TaskItem> Tasks { get; } = [];
}
