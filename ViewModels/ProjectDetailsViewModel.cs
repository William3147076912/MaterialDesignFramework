using System;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.Services;
using MaterialDesignThemes.Wpf;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 项目详情页 ViewModel：
/// 提供任务看板、统计卡片和状态/优先级图表。
/// </summary>
public sealed class ProjectDetailsViewModel : PageViewModelBase
{
    private readonly WorkspaceStore _store;
    private readonly WorkspaceContext _context;
    private readonly UserSession _session;
    private readonly RelayCommand<TaskItem> _advanceTaskCommand;
    private readonly RelayCommand<TaskItem> _rewindTaskCommand;
    private readonly RelayCommand<ProjectItem> _openProjectCommand;
    private ProjectItem? _selectedProject;
    private string _searchQuery = string.Empty;

    /// <summary>
    /// 任务状态流转顺序，供前进/回退命令复用。
    /// </summary>
    private static readonly string[] StatusFlow = ["待开始", "进行中", "联调中", "已完成"];

    /// <summary>
    /// 初始化看板列、命令以及跨页选中项目同步。
    /// </summary>
    public ProjectDetailsViewModel(WorkspaceStore store, WorkspaceContext context, UserSession session)
    {
        _store = store;
        _context = context;
        _session = session;

        _store.DataChanged += (_, _) => Refresh();
        _context.PropertyChanged += (_, _) =>
        {
            if (!ReferenceEquals(SelectedProject, _context.SelectedProject))
            {
                SelectedProject = _context.SelectedProject ?? _store.Projects.FirstOrDefault();
            }
        };

        StatusColumns =
        [
            new TaskStatusColumnViewModel { Title = "待开始", AccentHex = "#5B8CFF" },
            new TaskStatusColumnViewModel { Title = "进行中", AccentHex = "#7C4DFF" },
            new TaskStatusColumnViewModel { Title = "联调中", AccentHex = "#00B8A9" },
            new TaskStatusColumnViewModel { Title = "已完成", AccentHex = "#FF8A65" }
        ];

        _advanceTaskCommand = new RelayCommand<TaskItem>(AdvanceTask, CanMoveTask);
        _rewindTaskCommand = new RelayCommand<TaskItem>(RewindTask, CanMoveTask);
        _openProjectCommand = new RelayCommand<ProjectItem>(project => SelectedProject = project);

        SelectedProject = _context.SelectedProject ?? _store.Projects.FirstOrDefault();
        Refresh();
    }

    public override string Title => "项目详情";

    public override string Description => "查看项目详情、任务流转和核心统计图表。";

    public ObservableCollection<ProjectItem> Projects { get; } = [];

    public ObservableCollection<DashboardMetricCard> Metrics { get; } = [];

    public ObservableCollection<TaskStatusColumnViewModel> StatusColumns { get; }

    public ObservableCollection<ChartBarItem> StatusChartBars { get; } = [];

    public ObservableCollection<ChartBarItem> PriorityChartBars { get; } = [];

    public ProjectItem? SelectedProject
    {
        get => _selectedProject;
        set
        {
            if (SetProperty(ref _selectedProject, value))
            {
                _context.SelectedProject = value;
                Refresh();
            }
        }
    }

    public bool CanManageTasks => _session.CanManageTasks;

    public RelayCommand<TaskItem> AdvanceTaskCommand => _advanceTaskCommand;

    public RelayCommand<TaskItem> RewindTaskCommand => _rewindTaskCommand;

    public RelayCommand<ProjectItem> OpenProjectCommand => _openProjectCommand;

    /// <summary>
    /// 响应全局搜索并刷新当前页面数据。
    /// </summary>
    public override void ApplySearch(string query)
    {
        _searchQuery = query ?? string.Empty;
        Refresh();
    }

    /// <summary>
    /// 重建详情页所有可见数据（项目列表、看板列、统计和图表）。
    /// </summary>
    private void Refresh()
    {
        ProjectItem? current = SelectedProject;

        Projects.Clear();
        foreach (ProjectItem project in _store.Projects.OrderBy(project => project.Title))
        {
            Projects.Add(project);
        }

        // 直接写字段避免触发 SelectedProject setter 递归刷新。
        if (current is not null && Projects.Contains(current))
        {
            _selectedProject = current;
        }
        else if (_selectedProject is null && Projects.Count > 0)
        {
            _selectedProject = Projects[0];
        }

        OnPropertyChanged(nameof(SelectedProject));

        // 在一次刷新中先清空再重建，确保 UI 不残留旧筛选结果。
        foreach (TaskStatusColumnViewModel column in StatusColumns)
        {
            column.Tasks.Clear();
        }

        Metrics.Clear();
        StatusChartBars.Clear();
        PriorityChartBars.Clear();

        if (SelectedProject is null)
        {
            return;
        }

        var tasks = SelectedProject.Tasks
            .Where(task => string.IsNullOrWhiteSpace(_searchQuery) ||
                           task.Title.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase) ||
                           task.Assignee.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase) ||
                           task.Status.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (TaskStatusColumnViewModel column in StatusColumns)
        {
            foreach (TaskItem task in tasks.Where(task => task.Status == column.Title))
            {
                column.Tasks.Add(task);
            }
        }

