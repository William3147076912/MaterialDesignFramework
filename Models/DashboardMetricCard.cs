using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;
using MaterialDesignThemes.Wpf;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 概览指标卡片模型。
/// </summary>
public sealed class DashboardMetricCard : ObservableObject
{
    private string _title = string.Empty;
    private string _value = string.Empty;
    private string _caption = string.Empty;
    private string _accentHex = "#5B8CFF";
    private PackIconKind _iconKind = PackIconKind.ChartLine;

    /// <summary>
    /// 指标标题。
    /// </summary>
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    /// <summary>
    /// 指标主值。
    /// </summary>
    public string Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    /// <summary>
    /// 指标说明文本。
    /// </summary>
    public string Caption
    {
        get => _caption;
        set => SetProperty(ref _caption, value);
    }

    /// <summary>
    /// 卡片主题色。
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

    /// <summary>
    /// 卡片图标。
    /// </summary>
    public PackIconKind IconKind
    {
        get => _iconKind;
        set => SetProperty(ref _iconKind, value);
    }

    [JsonIgnore]
    /// <summary>
    /// 绑定用主题画刷（不参与序列化）。
    /// </summary>
    public Brush AccentBrush => BrushHelper.FromHex(AccentHex);
}
