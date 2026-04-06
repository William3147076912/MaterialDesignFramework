using MaterialDesignFramework.Infrastructure;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 页面级 ViewModel 抽象基类，定义标题、描述与搜索入口。
/// </summary>
public abstract class PageViewModelBase : ObservableObject
{
    /// <summary>
    /// 页面标题。
    /// </summary>
    public abstract string Title { get; }

    /// <summary>
    /// 页面副标题/说明文案。
    /// </summary>
    public abstract string Description { get; }

    /// <summary>
    /// 响应全局搜索词变化。默认空实现，按需在子类中覆盖。
    /// </summary>
    public virtual void ApplySearch(string query)
    {
    }
}
