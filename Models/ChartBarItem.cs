using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 统计图条目模型（用于横向柱状图）。
/// </summary>
public sealed class ChartBarItem : ObservableObject
{
    private string _label = string.Empty;
    private int _value;
    private double _width;
    private string _accentHex = "#5B8CFF";

    /// <summary>
    /// 条目标签。
    /// </summary>
    public string Label
    {
        get => _label;
        set => SetProperty(ref _label, value);
    }

    /// <summary>
    /// 条目数值。
    /// </summary>
    public int Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    /// <summary>
    /// 图形宽度（像素）。
    /// </summary>
    public double Width
    {
        get => _width;
        set => SetProperty(ref _width, value);
    }

    /// <summary>
    /// 条目主题色。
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
    /// 绑定用画刷（不参与序列化）。
    /// </summary>
    public Brush AccentBrush => BrushHelper.FromHex(AccentHex);
}