        int total = tasks.Count;
        int completed = tasks.Count(task => task.IsCompleted || task.Status == "已完成");
        int inProgress = tasks.Count(task => task.Status == "进行中" || task.Status == "联调中");
        int overdue = tasks.Count(task => !task.IsCompleted && task.DueDate.Date < DateTime.Today);

        Metrics.Add(new DashboardMetricCard
        {
            Title = "完成度",
            Value = $"{SelectedProject.Completion}%",
            Caption = $"负责人：{SelectedProject.Owner}",
            AccentHex = SelectedProject.AccentHex,
            IconKind = PackIconKind.ChartArc
        });
        Metrics.Add(new DashboardMetricCard
        {
            Title = "任务总数",
            Value = total.ToString(),
            Caption = $"{completed} 项已完成",
            AccentHex = "#5B8CFF",
            IconKind = PackIconKind.FormatListChecks
        });
        Metrics.Add(new DashboardMetricCard
        {
            Title = "处理中",
            Value = inProgress.ToString(),
            Caption = "进行中与联调中任务",
            AccentHex = "#7C4DFF",
            IconKind = PackIconKind.ProgressClock
        });
        Metrics.Add(new DashboardMetricCard
        {
            Title = "已逾期",
            Value = overdue.ToString(),
            Caption = "需要优先跟进",
            AccentHex = "#FF8A65",
            IconKind = PackIconKind.AlertCircleOutline
        });

        PopulateStatusChart(tasks);
        PopulatePriorityChart(tasks);

        _advanceTaskCommand.RaiseCanExecuteChanged();
        _rewindTaskCommand.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// 构建“按状态”横向柱状图数据。
    /// </summary>
    private void PopulateStatusChart(System.Collections.Generic.List<TaskItem> tasks)
    {
        const double maxWidth = 220;
        int max = Math.Max(1, StatusFlow.Max(status => tasks.Count(task => task.Status == status)));

        foreach (string status in StatusFlow)
        {
            int count = tasks.Count(task => task.Status == status);
            StatusChartBars.Add(new ChartBarItem
            {
                Label = status,
                Value = count,
                Width = 48 + count / (double)max * maxWidth,
                AccentHex = status switch
                {
                    "待开始" => "#5B8CFF",
                    "进行中" => "#7C4DFF",
                    "联调中" => "#00B8A9",
                    _ => "#FF8A65"
                }
            });
        }
    }

    /// <summary>
    /// 构建“按优先级”横向柱状图数据。
    /// </summary>
    private void PopulatePriorityChart(System.Collections.Generic.List<TaskItem> tasks)
    {
        const double maxWidth = 220;
        string[] priorities = ["高", "中", "低"];
        int max = Math.Max(1, priorities.Max(priority => tasks.Count(task => task.Priority == priority)));

        foreach (string priority in priorities)
        {
            int count = tasks.Count(task => task.Priority == priority);
            PriorityChartBars.Add(new ChartBarItem
            {
                Label = $"{priority}优先级",
                Value = count,
                Width = 48 + count / (double)max * maxWidth,
                AccentHex = priority switch
                {
                    "高" => "#FF8A65",
                    "中" => "#5B8CFF",
                    _ => "#00B8A9"
                }
            });
        }
    }

    /// <summary>
    /// 任务状态前进一步，并同步完成标记与进度百分比。
    /// </summary>
    private void AdvanceTask(TaskItem? task)
    {
        if (task is null)
        {
            return;
        }

        int index = Array.IndexOf(StatusFlow, task.Status);
        if (index < 0 || index >= StatusFlow.Length - 1)
        {
            return;
        }

        task.Status = StatusFlow[index + 1];
        task.IsCompleted = task.Status == "已完成";
        task.Progress = task.Status switch
        {
            "待开始" => 10,
            "进行中" => 45,
            "联调中" => 80,
            _ => 100
        };

        Refresh();
    }

    /// <summary>
    /// 任务状态后退一步，并重算进度。
    /// </summary>
    private void RewindTask(TaskItem? task)
    {
        if (task is null)
        {
            return;
        }

        int index = Array.IndexOf(StatusFlow, task.Status);
        if (index <= 0)
        {
            return;
        }

        task.Status = StatusFlow[index - 1];
        task.IsCompleted = false;
        task.Progress = task.Status switch
        {
            "待开始" => 10,
            "进行中" => 45,
            "联调中" => 80,
            _ => task.Progress
        };

        Refresh();
    }

    /// <summary>
    /// 移动任务命令可执行条件：有权限、存在任务、存在选中项目。
    /// </summary>
    private bool CanMoveTask(TaskItem? task)
    {
        return _session.CanManageTasks && task is not null && SelectedProject is not null;
    }
}
