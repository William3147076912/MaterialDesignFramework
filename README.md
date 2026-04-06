# Aurora Workspace

Aurora Workspace 是一个基于 WPF 与 MaterialDesignInXamlToolkit 打造的多页面桌面工作台项目，目标是提供一套兼顾视觉表现、MVVM 结构与实际可用性的轻量协同系统。

项目当前已经具备登录鉴权、角色权限、多页面导航、项目管理、任务流转、日程排期、团队协作、系统设置与本地持久化能力，适合作为课程设计、桌面应用练习、WPF UI 作品集或后续业务系统的基础模板。

## 项目亮点

- 基于 `MaterialDesignThemes` 构建现代化桌面界面
- 采用标准 `MVVM` 分层，结构清晰、便于扩展
- 支持登录页、角色权限与退出登录
- 支持项目、任务、日程、团队成员的本地持久化
- 支持多页面切换、顶部搜索与状态展示
- 支持项目详情页、任务状态流转与统计图表
- 支持可视化颜色选择，而不是手输十六进制颜色编码

## 主要功能

### 1. 登录与权限

- 应用启动后先进入登录页
- 支持演示账号一键填充
- 支持不同角色的权限控制
- 支持从主工作台退出登录并返回登录页

当前内置演示账号：

- `admin / admin123`
- `manager / manager123`
- `designer / designer123`
- `viewer / viewer123`

角色权限说明：

- `Admin`：完整权限，可访问系统设置
- `Manager`：可管理项目、任务、日程和团队
- `Designer`：可管理项目与任务
- `Viewer`：只读浏览

### 2. 概览首页

- 展示欢迎区、工作区健康度和核心指标
- 汇总活跃项目、待办任务、今日日程和团队成员
- 展示重点项目、近期日程和活动流

### 3. 项目空间

- 新增项目
- 编辑项目名称、负责人、描述、阶段、优先级、主题色与完成度
- 新增任务并绑定到当前项目
- 删除项目、删除任务
- 根据搜索关键字筛选项目与任务

### 4. 项目详情

- 查看当前项目的概况
- 按状态查看任务流转
- 支持任务状态前进与回退
- 展示状态分布与优先级分布图表

### 5. 日程排期

- 新增会议、评审、提案、提醒、交付等类型日程
- 编辑时间、地点、备注和标识色
- 自动按时间排序

### 6. 团队协作

- 新增成员
- 维护角色、邮箱、专注方向和在线状态
- 展示成员头像缩写与状态信息

### 7. 系统设置

- 展示当前数据文件路径
- 查看项目数、任务数、日程数和成员数
- 支持立即保存
- 支持重置演示数据

## 技术栈

### 框架与平台

- `.NET 10`
- `WPF`
- `MaterialDesignThemes 5.3.1`

### 架构模式

- `MVVM`
- `ObservableObject` 通知机制
- `RelayCommand` 命令绑定
- `DataTemplate` 页面映射

### 数据与状态

- 本地 `JSON` 持久化
- `WorkspaceStore` 统一管理工作区数据
- `UserSession` 管理当前登录状态与权限
- `WorkspaceContext` 管理跨页面共享状态

## 项目结构

```text
MaterialDesignFramework
├─ Commands/         命令封装
├─ Converters/       值转换器
├─ Infrastructure/   基础设施，如可通知对象、画刷工具
├─ Models/           数据模型
├─ Services/         认证、会话、持久化、示例数据等服务
├─ ViewModels/       页面与窗口 ViewModel
├─ Views/            页面视图
├─ App.xaml          全局资源与页面模板
├─ App.xaml.cs       应用启动流程
├─ LoginWindow.xaml  登录窗口
└─ MainWindow.xaml   主工作台窗口
```

## 关键实现说明

### 启动流程

应用采用以下启动链路：

`App -> LoginWindow -> UserSession -> MainWindow`

当用户点击退出登录时，主窗口关闭，应用会重新回到登录页，而不是直接退出程序。

### 持久化机制

工作区数据会自动保存到本地：

`%LOCALAPPDATA%\\AuroraWorkspace\\workspace-data.json`

默认在当前机器上的典型路径为：

`C:\Users\当前用户\AppData\Local\AuroraWorkspace\workspace-data.json`

### UI 风格

- 使用 Material Design 风格组件
- 深蓝侧边栏搭配浅色内容区
- 卡片化信息布局
- 支持色卡式主题色选择

## 如何运行

### 方式一：Visual Studio

1. 打开 `MaterialDesignFramework.csproj` 或 `MaterialDesignFramework.slnx`
2. 将项目设为启动项目
3. 按 `F5` 运行

### 方式二：命令行

在项目根目录执行：

```powershell
dotnet restore
dotnet build
dotnet run
```

## 适合继续扩展的方向

- 接入真实数据库，如 `SQLite` 或 `SQL Server`
- 增加用户注册、修改密码、记住登录
- 增加任务评论、附件、标签、优先级规则
- 增加更完整的统计图表与数据大屏
- 增加主题切换、深色模式与动画交互
- 接入网络 API，升级为多人协同系统

## 项目定位

这个项目不是单纯的界面展示页，而是一套已经具备基础业务闭环的 WPF 桌面工作台雏形。它既可以直接作为演示项目，也可以作为继续开发企业内部管理系统、任务协同系统或工作室管理后台的起点。
