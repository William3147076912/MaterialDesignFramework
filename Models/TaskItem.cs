using System;
using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 任务实体模型。
/// </summary>
public sealed class TaskItem : ObservableObject
{
    private string _title = string.Empty;
    private string _assignee = string.Empty;
    private string _status = "进行中";
    private string _priority = "中";
    private DateTime _dueDate = DateTime.Today.AddDays(3);
    private int _progress = 40;
    private bool _isCompleted;
    private string _accentHex = "#5B8CFF";

    /// <summary>
    /// 任务标题。
    /// </summary>
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    /// <summary>
    /// 执行人。
    /// </summary>
    public string Assignee
    {
        get => _assignee;
        set => SetProperty(ref _assignee, value);
    }

    /// <summary>
    /// 当前状态。
    /// </summary>
    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    /// <summary>
    /// 优先级。
    /// </summary>
    public string Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    /// <summary>
    /// 截止时间。
    /// </summary>
    public DateTime DueDate
    {
        get => _dueDate;
        set => SetProperty(ref _dueDate, value);
    }

    /// <summary>
    /// 进度百分比。
    /// </summary>
    public int Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value);
    }

    /// <summary>
    /// 是否完成。
    /// </summary>
    public bool IsCompleted
    {
        get => _isCompleted;
        set => SetProperty(ref _isCompleted, value);
    }

    /// <summary>
    /// 任务主题色。
    /// </summary>
    public string AccentHex
    {
        get => _accentHex;
        set
        {
            if (SetProperty(ref _accentHex, value))
            {
                OnPropertyChanged(nameof(AccentBrush));
            }
        }
    }

    [JsonIgnore]
    /// <summary>
    /// 绑定用主题画刷（不参与序列化）。
    /// </summary>
    public Brush AccentBrush => BrushHelper.FromHex(AccentHex);

    [JsonIgnore]
    /// <summary>
    /// 展示用截止时间文本（不参与序列化）。
    /// </summary>
    public string DueText => DueDate.ToString("M月d日 HH:mm");
}
