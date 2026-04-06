using System.Collections.ObjectModel;
using System;
using System.Linq;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Services;
using MaterialDesignThemes.Wpf;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 主窗口总控 ViewModel，负责页面导航、全局搜索与用户信息展示。
/// </summary>
public sealed class MainViewModel : MaterialDesignFramework.Infrastructure.ObservableObject
{
    private string _searchText = string.Empty;
    private NavigationItemViewModel? _selectedNavigationItem;
    private PageViewModelBase _currentPage;
    private readonly RelayCommand _logoutCommand;

    /// <summary>
    /// 初始化页面实例、导航项与全局命令。
    /// </summary>
    public MainViewModel(WorkspaceStore store, WorkspaceContext context, UserSession session)
    {
        Store = store;
        Context = context;
        Session = session;

        DashboardPage = new DashboardViewModel(store);
        ProjectsPage = new ProjectsViewModel(store, context, session);
        ProjectDetailsPage = new ProjectDetailsViewModel(store, context, session);
        SchedulePage = new ScheduleViewModel(store, session);
        TeamPage = new TeamViewModel(store, session);
        SettingsPage = new SettingsViewModel(store, session);

        NavigationItems =
        [
            new NavigationItemViewModel { Label = "概览", IconKind = PackIconKind.HomeOutline, Page = DashboardPage },
            new NavigationItemViewModel { Label = "项目空间", IconKind = PackIconKind.FolderMultipleOutline, Page = ProjectsPage },
            new NavigationItemViewModel { Label = "项目详情", IconKind = PackIconKind.MonitorDashboard, Page = ProjectDetailsPage },
            new NavigationItemViewModel { Label = "日程排期", IconKind = PackIconKind.CalendarBlank, Page = SchedulePage },
            new NavigationItemViewModel { Label = "团队协作", IconKind = PackIconKind.AccountGroup, Page = TeamPage },
            new NavigationItemViewModel { Label = "系统设置", IconKind = PackIconKind.CogOutline, Page = SettingsPage }
        ];

        _currentPage = DashboardPage;
        _selectedNavigationItem = NavigationItems.First();

        CreateProjectCommand = new RelayCommand(CreateProject);
        _logoutCommand = new RelayCommand(RequestLogout);
    }

    /// <summary>
    /// 请求退出登录时触发，由 App 层决定后续窗口流程。
    /// </summary>
    public event EventHandler? LogoutRequested;

    public WorkspaceStore Store { get; }

    public WorkspaceContext Context { get; }

    public UserSession Session { get; }

    public DashboardViewModel DashboardPage { get; }

    public ProjectsViewModel ProjectsPage { get; }

    public ProjectDetailsViewModel ProjectDetailsPage { get; }

    public ScheduleViewModel SchedulePage { get; }

    public TeamViewModel TeamPage { get; }

    public SettingsViewModel SettingsPage { get; }

    public ObservableCollection<NavigationItemViewModel> NavigationItems { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                // 全局搜索词由壳层输入，当前页面自行决定如何筛选数据。
                CurrentPage.ApplySearch(_searchText);
            }
        }
    }

    public NavigationItemViewModel? SelectedNavigationItem
    {
        get => _selectedNavigationItem;
        set
        {
            if (SetProperty(ref _selectedNavigationItem, value) && value is not null)
            {
                CurrentPage = value.Page;
            }
        }
    }

    public PageViewModelBase CurrentPage
    {
        get => _currentPage;
        private set
        {
            if (SetProperty(ref _currentPage, value))
            {
                OnPropertyChanged(nameof(CurrentPageTitle));
                OnPropertyChanged(nameof(CurrentPageDescription));
                // 切页时立即应用当前搜索词，保持跨页搜索体验一致。
                value.ApplySearch(SearchText);
            }
        }
    }

    public string CurrentPageTitle => CurrentPage.Title;

    public string CurrentPageDescription => CurrentPage.Description;

    public RelayCommand CreateProjectCommand { get; }

    public RelayCommand LogoutCommand => _logoutCommand;

    public string CurrentUserName => Session.DisplayName;

    public string CurrentUserRole => Session.RoleText;

    public string CurrentUserEmail => Session.Email;

    public string CurrentUserInitials => Session.Initials;

    public System.Windows.Media.Brush? CurrentUserAccentBrush => Session.AccentBrush;

    public bool CanCreateProject => Session.CanManageProjects;

    /// <summary>
    /// 从任意页面跳转到项目空间并准备新建表单。
    /// </summary>
    private void CreateProject()
    {
        if (!CanCreateProject)
        {
            return;
        }

        SelectedNavigationItem = NavigationItems.First(item => item.Page == ProjectsPage);
        ProjectsPage.PrepareNewProject();
    }

    private void RequestLogout()
    {
        LogoutRequested?.Invoke(this, EventArgs.Empty);
    }
}
