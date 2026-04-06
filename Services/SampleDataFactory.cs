using System;
using System.Collections.ObjectModel;
using MaterialDesignFramework.Models;

namespace MaterialDesignFramework.Services;

/// <summary>
/// 生成应用首次启动或重置时使用的演示工作区数据。
/// </summary>
public static class SampleDataFactory
{
    /// <summary>
    /// 创建完整演示数据快照（项目、日程、成员、活动）。
    /// </summary>
    public static WorkspaceData Create()
    {
        return new WorkspaceData
        {
            Projects = new ObservableCollection<ProjectItem>
            {
                new()
                {
                    Title = "Aurora 品牌控制台",
                    Owner = "林然",
                    Description = "统一品牌内容、项目进度和客户协作的桌面工作台。",
                    Stage = "执行中",
                    Priority = "高",
                    Completion = 82,
                    AccentHex = "#5B8CFF",
                    Tasks =
                    {
                        new TaskItem
                        {
                            Title = "首页视觉语言统一",
                            Assignee = "顾棠",
                            Status = "进行中",
                            Priority = "高",
                            DueDate = DateTime.Today.AddDays(1).AddHours(18),
                            Progress = 78,
                            AccentHex = "#5B8CFF"
                        },
                        new TaskItem
                        {
                            Title = "项目列表交互优化",
                            Assignee = "陈屿",
                            Status = "联调中",
                            Priority = "中",
                            DueDate = DateTime.Today.AddDays(2).AddHours(15),
                            Progress = 56,
                            AccentHex = "#7C4DFF"
                        }
                    }
                },
                new()
                {
                    Title = "Spring Campaign Hub",
                    Owner = "周青",
                    Description = "服务春季活动项目的提案、排期与投放节奏协同。",
                    Stage = "规划中",
                    Priority = "中",
                    Completion = 47,
                    AccentHex = "#00B8A9",
                    Tasks =
                    {
                        new TaskItem
                        {
                            Title = "提案结构整理",
                            Assignee = "周青",
                            Status = "待开始",
                            Priority = "中",
                            DueDate = DateTime.Today.AddDays(3).AddHours(11),
                            Progress = 20,
                            AccentHex = "#00B8A9"
                        }
                    }
                },
                new()
                {
                    Title = "Design System Refresh",
                    Owner = "顾棠",
                    Description = "把组件、色板和页面模板沉淀成一套统一设计系统。",
                    Stage = "维护中",
                    Priority = "高",
                    Completion = 68,
                    AccentHex = "#FF8A65",
                    Tasks =
                    {
                        new TaskItem
                        {
                            Title = "卡片规范补齐",
                            Assignee = "林然",
                            Status = "已完成",
                            Priority = "高",
                            DueDate = DateTime.Today,
                            Progress = 100,
                            IsCompleted = true,
                            AccentHex = "#FF8A65"
                        }
                    }
                }
            },
            ScheduleItems = new ObservableCollection<ScheduleItem>
            {
                new()
                {
                    Title = "项目站会",
                    Category = "会议",
                    Location = "Studio A / Teams",
                    Notes = "同步里程碑风险与排期调整。",
                    Start = DateTime.Today.AddHours(9.5),
                    End = DateTime.Today.AddHours(10),
                    AccentHex = "#5B8CFF"
                },
                new()
                {
                    Title = "客户提案彩排",
                    Category = "提案",
                    Location = "Presentation Hub",
                    Notes = "检查叙事节奏与页面切换。",
                    Start = DateTime.Today.AddHours(15),
                    End = DateTime.Today.AddHours(16),
                    AccentHex = "#7C4DFF"
                },
                new()
                {
                    Title = "设计评审",
                    Category = "评审",
                    Location = "Review Room 02",
                    Notes = "重点看首页与项目详情的视觉统一性。",
                    Start = DateTime.Today.AddDays(1).AddHours(11),
                    End = DateTime.Today.AddDays(1).AddHours(12),
                    AccentHex = "#00B8A9"
                }
            },
            TeamMembers = new ObservableCollection<TeamMemberItem>
            {
                new()
                {
                    Name = "林然",
                    Role = "产品设计负责人",
                    Email = "linran@aurora.local",
                    Status = "在线",
                    FocusArea = "产品体验与信息架构",
                    AccentHex = "#5B8CFF"
                },
                new()
                {
                    Name = "周青",
                    Role = "交互设计师",
                    Email = "zhouqing@aurora.local",
                    Status = "评审中",
                    FocusArea = "流程梳理与页面交互",
                    AccentHex = "#00B8A9"
                },
                new()
                {
                    Name = "顾棠",
                    Role = "品牌视觉设计",
                    Email = "gutang@aurora.local",
                    Status = "专注",
                    FocusArea = "品牌视觉与设计系统",
                    AccentHex = "#7C4DFF"
                },
                new()
                {
                    Name = "陈屿",
                    Role = "前端开发",
                    Email = "chenyu@aurora.local",
                    Status = "联调中",
                    FocusArea = "WPF 前端与交互落地",
                    AccentHex = "#FF8A65"
                }
            },
            Activities = new ObservableCollection<ActivityEntry>
            {
                new()
                {
                    Title = "初始化工作区",
                    Description = "系统已生成一套演示数据，方便直接体验多页面工作流。",
                    Timestamp = DateTime.Now.AddMinutes(-8),
                    AccentHex = "#5B8CFF"
                },
                new()
                {
                    Title = "设计系统任务完成",
                    Description = "卡片规范补齐并同步到示例项目。",
                    Timestamp = DateTime.Now.AddHours(-1),
                    AccentHex = "#FF8A65"
                },
                new()
                {
                    Title = "今日彩排已排期",
                    Description = "客户提案彩排已加入日程，提醒团队准时进入会议室。",
                    Timestamp = DateTime.Now.AddHours(-2),
                    AccentHex = "#7C4DFF"
                }
            }
        };
    }
}
