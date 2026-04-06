using MaterialDesignThemes.Wpf;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 侧边导航项配置模型。
/// </summary>
public sealed class NavigationItemViewModel
{
    /// <summary>
    /// 导航显示名称。
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// 对应 Material 图标。
    /// </summary>
    public required PackIconKind IconKind { get; init; }

    /// <summary>
    /// 导航目标页面。
    /// </summary>
    public required PageViewModelBase Page { get; init; }
}
