using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.Services;
using MaterialDesignThemes.Wpf;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 概览页 ViewModel：聚合项目、任务、日程和活动流的摘要视图。
/// </summary>
public sealed class DashboardViewModel : PageViewModelBase
{
    private readonly WorkspaceStore _store;
    private string _searchQuery = string.Empty;

    /// <summary>
    /// 绑定仓储并初始化问候语与当日日期展示。
    /// </summary>
    public DashboardViewModel(WorkspaceStore store)
    {
        _store = store;
        _store.DataChanged += (_, _) => Refresh();

        Greeting = DateTime.Now.Hour switch
        {
            < 11 => "早上好，欢迎回到 Aurora Workspace",
            < 18 => "下午好，欢迎回到 Aurora Workspace",
            _ => "晚上好，欢迎回到 Aurora Workspace"
        };
        TodayText = DateTime.Now.ToString("yyyy年M月d日 dddd", CultureInfo.GetCultureInfo("zh-CN"));

        Refresh();
    }

    public override string Title => "概览";

    public override string Description => "总览关键进度、近期任务和团队动态。";

    public string Greeting { get; }

    public string TodayText { get; }

    public string HeroTitle => "让项目、任务、团队和日程在一个真正可运营的工作台里流动起来。";

    public string HeroSubtitle => "现在这个首页已经连到了真实的数据服务，每个页面的改动都会自动同步到这里并保存到本地。";

    public int HeroProgress => _store.Projects.Count == 0 ? 0 : (int)Math.Round(_store.Projects.Average(project => project.Completion));

    public string HeroProgressText => $"当前项目平均完成度 {HeroProgress}%";

    public ObservableCollection<DashboardMetricCard> Metrics { get; } = [];

    public ObservableCollection<ProjectItem> HighlightProjects { get; } = [];

    public ObservableCollection<TaskItem> PriorityTasks { get; } = [];

    public ObservableCollection<ScheduleItem> UpcomingEvents { get; } = [];

    public ObservableCollection<ActivityEntry> RecentActivities { get; } = [];

    /// <summary>
    /// 响应全局搜索：更新关键字后刷新所有可视集合。
    /// </summary>
    public override void ApplySearch(string query)
    {
        _searchQuery = query ?? string.Empty;
        Refresh();
    }

    /// <summary>
    /// 重建首页所有展示集合，保证统计与列表来自同一时刻快照。
    /// </summary>
    private void Refresh()
    {
        Metrics.Clear();
        HighlightProjects.Clear();
        PriorityTasks.Clear();
        UpcomingEvents.Clear();
        RecentActivities.Clear();

        string query = _searchQuery.Trim();
        bool hasQuery = !string.IsNullOrWhiteSpace(query);

        var filteredProjects = _store.Projects
            .Where(project => !hasQuery || Contains(project.Title, query) || Contains(project.Owner, query) || Contains(project.Description, query))
            .ToList();

        var filteredTasks = filteredProjects
            .SelectMany(project => project.Tasks)
            .Where(task => !hasQuery || Contains(task.Title, query) || Contains(task.Assignee, query) || Contains(task.Status, query))
            .OrderBy(task => task.IsCompleted)
            .ThenBy(task => task.DueDate)
            .Take(5)
            .ToList();

        var filteredEvents = _store.ScheduleItems
            .Where(item => !hasQuery || Contains(item.Title, query) || Contains(item.Location, query) || Contains(item.Category, query))
            .OrderBy(item => item.Start)
            .Take(4)
            .ToList();

        var filteredActivities = _store.Activities
            .Where(activity => !hasQuery || Contains(activity.Title, query) || Contains(activity.Description, query))
            .OrderByDescending(activity => activity.Timestamp)
            .Take(4)
            .ToList();

        foreach (ProjectItem project in filteredProjects.OrderByDescending(project => project.Completion).Take(3))
        {
            HighlightProjects.Add(project);
        }

        foreach (TaskItem task in filteredTasks)
        {
            PriorityTasks.Add(task);
        }

        foreach (ScheduleItem item in filteredEvents)
        {
            UpcomingEvents.Add(item);
        }

        foreach (ActivityEntry activity in filteredActivities)
        {
            RecentActivities.Add(activity);
        }

        // 卡片统计默认基于全量数据，便于提供稳定全局视角。
        Metrics.Add(new DashboardMetricCard
        {
            Title = "活跃项目",
            Value = _store.Projects.Count.ToString(),
            Caption = $"{_store.Projects.Count(project => project.Priority == "高")} 个高优先级",
            AccentHex = "#5B8CFF",
            IconKind = PackIconKind.FolderMultipleOutline
        });
        Metrics.Add(new DashboardMetricCard
        {
            Title = "待办任务",
            Value = _store.Projects.SelectMany(project => project.Tasks).Count(task => !task.IsCompleted).ToString(),
            Caption = $"{_store.Projects.SelectMany(project => project.Tasks).Count(task => task.IsCompleted)} 项已完成",
            AccentHex = "#7C4DFF",
            IconKind = PackIconKind.FormatListChecks
        });
        Metrics.Add(new DashboardMetricCard
        {
            Title = "今日日程",
            Value = _store.ScheduleItems.Count(item => item.Start.Date == DateTime.Today).ToString(),
            Caption = "已按时间顺序自动整理",
            AccentHex = "#00B8A9",
            IconKind = PackIconKind.CalendarClock
        });
        Metrics.Add(new DashboardMetricCard
        {
            Title = "团队成员",
            Value = _store.TeamMembers.Count.ToString(),
            Caption = $"{_store.TeamMembers.Count(member => member.Status == "在线")} 人当前在线",
            AccentHex = "#FF8A65",
            IconKind = PackIconKind.AccountGroup
        });

        OnPropertyChanged(nameof(HeroProgress));
        OnPropertyChanged(nameof(HeroProgressText));
    }

    /// <summary>
    /// 忽略大小写的包含判断。
    /// </summary>
    private static bool Contains(string? source, string query)
    {
        return source?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false;
    }
}
