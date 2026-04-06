using System;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.Services;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 项目空间页 ViewModel：
/// 负责项目/任务的增删、筛选，以及与项目详情页的选中状态同步。
/// </summary>
public sealed class ProjectsViewModel : PageViewModelBase
{
    private readonly WorkspaceStore _store;
    private readonly WorkspaceContext _context;
    private readonly UserSession _session;
    private readonly RelayCommand _addProjectCommand;
    private readonly RelayCommand _addTaskCommand;
    private readonly RelayCommand<ProjectItem> _removeProjectCommand;
    private readonly RelayCommand<TaskItem> _removeTaskCommand;
    private ProjectItem? _selectedProject;
    private string _searchQuery = string.Empty;
    private string _projectTitle = string.Empty;
    private string _projectOwner = string.Empty;
    private string _projectDescription = string.Empty;
    private string _projectStage = "规划中";
    private string _projectPriority = "中";
    private string _projectAccentHex = "#5B8CFF";
    private string _taskTitle = string.Empty;
    private string _taskAssignee = string.Empty;
    private string _taskStatus = "进行中";
    private string _taskPriority = "中";
    private DateTime _taskDueDate = DateTime.Today.AddDays(2).AddHours(18);
    private string _taskAccentHex = "#7C4DFF";

    /// <summary>
    /// 初始化可选项、命令与首屏数据。
    /// </summary>
    public ProjectsViewModel(WorkspaceStore store, WorkspaceContext context, UserSession session)
    {
        _store = store;
        _context = context;
        _session = session;
        _store.DataChanged += (_, _) => Refresh();

        PriorityOptions = ["高", "中", "低"];
        StageOptions = ["规划中", "执行中", "维护中", "已完成"];
        StatusOptions = ["待开始", "进行中", "联调中", "已完成"];
        AccentPalette = AccentPaletteCatalog.CreatePalette();

        _addProjectCommand = new RelayCommand(AddProject, CanAddProject);
        _addTaskCommand = new RelayCommand(AddTask, CanAddTask);
        _removeProjectCommand = new RelayCommand<ProjectItem>(RemoveProject, project => CanManageProjects && project is not null);
        _removeTaskCommand = new RelayCommand<TaskItem>(RemoveTask, task => CanManageTasks && task is not null);

        Refresh();
        SelectedProject = VisibleProjects.FirstOrDefault();
    }

    public override string Title => "项目空间";

    public override string Description => "管理项目、维护描述，并在每个项目下继续拆分任务。";

    public ObservableCollection<ProjectItem> VisibleProjects { get; } = [];

    public ObservableCollection<TaskItem> VisibleTasks { get; } = [];

    public ObservableCollection<string> PriorityOptions { get; }

    public ObservableCollection<string> StageOptions { get; }

    public ObservableCollection<string> StatusOptions { get; }

    public ObservableCollection<AccentOption> AccentPalette { get; }

    public bool CanManageProjects => _session.CanManageProjects;

    public bool CanManageTasks => _session.CanManageTasks;

