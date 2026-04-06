using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MaterialDesignFramework.Converters;

/// <summary>
/// 将空值状态转换为 <see cref="Visibility"/>，支持通过参数反转。
/// </summary>
public sealed class NullToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// 空值默认显示（<see cref="Visibility.Visible"/>），非空折叠。
    /// 当参数为 <c>Invert</c> 时逻辑反转。
    /// </summary>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool invert = string.Equals(parameter?.ToString(), "Invert", StringComparison.OrdinalIgnoreCase);
        bool isNull = value is null;

        if (invert)
        {
            isNull = !isNull;
        }

        return isNull ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 不支持反向转换。
    /// </summary>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
