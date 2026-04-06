using System;
using System.Collections.ObjectModel;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.Services;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 登录页 ViewModel，负责账号输入、校验和登录事件通知。
/// </summary>
public sealed class LoginViewModel : MaterialDesignFramework.Infrastructure.ObservableObject
{
    private readonly AuthService _authService;
    private readonly UserSession _userSession;
    private string _userName = "manager";
    private string _password = "manager123";
    private string _errorMessage = string.Empty;

    /// <summary>
    /// 初始化登录逻辑并加载演示账号列表。
    /// </summary>
    public LoginViewModel(AuthService authService, UserSession userSession)
    {
        _authService = authService;
        _userSession = userSession;
        SampleUsers = new ObservableCollection<UserProfile>(_authService.Users);
        LoginCommand = new RelayCommand(Login, CanLogin);
    }

    /// <summary>
    /// 登录成功后触发，供窗口关闭并进入主界面。
    /// </summary>
    public event EventHandler? LoginSucceeded;

    public ObservableCollection<UserProfile> SampleUsers { get; }

    public string UserName
    {
        get => _userName;
        set
        {
            if (SetProperty(ref _userName, value))
            {
                ErrorMessage = string.Empty;
                LoginCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                ErrorMessage = string.Empty;
                LoginCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public RelayCommand LoginCommand { get; }

    /// <summary>
    /// 选择演示账号后自动填充用户名和密码。
    /// </summary>
    public void UseDemoAccount(UserProfile profile)
    {
        UserName = profile.UserName;
        Password = profile.Password;
    }

    /// <summary>
    /// 执行登录校验，成功则写入会话并广播成功事件。
    /// </summary>
    private void Login()
    {
        if (_authService.TryLogin(UserName, Password, out UserProfile? profile) && profile is not null)
        {
            _userSession.SignIn(profile);
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
            return;
        }

        ErrorMessage = "用户名或密码不正确，请使用右侧演示账号快速登录。";
    }

    /// <summary>
    /// 登录按钮可执行条件：用户名与密码都不为空。
    /// </summary>
    private bool CanLogin()
    {
        return !string.IsNullOrWhiteSpace(UserName) && !string.IsNullOrWhiteSpace(Password);
    }
}
