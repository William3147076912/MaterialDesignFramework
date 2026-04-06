using System.Text.Json.Serialization;
using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 团队成员模型。
/// </summary>
public sealed class TeamMemberItem : ObservableObject
{
    private string _name = string.Empty;
    private string _role = string.Empty;
    private string _email = string.Empty;
    private string _status = "在线";
    private string _focusArea = string.Empty;
    private string _accentHex = "#00B8A9";

    /// <summary>
    /// 姓名。
    /// </summary>
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    /// <summary>
    /// 角色。
    /// </summary>
    public string Role
    {
        get => _role;
        set => SetProperty(ref _role, value);
    }

    /// <summary>
    /// 邮箱。
    /// </summary>
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    /// <summary>
    /// 在线状态。
    /// </summary>
    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    /// <summary>
    /// 负责方向。
    /// </summary>
    public string FocusArea
    {
        get => _focusArea;
        set => SetProperty(ref _focusArea, value);
    }

    /// <summary>
    /// 成员主题色。
    /// </summary>
    public string AccentHex
    {
        get => _accentHex;
        set
        {
            if (SetProperty(ref _accentHex, value))
            {
                OnPropertyChanged(nameof(AccentBrush));
                OnPropertyChanged(nameof(Initials));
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
    /// 展示用姓名缩写（不参与序列化）。
    /// </summary>
    public string Initials
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return "--";
            }

            string[] parts = Name.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return Name.Length >= 2 ? Name[..2].ToUpperInvariant() : Name.ToUpperInvariant();
            }

            return string.Concat(parts[0][0], parts[^1][0]).ToUpperInvariant();
        }
    }
}
