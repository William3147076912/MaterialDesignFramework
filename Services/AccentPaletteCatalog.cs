using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.Services;

/// <summary>
/// 集中管理系统主题色板。
/// </summary>
public static class AccentPaletteCatalog
{
    private static readonly AccentOption[] Options =
    [
        new() { Name = "星海蓝", Hex = "#5B8CFF" },
        new() { Name = "极光紫", Hex = "#7C4DFF" },
        new() { Name = "薄荷青", Hex = "#00B8A9" },
        new() { Name = "珊瑚橙", Hex = "#FF8A65" },
        new() { Name = "深夜蓝", Hex = "#1D2B64" }
    ];

    /// <summary>
    /// 创建新的可绑定色板集合，避免直接暴露静态数组。
    /// </summary>
    public static ObservableCollection<AccentOption> CreatePalette()
    {
        return new ObservableCollection<AccentOption>(Options);
    }

    /// <summary>
    /// 根据颜色值在色板中查找主题色，不命中时按后备顺序返回默认值。
    /// </summary>
    public static AccentOption FindByHex(IEnumerable<AccentOption> palette, string? hex, string fallbackHex)
    {
        return palette.FirstOrDefault(option => string.Equals(option.Hex, hex, StringComparison.OrdinalIgnoreCase))
            ?? palette.FirstOrDefault(option => string.Equals(option.Hex, fallbackHex, StringComparison.OrdinalIgnoreCase))
            ?? palette.First();
    }
}
