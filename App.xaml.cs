using System.Windows;
using MaterialDesignFramework.Services;
using MaterialDesignFramework.ViewModels;

namespace MaterialDesignFramework;

/// <summary>
/// 应用程序入口，负责登录窗口与主窗口的循环切换。
/// </summary>
public partial class App : Application
{
    private readonly AuthService _authService = new();
    private readonly UserSession _userSession = new();

    /// <summary>
    /// 启动应用并进入窗口主循环。
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        RunShellLoop();
    }

    /// <summary>
    /// 壳层循环：
    /// 登录成功则进入主窗口；主窗口触发退出登录则回到登录页。
    /// </summary>
    private void RunShellLoop()
    {
        while (true)
        {
            _userSession.SignOut();

            LoginViewModel loginViewModel = new(_authService, _userSession);
            LoginWindow loginWindow = new(loginViewModel);

            bool? loginResult = loginWindow.ShowDialog();
            if (loginResult != true || !_userSession.IsAuthenticated)
            {
                Shutdown();
                return;
            }

            WorkspaceStore store = new();
            WorkspaceContext context = new();
            MainViewModel mainViewModel = new(store, context, _userSession);
            MainWindow mainWindow = new(mainViewModel);

            mainViewModel.LogoutRequested += (_, _) =>
            {
                _userSession.SignOut();
                if (mainWindow.IsVisible)
                {
                    mainWindow.Close();
                }
            };

            MainWindow = mainWindow;
            mainWindow.ShowDialog();

            if (!_userSession.IsAuthenticated)
            {
                continue;
            }

            Shutdown();
            return;
        }
    }
}
