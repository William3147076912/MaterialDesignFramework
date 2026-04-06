using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MaterialDesignFramework.Infrastructure;

/// <summary>
/// 为 ViewModel 和可绑定模型提供统一的属性变更通知能力。
/// </summary>
public abstract class ObservableObject : INotifyPropertyChanged
{
    /// <summary>
    /// 当任意可绑定属性变化时触发。
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// 仅在值发生变化时更新字段并派发通知，避免无意义刷新。
    /// </summary>
    /// <typeparam name="T">属性类型。</typeparam>
    /// <param name="field">当前字段引用。</param>
    /// <param name="value">新值。</param>
    /// <param name="propertyName">属性名（由编译器自动填充）。</param>
    /// <returns>发生变更返回 <see langword="true"/>，否则返回 <see langword="false"/>。</returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>
    /// 手动触发属性变更通知，用于派生属性联动刷新。
    /// </summary>
    /// <param name="propertyName">属性名（由编译器自动填充）。</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
