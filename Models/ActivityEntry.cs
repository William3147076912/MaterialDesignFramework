using System;
using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 活动流记录项。
/// </summary>
public sealed class ActivityEntry : ObservableObject
{
    private string _title = string.Empty;
    private string _description = string.Empty;
    private DateTime _timestamp = DateTime.Now;
    private string _accentHex = "#5B8CFF";

    /// <summary>
    /// 活动标题。
    /// </summary>
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    /// <summary>
    /// 活动描述。
    /// </summary>
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    /// <summary>
    /// 活动时间。
    /// </summary>
    public DateTime Timestamp
    {
        get => _timestamp;
        set
        {
            if (SetProperty(ref _timestamp, value))
            {
                OnPropertyChanged(nameof(TimeText));
            }
        }
    }

    /// <summary>
    /// 活动主题色。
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
    /// 绑定展示用时间文本（不参与序列化）。
    /// </summary>
    public string TimeText => Timestamp.ToString("MM-dd HH:mm");
}