    public ProjectItem? SelectedProject
    {
        get => _selectedProject;
        set
        {
            if (SetProperty(ref _selectedProject, value))
            {
                _context.SelectedProject = value;
                RefreshTasks();
                _addTaskCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ProjectTitle
    {
        get => _projectTitle;
        set
        {
            if (SetProperty(ref _projectTitle, value))
            {
                _addProjectCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ProjectOwner
    {
        get => _projectOwner;
        set => SetProperty(ref _projectOwner, value);
    }

    public string ProjectDescription
    {
        get => _projectDescription;
        set => SetProperty(ref _projectDescription, value);
    }

    public string ProjectStage
    {
        get => _projectStage;
        set => SetProperty(ref _projectStage, value);
    }

    public string ProjectPriority
    {
        get => _projectPriority;
        set => SetProperty(ref _projectPriority, value);
    }

    public string ProjectAccentHex
    {
        get => _projectAccentHex;
        set => SetProperty(ref _projectAccentHex, value);
    }

    public string TaskTitle
    {
        get => _taskTitle;
        set
        {
            if (SetProperty(ref _taskTitle, value))
            {
                _addTaskCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string TaskAssignee
    {
        get => _taskAssignee;
        set => SetProperty(ref _taskAssignee, value);
    }

    public string TaskStatus
    {
        get => _taskStatus;
        set => SetProperty(ref _taskStatus, value);
    }

    public string TaskPriority
    {
        get => _taskPriority;
        set => SetProperty(ref _taskPriority, value);
    }

    public DateTime TaskDueDate
    {
        get => _taskDueDate;
        set => SetProperty(ref _taskDueDate, value);
    }

    public string TaskAccentHex
    {
        get => _taskAccentHex;
        set => SetProperty(ref _taskAccentHex, value);
    }

    public RelayCommand AddProjectCommand => _addProjectCommand;

    public RelayCommand AddTaskCommand => _addTaskCommand;

    public RelayCommand<ProjectItem> RemoveProjectCommand => _removeProjectCommand;

    public RelayCommand<TaskItem> RemoveTaskCommand => _removeTaskCommand;

    /// <summary>
    /// 应用全局搜索词并刷新项目与任务列表。
    /// </summary>
    public override void ApplySearch(string query)
    {
        _searchQuery = query ?? string.Empty;
        Refresh();
    }

    /// <summary>
    /// 清空新建项目表单，回到默认值。
    /// </summary>
    public void PrepareNewProject()
    {
        ProjectTitle = string.Empty;
        ProjectOwner = string.Empty;
        ProjectDescription = string.Empty;
        ProjectStage = "规划中";
        ProjectPriority = "中";
        ProjectAccentHex = "#5B8CFF";
    }

    /// <summary>
    /// 创建项目并写入仓储，随后将新项目设为当前选中项。
    /// </summary>
    private void AddProject()
    {
        ProjectItem project = new()
        {
            Title = ProjectTitle.Trim(),
            Owner = string.IsNullOrWhiteSpace(ProjectOwner) ? "未分配" : ProjectOwner.Trim(),
            Description = string.IsNullOrWhiteSpace(ProjectDescription) ? "待补充项目描述" : ProjectDescription.Trim(),
            Stage = ProjectStage,
            Priority = ProjectPriority,
            AccentHex = ProjectAccentHex,
            Completion = 10
        };

        _store.AddProject(project);
        PrepareNewProject();
        SelectedProject = project;
    }

    /// <summary>
    /// 新建项目可执行条件：有权限且标题不为空。
    /// </summary>
    private bool CanAddProject()
    {
        return CanManageProjects && !string.IsNullOrWhiteSpace(ProjectTitle);
    }

    /// <summary>
    /// 外部调用入口：将指定项目切换为当前上下文。
    /// </summary>
    public void OpenSelectedProject(ProjectItem? project)
    {
        if (project is not null)
        {
            SelectedProject = project;
        }
    }

    /// <summary>
    /// 删除项目并回退到首个可见项目。
    /// </summary>
    private void RemoveProject(ProjectItem? project)
    {
        if (project is null)
        {
            return;
        }

        _store.RemoveProject(project);
        SelectedProject = VisibleProjects.FirstOrDefault();
    }

    /// <summary>
    /// 向当前项目新增任务。
    /// </summary>
    private void AddTask()
    {
        if (SelectedProject is null)
        {
            return;
        }

        TaskItem task = new()
        {
            Title = TaskTitle.Trim(),
            Assignee = string.IsNullOrWhiteSpace(TaskAssignee) ? "未分配" : TaskAssignee.Trim(),
            Status = TaskStatus,
            Priority = TaskPriority,
            DueDate = TaskDueDate,
            AccentHex = TaskAccentHex,
            Progress = TaskStatus == "已完成" ? 100 : 35,
            IsCompleted = TaskStatus == "已完成"
        };

        _store.AddTask(SelectedProject, task);

        TaskTitle = string.Empty;
        TaskAssignee = string.Empty;
        TaskStatus = "进行中";
        TaskPriority = "中";
        TaskDueDate = DateTime.Today.AddDays(2).AddHours(18);
        TaskAccentHex = "#7C4DFF";
    }

    /// <summary>
    /// 新建任务可执行条件：有权限、已选中项目且标题不为空。
    /// </summary>
    private bool CanAddTask()
    {
        return CanManageTasks && SelectedProject is not null && !string.IsNullOrWhiteSpace(TaskTitle);
    }

    /// <summary>
    /// 删除当前项目下的任务。
    /// </summary>
    private void RemoveTask(TaskItem? task)
    {
        if (SelectedProject is null || task is null)
        {
            return;
        }

        _store.RemoveTask(SelectedProject, task);
    }

    /// <summary>
    /// 按搜索词和排序规则重建可见项目列表，并维护选中状态。
    /// </summary>
    private void Refresh()
    {
        ProjectItem? current = SelectedProject;
        VisibleProjects.Clear();

        var projects = _store.Projects
            .Where(project => Matches(project))
            .OrderByDescending(project => project.Priority == "高")
            .ThenBy(project => project.Title);

        foreach (ProjectItem project in projects)
        {
            VisibleProjects.Add(project);
        }

        SelectedProject = current is not null && VisibleProjects.Contains(current)
            ? current
            : VisibleProjects.FirstOrDefault();

        RefreshTasks();
    }

    /// <summary>
    /// 根据当前选中项目与搜索词重建任务列表。
    /// </summary>
    private void RefreshTasks()
    {
        VisibleTasks.Clear();

        if (SelectedProject is null)
        {
            return;
        }

        var tasks = SelectedProject.Tasks
            .Where(task => string.IsNullOrWhiteSpace(_searchQuery) || Matches(task))
            .OrderBy(task => task.IsCompleted)
            .ThenBy(task => task.DueDate);

        foreach (TaskItem task in tasks)
        {
            VisibleTasks.Add(task);
        }
    }

    /// <summary>
    /// 项目匹配规则：命中项目字段或其任一任务命中。
    /// </summary>
    private bool Matches(ProjectItem project)
    {
        if (string.IsNullOrWhiteSpace(_searchQuery))
        {
            return true;
        }

        return Contains(project.Title) || Contains(project.Owner) || Contains(project.Description) ||
               project.Tasks.Any(Matches);
    }

    /// <summary>
    /// 任务匹配规则：命中标题、执行人或状态。
    /// </summary>
    private bool Matches(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(_searchQuery))
        {
            return true;
        }

        return Contains(task.Title) || Contains(task.Assignee) || Contains(task.Status);
    }

    /// <summary>
    /// 忽略大小写的包含判断。
    /// </summary>
    private bool Contains(string? text)
    {
        return text?.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase) ?? false;
    }
}
