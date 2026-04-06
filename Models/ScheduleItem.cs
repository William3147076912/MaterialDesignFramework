using System;
using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 日程项模型。
/// </summary>
public sealed class ScheduleItem : ObservableObject
{
    private string _title = string.Empty;
    private string _location = string.Empty;
    private string _category = "会议";
    private string _notes = string.Empty;
    private DateTime _start = DateTime.Today.AddHours(9);
    private DateTime _end = DateTime.Today.AddHours(10);
    private string _accentHex = "#7C4DFF";

    /// <summary>
    /// 日程标题。
    /// </summary>
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    /// <summary>
    /// 地点。
    /// </summary>
    public string Location
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    /// <summary>
    /// 分类（会议/评审等）。
    /// </summary>
    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    /// <summary>
    /// 备注说明。
    /// </summary>
    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    /// <summary>
    /// 开始时间。
    /// </summary>
    public DateTime Start
    {
        get => _start;
        set
        {
            if (SetProperty(ref _start, value))
            {
                OnPropertyChanged(nameof(TimeRange));
            }
        }
    }

    /// <summary>
    /// 结束时间。
    /// </summary>
    public DateTime End
    {
        get => _end;
        set
        {
            if (SetProperty(ref _end, value))
            {
                OnPropertyChanged(nameof(TimeRange));
            }
        }
    }

    /// <summary>
    /// 主题色。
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
    /// 展示用时间范围文本（不参与序列化）。
    /// </summary>
    public string TimeRange => $"{Start:MM-dd HH:mm} - {End:HH:mm}";

    [JsonIgnore]
    /// <summary>
    /// 绑定用主题画刷（不参与序列化）。
    /// </summary>
    public Brush AccentBrush => BrushHelper.FromHex(AccentHex);
}
