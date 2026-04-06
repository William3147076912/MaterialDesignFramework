using System.Windows.Media;
using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.Models;

/// <summary>
/// 主题色选项。
/// </summary>
public sealed class AccentOption
{
    /// <summary>
    /// 主题色名称。
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// 主题色十六进制值。
    /// </summary>
    public required string Hex { get; init; }

    /// <summary>
    /// 由 <see cref="Hex"/> 转换得到的画刷对象。
    /// </summary>
    public Brush Brush => BrushHelper.FromHex(Hex);
}
