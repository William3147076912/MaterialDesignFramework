using System;
using System.IO;
using System.Linq;
using MaterialDesignFramework.Commands;
using MaterialDesignFramework.Services;

namespace MaterialDesignFramework.ViewModels;

/// <summary>
/// 设置页 ViewModel：展示本地数据状态并提供手动保存/重置能力。
/// </summary>
public sealed class SettingsViewModel : PageViewModelBase
{
    private readonly WorkspaceStore _store;
    private readonly UserSession _session;

    /// <summary>
    /// 初始化设置页命令并订阅数据变更。
    /// </summary>
    public SettingsViewModel(WorkspaceStore store, UserSession session)
    {
        _store = store;
        _session = session;
        _store.DataChanged += (_, _) => Refresh();

        SaveNowCommand = new RelayCommand(SaveNow, () => CanManageSettings);
        ResetSampleDataCommand = new RelayCommand(ResetSampleData, () => CanManageSettings);

        Refresh();
    }

    public override string Title => "系统设置";

    public override string Description => "查看本地数据文件、当前统计，并重置演示环境。";

    public string DataFilePath => _store.DataFilePath;

    public int ProjectCount => _store.Projects.Count;

    public int TaskCount => _store.Projects.SelectMany(project => project.Tasks).Count();

    public int EventCount => _store.ScheduleItems.Count;

    public int MemberCount => _store.TeamMembers.Count;

    public string LastSavedText => File.Exists(DataFilePath)
        ? File.GetLastWriteTime(DataFilePath).ToString("yyyy-MM-dd HH:mm:ss")
        : "尚未保存";

    public bool CanManageSettings => _session.CanManageSettings;

    public RelayCommand SaveNowCommand { get; }

    public RelayCommand ResetSampleDataCommand { get; }

    /// <summary>
    /// 立即将当前内存数据保存到本地文件。
    /// </summary>
    private void SaveNow()
    {
        _store.Save();
        Refresh();
    }

    /// <summary>
    /// 用样例数据覆盖当前工作区。
    /// </summary>
    private void ResetSampleData()
    {
        _store.ResetToSampleData();
    }

    /// <summary>
    /// 刷新统计与最后保存时间展示。
    /// </summary>
    private void Refresh()
    {
        OnPropertyChanged(nameof(ProjectCount));
        OnPropertyChanged(nameof(TaskCount));
        OnPropertyChanged(nameof(EventCount));
        OnPropertyChanged(nameof(MemberCount));
        OnPropertyChanged(nameof(LastSavedText));
    }
}
