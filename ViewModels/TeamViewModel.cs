using System;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Models;
using MaterialDesignFramework.Services;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 团队页 ViewModel，负责成员维护与筛选展示。
/// </summary>
public sealed class TeamViewModel : PageViewModelBase
{
    private readonly WorkspaceStore _store;
    private readonly UserSession _session;
    private readonly RelayCommand _addMemberCommand;
    private readonly RelayCommand<TeamMemberItem> _removeMemberCommand;
    private TeamMemberItem? _selectedMember;
    private string _searchQuery = string.Empty;
    private string _name = string.Empty;
    private string _role = string.Empty;
    private string _email = string.Empty;
    private string _focusArea = string.Empty;
    private string _status = "在线";
    private string _accentHex = "#00B8A9";

    /// <summary>
    /// 初始化成员状态选项与操作命令。
    /// </summary>
    public TeamViewModel(WorkspaceStore store, UserSession session)
    {
        _store = store;
        _session = session;
        _store.DataChanged += (_, _) => Refresh();

        StatusOptions = ["在线", "评审中", "专注", "联调中", "离开"];
        AccentPalette = AccentPaletteCatalog.CreatePalette();

        _addMemberCommand = new RelayCommand(AddMember, CanAddMember);
        _removeMemberCommand = new RelayCommand<TeamMemberItem>(RemoveMember, member => CanManageTeam && member is not null);

        Refresh();
        SelectedMember = VisibleMembers.FirstOrDefault();
    }

    public override string Title => "团队协作";

    public override string Description => "维护成员信息、状态和分工，让协作路径更透明。";

    public ObservableCollection<TeamMemberItem> VisibleMembers { get; } = [];

    public ObservableCollection<string> StatusOptions { get; }

    public ObservableCollection<AccentOption> AccentPalette { get; }

    public bool CanManageTeam => _session.CanManageTeam;

    public TeamMemberItem? SelectedMember
    {
        get => _selectedMember;
        set => SetProperty(ref _selectedMember, value);
    }

    public string NameInput
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value))
            {
                _addMemberCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string RoleInput
    {
        get => _role;
        set => SetProperty(ref _role, value);
    }

    public string EmailInput
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string FocusAreaInput
    {
        get => _focusArea;
        set => SetProperty(ref _focusArea, value);
    }

    public string StatusInput
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string AccentHexInput
    {
        get => _accentHex;
        set => SetProperty(ref _accentHex, value);
    }

    public RelayCommand AddMemberCommand => _addMemberCommand;

    public RelayCommand<TeamMemberItem> RemoveMemberCommand => _removeMemberCommand;

    /// <summary>
    /// 响应全局搜索。
    /// </summary>
    public override void ApplySearch(string query)
    {
        _searchQuery = query ?? string.Empty;
        Refresh();
    }

    /// <summary>
    /// 新增成员并重置输入表单。
    /// </summary>
    private void AddMember()
    {
        TeamMemberItem member = new()
        {
            Name = NameInput.Trim(),
            Role = string.IsNullOrWhiteSpace(RoleInput) ? "待定义角色" : RoleInput.Trim(),
            Email = string.IsNullOrWhiteSpace(EmailInput) ? "unknown@aurora.local" : EmailInput.Trim(),
            FocusArea = string.IsNullOrWhiteSpace(FocusAreaInput) ? "待补充分工" : FocusAreaInput.Trim(),
            Status = StatusInput,
            AccentHex = AccentHexInput
        };

        _store.AddTeamMember(member);

        NameInput = string.Empty;
        RoleInput = string.Empty;
        EmailInput = string.Empty;
        FocusAreaInput = string.Empty;
        StatusInput = "在线";
        AccentHexInput = "#00B8A9";

        SelectedMember = member;
    }

    /// <summary>
    /// 新增成员可执行条件：有权限且姓名不为空。
    /// </summary>
    private bool CanAddMember()
    {
        return CanManageTeam && !string.IsNullOrWhiteSpace(NameInput);
    }

    /// <summary>
    /// 删除成员并重设选中项。
    /// </summary>
    private void RemoveMember(TeamMemberItem? member)
    {
        if (member is null)
        {
            return;
        }

        _store.RemoveTeamMember(member);
        SelectedMember = VisibleMembers.FirstOrDefault();
    }

    /// <summary>
    /// 按搜索词过滤并按姓名排序重建成员列表。
    /// </summary>
    private void Refresh()
    {
        TeamMemberItem? current = SelectedMember;
        VisibleMembers.Clear();

        foreach (TeamMemberItem member in _store.TeamMembers.Where(Matches).OrderBy(member => member.Name))
        {
            VisibleMembers.Add(member);
        }

        SelectedMember = current is not null && VisibleMembers.Contains(current)
            ? current
            : VisibleMembers.FirstOrDefault();
    }

    /// <summary>
    /// 成员匹配规则。
    /// </summary>
    private bool Matches(TeamMemberItem member)
    {
        if (string.IsNullOrWhiteSpace(_searchQuery))
        {
            return true;
        }

        return Contains(member.Name) || Contains(member.Role) || Contains(member.Status) || Contains(member.FocusArea);
    }

    /// <summary>
    /// 忽略大小写的包含判断。
    /// </summary>
    private bool Contains(string? text)
    {
        return text?.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase) ?? false;
    }
}
