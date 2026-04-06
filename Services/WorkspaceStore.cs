using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.Services;

/// <summary>
/// 工作区数据仓储：
/// 1) 负责本地 JSON 持久化；
/// 2) 维护可绑定集合；
/// 3) 在数据变化后自动保存并广播变更事件。
/// </summary>
public sealed class WorkspaceStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private bool _isLoading;

    /// <summary>
    /// 初始化仓储并加载本地数据。
    /// 若本地无数据则创建样例数据并立即落盘。
    /// </summary>
    public WorkspaceStore()
    {
        string appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AuroraWorkspace");

        Directory.CreateDirectory(appFolder);
        DataFilePath = Path.Combine(appFolder, "workspace-data.json");

        WorkspaceData data = Load() ?? SampleDataFactory.Create();
        ApplyData(data);

        if (!File.Exists(DataFilePath))
        {
            Save();
        }
    }

    /// <summary>
    /// 当仓储数据被修改并完成同步后触发。
    /// </summary>
    public event EventHandler? DataChanged;

    /// <summary>
    /// 本地数据文件路径。
    /// </summary>
    public string DataFilePath { get; }

    public ObservableCollection<ProjectItem> Projects { get; private set; } = [];

    public ObservableCollection<ScheduleItem> ScheduleItems { get; private set; } = [];

    public ObservableCollection<TeamMemberItem> TeamMembers { get; private set; } = [];

    public ObservableCollection<ActivityEntry> Activities { get; private set; } = [];

    /// <summary>
    /// 新增项目并写入活动流。
    /// </summary>
    public void AddProject(ProjectItem project)
    {
        Projects.Insert(0, project);
        AddActivity("新增项目", $"已创建项目“{project.Title}”。", project.AccentHex);
    }

    public void RemoveProject(ProjectItem project)
    {
        if (Projects.Remove(project))
        {
            AddActivity("删除项目", $"已移除项目“{project.Title}”。", "#FF8A65");
        }
    }

    /// <summary>
    /// 向指定项目新增任务并写入活动流。
    /// </summary>
    public void AddTask(ProjectItem project, TaskItem task)
    {
        project.Tasks.Insert(0, task);
        AddActivity("新增任务", $"项目“{project.Title}”新增任务“{task.Title}”。", task.AccentHex);
    }

    public void RemoveTask(ProjectItem project, TaskItem task)
    {
        if (project.Tasks.Remove(task))
        {
            AddActivity("删除任务", $"已从“{project.Title}”移除任务“{task.Title}”。", "#FF8A65");
        }
    }

    /// <summary>
    /// 新增日程并写入活动流。
    /// </summary>
    public void AddScheduleItem(ScheduleItem item)
    {
        ScheduleItems.Add(item);
        AddActivity("新增日程", $"“{item.Title}”已加入日程。", item.AccentHex);
    }

    public void RemoveScheduleItem(ScheduleItem item)
    {
        if (ScheduleItems.Remove(item))
        {
            AddActivity("删除日程", $"已删除日程“{item.Title}”。", "#FF8A65");
        }
    }

    /// <summary>
    /// 新增团队成员并写入活动流。
    /// </summary>
    public void AddTeamMember(TeamMemberItem member)
    {
        TeamMembers.Add(member);
        AddActivity("新增成员", $"团队已加入成员“{member.Name}”。", member.AccentHex);
    }

    public void RemoveTeamMember(TeamMemberItem member)
    {
        if (TeamMembers.Remove(member))
        {
            AddActivity("删除成员", $"已移除成员“{member.Name}”。", "#FF8A65");
        }
    }

    /// <summary>
    /// 以样例数据覆盖当前工作区，并保存到本地。
    /// </summary>
    public void ResetToSampleData()
    {
        ApplyData(SampleDataFactory.Create());
        Save();
        RaiseDataChanged();
    }

    /// <summary>
    /// 将当前内存中的工作区快照序列化到本地文件。
    /// </summary>
    public void Save()
    {
        WorkspaceData snapshot = new()
        {
            Projects = new ObservableCollection<ProjectItem>(Projects),
            ScheduleItems = new ObservableCollection<ScheduleItem>(ScheduleItems),
            TeamMembers = new ObservableCollection<TeamMemberItem>(TeamMembers),
            Activities = new ObservableCollection<ActivityEntry>(Activities)
        };

        string json = JsonSerializer.Serialize(snapshot, SerializerOptions);
        File.WriteAllText(DataFilePath, json);
    }

    /// <summary>
    /// 从本地文件加载工作区数据；文件不存在时返回空。
    /// </summary>
    private WorkspaceData? Load()
    {
        if (!File.Exists(DataFilePath))
        {
            return null;
        }

        string json = File.ReadAllText(DataFilePath);
        return JsonSerializer.Deserialize<WorkspaceData>(json, SerializerOptions);
    }

    /// <summary>
    /// 用新数据替换当前所有集合，并重建事件订阅关系。
    /// </summary>
    private void ApplyData(WorkspaceData data)
    {
        // 加载期间会有大量集合和属性变更，暂时屏蔽自动保存与外部通知。
        _isLoading = true;

        UnsubscribeCollections();

        Projects = data.Projects ?? [];
        ScheduleItems = data.ScheduleItems ?? [];
        TeamMembers = data.TeamMembers ?? [];
        Activities = data.Activities ?? [];

        foreach (ProjectItem project in Projects)
        {
            project.Tasks ??= [];
        }

        SubscribeCollections();

        _isLoading = false;
        RaiseDataChanged();
    }

    /// <summary>
    /// 在活动流头部插入一条系统活动记录。
    /// </summary>
    private void AddActivity(string title, string description, string accentHex)
    {
        Activities.Insert(0, new ActivityEntry
        {
            Title = title,
            Description = description,
            AccentHex = accentHex,
            Timestamp = DateTime.Now
        });
    }

    /// <summary>
    /// 订阅顶层集合与项级属性变化，确保任意变动都能触发持久化。
    /// </summary>
    private void SubscribeCollections()
    {
        Projects.CollectionChanged += ProjectsCollectionChanged;
        ScheduleItems.CollectionChanged += CollectionChanged;
        TeamMembers.CollectionChanged += CollectionChanged;
        Activities.CollectionChanged += CollectionChanged;

        SubscribeItems(Projects);
        SubscribeItems(ScheduleItems);
        SubscribeItems(TeamMembers);
        SubscribeItems(Activities);

        foreach (ProjectItem project in Projects)
        {
            project.Tasks.CollectionChanged += TaskCollectionChanged;
            SubscribeItems(project.Tasks);
        }
    }

    /// <summary>
    /// 解绑所有集合和项级事件，避免重复订阅与内存泄漏。
    /// </summary>
    private void UnsubscribeCollections()
    {
        Projects.CollectionChanged -= ProjectsCollectionChanged;
        ScheduleItems.CollectionChanged -= CollectionChanged;
        TeamMembers.CollectionChanged -= CollectionChanged;
        Activities.CollectionChanged -= CollectionChanged;

        UnsubscribeItems(Projects);
        UnsubscribeItems(ScheduleItems);
        UnsubscribeItems(TeamMembers);
        UnsubscribeItems(Activities);

        foreach (ProjectItem project in Projects)
        {
            project.Tasks.CollectionChanged -= TaskCollectionChanged;
            UnsubscribeItems(project.Tasks);
        }
    }

    /// <summary>
    /// 项目集合变化时，额外维护每个项目任务集合的订阅关系。
    /// </summary>
    private void ProjectsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            foreach (ProjectItem project in e.NewItems.OfType<ProjectItem>())
            {
                project.PropertyChanged += ItemPropertyChanged;
                project.Tasks.CollectionChanged += TaskCollectionChanged;
                SubscribeItems(project.Tasks);
            }
        }

        if (e.OldItems is not null)
        {
            foreach (ProjectItem project in e.OldItems.OfType<ProjectItem>())
            {
                project.PropertyChanged -= ItemPropertyChanged;
                project.Tasks.CollectionChanged -= TaskCollectionChanged;
                UnsubscribeItems(project.Tasks);
            }
        }

        OnStateMutated();
    }

    /// <summary>
    /// 任务集合变化时同步更新项级属性订阅。
    /// </summary>
    private void TaskCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            SubscribeItems(e.NewItems.OfType<INotifyPropertyChanged>());
        }

        if (e.OldItems is not null)
        {
            UnsubscribeItems(e.OldItems.OfType<INotifyPropertyChanged>());
        }

        OnStateMutated();
    }

    /// <summary>
    /// 通用集合变化处理：统一处理新增/移除项的属性订阅。
    /// </summary>
    private void CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            SubscribeItems(e.NewItems.OfType<INotifyPropertyChanged>());
        }

        if (e.OldItems is not null)
        {
            UnsubscribeItems(e.OldItems.OfType<INotifyPropertyChanged>());
        }

        OnStateMutated();
    }

    /// <summary>
    /// 批量订阅对象的 <see cref="INotifyPropertyChanged.PropertyChanged"/> 事件。
    /// </summary>
    private void SubscribeItems(System.Collections.IEnumerable items)
    {
        foreach (INotifyPropertyChanged item in items.OfType<INotifyPropertyChanged>())
        {
            item.PropertyChanged += ItemPropertyChanged;
        }
    }

    /// <summary>
    /// 批量取消对象属性事件订阅。
    /// </summary>
    private void UnsubscribeItems(System.Collections.IEnumerable items)
    {
        foreach (INotifyPropertyChanged item in items.OfType<INotifyPropertyChanged>())
        {
            item.PropertyChanged -= ItemPropertyChanged;
        }
    }

    /// <summary>
    /// 任意项属性变化后触发自动保存。
    /// </summary>
    private void ItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        // TimeText 是显示用派生属性，底层 Timestamp 变化时已触发过保存，这里无需重复保存。
        if (string.Equals(e.PropertyName, nameof(ActivityEntry.TimeText), StringComparison.Ordinal))
        {
            return;
        }

        OnStateMutated();
    }

    /// <summary>
    /// 统一处理状态变更：保存并通知 UI。
    /// </summary>
    private void OnStateMutated()
    {
        if (_isLoading)
        {
            return;
        }

        Save();
        RaiseDataChanged();
    }

    /// <summary>
    /// 安全触发数据变更通知。
    /// </summary>
    private void RaiseDataChanged()
    {
        DataChanged?.Invoke(this, EventArgs.Empty);
    }
}
