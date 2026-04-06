using System.Windows.Media;

namespace MaterialDesignFramework.Infrastructure;

/// <summary>
/// 将颜色十六进制字符串转换为可绑定的 <see cref="Brush"/>。
/// </summary>
public static class BrushHelper
{
    /// <summary>
    /// 从十六进制颜色值创建画刷。
    /// </summary>
    /// <param name="hex">例如 <c>#5B8CFF</c> 的颜色字符串。</param>
    /// <returns>可用于 WPF 绑定的画刷实例。</returns>
    public static Brush FromHex(string hex)
    {
        return (Brush)new BrushConverter().ConvertFrom(hex)!;
    }
}
