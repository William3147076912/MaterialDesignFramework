using System.Windows;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.ViewModels;

namespace MaterialDesignFramework;

/// <summary>
/// 登录窗口交互代码：
/// 处理密码框同步与演示账号快捷填充。
/// </summary>
public partial class LoginWindow : Window
{
    /// <summary>
    /// 构造登录窗口并绑定 ViewModel。
    /// </summary>
    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        PasswordInput.Password = viewModel.Password;
        viewModel.LoginSucceeded += (_, _) =>
        {
            DialogResult = true;
            Close();
        };
    }

    /// <summary>
    /// 将 PasswordBox 输入同步到 ViewModel（Password 不是依赖属性，无法直接双向绑定）。
    /// </summary>
    private void PasswordInput_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel viewModel)
        {
            viewModel.Password = PasswordInput.Password;
        }
    }

    /// <summary>
    /// 点击演示账号卡片后快速填充账号与密码。
    /// </summary>
    private void DemoAccountButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel viewModel && ((FrameworkElement)sender).DataContext is UserProfile profile)
        {
            viewModel.UseDemoAccount(profile);
            PasswordInput.Password = viewModel.Password;
        }
    }
}
