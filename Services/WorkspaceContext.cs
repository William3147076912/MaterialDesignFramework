using MaterialDesignFramework.Infrastructure;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.Services;

/// <summary>
/// 跨页面共享的轻量上下文（例如当前选中项目）。
/// </summary>
public sealed class WorkspaceContext : ObservableObject
{
    private ProjectItem? _selectedProject;

    /// <summary>
    /// 当前选中的项目，用于列表页和详情页同步状态。
    /// </summary>
    public ProjectItem? SelectedProject
    {
        get => _selectedProject;
        set => SetProperty(ref _selectedProject, value);
    }
}
