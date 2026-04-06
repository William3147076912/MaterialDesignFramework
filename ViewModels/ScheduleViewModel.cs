using System;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.Services;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 日程页 ViewModel，负责日程项增删和筛选。
/// </summary>
public sealed class ScheduleViewModel : PageViewModelBase
{
    private readonly WorkspaceStore _store;
    private readonly UserSession _session;
    private readonly RelayCommand _addEventCommand;
    private readonly RelayCommand<ScheduleItem> _removeEventCommand;
    private ScheduleItem? _selectedEvent;
    private string _searchQuery = string.Empty;
    private string _title = string.Empty;
    private string _location = string.Empty;
    private string _category = "会议";
    private string _notes = string.Empty;
    private DateTime _start = DateTime.Today.AddHours(10);
    private DateTime _end = DateTime.Today.AddHours(11);
    private string _accentHex = "#7C4DFF";

    /// <summary>
    /// 初始化日程选项与命令。
    /// </summary>
    public ScheduleViewModel(WorkspaceStore store, UserSession session)
    {
        _store = store;
        _session = session;
        _store.DataChanged += (_, _) => Refresh();

        CategoryOptions = ["会议", "评审", "提案", "提醒", "交付"];
        AccentPalette = AccentPaletteCatalog.CreatePalette();

        _addEventCommand = new RelayCommand(AddEvent, CanAddEvent);
        _removeEventCommand = new RelayCommand<ScheduleItem>(RemoveEvent, item => CanManageSchedule && item is not null);

        Refresh();
        SelectedEvent = VisibleItems.FirstOrDefault();
    }

    public override string Title => "日程排期";

    public override string Description => "维护会议、提醒、评审和交付时间，让节奏一目了然。";

    public ObservableCollection<ScheduleItem> VisibleItems { get; } = [];

    public ObservableCollection<string> CategoryOptions { get; }

    public ObservableCollection<AccentOption> AccentPalette { get; }

    public bool CanManageSchedule => _session.CanManageSchedule;

    public ScheduleItem? SelectedEvent
    {
        get => _selectedEvent;
        set => SetProperty(ref _selectedEvent, value);
    }

    public string TitleInput
    {
        get => _title;
        set
        {
            if (SetProperty(ref _title, value))
            {
                _addEventCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string LocationInput
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    public string CategoryInput
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public string NotesInput
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public DateTime StartInput
    {
        get => _start;
        set => SetProperty(ref _start, value);
    }

    public DateTime EndInput
    {
        get => _end;
        set => SetProperty(ref _end, value);
    }

    public string AccentHexInput
    {
        get => _accentHex;
        set => SetProperty(ref _accentHex, value);
    }

    public RelayCommand AddEventCommand => _addEventCommand;

    public RelayCommand<ScheduleItem> RemoveEventCommand => _removeEventCommand;

    /// <summary>
    /// 响应全局搜索词变化。
    /// </summary>
    public override void ApplySearch(string query)
    {
        _searchQuery = query ?? string.Empty;
        Refresh();
    }

    /// <summary>
    /// 新增日程；若结束时间早于开始时间则自动补正为开始后一小时。
    /// </summary>
    private void AddEvent()
    {
        ScheduleItem item = new()
        {
            Title = TitleInput.Trim(),
            Location = string.IsNullOrWhiteSpace(LocationInput) ? "待定地点" : LocationInput.Trim(),
            Category = CategoryInput,
            Notes = string.IsNullOrWhiteSpace(NotesInput) ? "待补充说明" : NotesInput.Trim(),
            Start = StartInput,
            End = EndInput <= StartInput ? StartInput.AddHours(1) : EndInput,
            AccentHex = AccentHexInput
        };

        _store.AddScheduleItem(item);

        TitleInput = string.Empty;
        LocationInput = string.Empty;
        CategoryInput = "会议";
        NotesInput = string.Empty;
        StartInput = DateTime.Today.AddHours(10);
        EndInput = DateTime.Today.AddHours(11);
        AccentHexInput = "#7C4DFF";

        SelectedEvent = item;
    }

    /// <summary>
    /// 新增日程可执行条件：有权限且标题不为空。
    /// </summary>
    private bool CanAddEvent()
    {
        return CanManageSchedule && !string.IsNullOrWhiteSpace(TitleInput);
    }

    /// <summary>
    /// 删除指定日程并重置选中项。
    /// </summary>
    private void RemoveEvent(ScheduleItem? item)
    {
        if (item is null)
        {
            return;
        }

        _store.RemoveScheduleItem(item);
        SelectedEvent = VisibleItems.FirstOrDefault();
    }

    /// <summary>
    /// 按搜索词与开始时间排序重建可见列表。
    /// </summary>
    private void Refresh()
    {
        ScheduleItem? current = SelectedEvent;
        VisibleItems.Clear();

        foreach (ScheduleItem item in _store.ScheduleItems
                     .Where(Matches)
                     .OrderBy(schedule => schedule.Start))
        {
            VisibleItems.Add(item);
        }

        SelectedEvent = current is not null && VisibleItems.Contains(current)
            ? current
            : VisibleItems.FirstOrDefault();
    }

    /// <summary>
    /// 日程匹配规则。
    /// </summary>
    private bool Matches(ScheduleItem item)
    {
        if (string.IsNullOrWhiteSpace(_searchQuery))
        {
            return true;
        }

        return Contains(item.Title) || Contains(item.Location) || Contains(item.Category) || Contains(item.Notes);
    }

    /// <summary>
    /// 忽略大小写的包含判断。
    /// </summary>
    private bool Contains(string? text)
    {
        return text?.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase) ?? false;
    }
}
