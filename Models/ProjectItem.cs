using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 项目实体模型。
/// </summary>
public sealed class ProjectItem : ObservableObject
{
    private string _title = string.Empty;
    private string _owner = string.Empty;
    private string _description = string.Empty;
    private string _stage = "规划中";
    private string _priority = "中";
    private int _completion = 20;
    private string _accentHex = "#5B8CFF";

    /// <summary>
    /// 项目标题。
    /// </summary>
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    /// <summary>
    /// 项目负责人。
    /// </summary>
    public string Owner
    {
        get => _owner;
        set => SetProperty(ref _owner, value);
    }

    /// <summary>
    /// 项目描述。
    /// </summary>
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    /// <summary>
    /// 项目阶段。
    /// </summary>
    public string Stage
    {
        get => _stage;
        set => SetProperty(ref _stage, value);
    }

    /// <summary>
    /// 项目优先级。
    /// </summary>
    public string Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    /// <summary>
    /// 项目完成度（百分比）。
    /// </summary>
    public int Completion
    {
        get => _completion;
        set => SetProperty(ref _completion, value);
    }

    /// <summary>
    /// 项目主题色。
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
    /// 项目下属任务集合。
    /// </summary>
    public ObservableCollection<TaskItem> Tasks { get; set; } = [];

    [JsonIgnore]
    /// <summary>
    /// 绑定用主题画刷（不参与序列化）。
    /// </summary>
    public Brush AccentBrush => BrushHelper.FromHex(AccentHex);
}
