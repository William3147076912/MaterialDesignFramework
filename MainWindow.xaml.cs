using System.Windows;
using MaterialDesignFramework.ViewModels;

namespace MaterialDesignFramework;

/// <summary>
/// 主窗口壳层，仅负责承载与绑定 <see cref="MainViewModel"/>。
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// 构造主窗口并设置数据上下文。
    /// </summary>
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
