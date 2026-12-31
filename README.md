# Win Stage Manager

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Version](https://img.shields.io/badge/version-v1.2.11-brightgreen.svg)](https://github.com/ChicWu/WinStageManager/releases)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6.svg)](#运行)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4.svg)](#轻量设计)

面向 Windows 的轻量「台前调度」式窗口管理器。

> **English:** Win Stage Manager is a lightweight, tray-resident window manager for Windows. The active window stays in the foreground while other windows line up as preview cards along the right edge, ordered by recent usage frequency (MRU breaks ties). Click a card to switch to that window, or move the pointer to the right-edge hotspot to expand the overlay automatically. It is a single C# WinForms executable for x64 Windows 10/11 with .NET Framework 4.8.

![Win Stage Manager 界面效果图：浅色前台窗口与右侧半透明预览卡片列表](docs/preview.png)

> 界面效果图：当前「项目工作台」留在前台，右侧浮层展示 5 张后台窗口预览卡片；标题旁 `5+` 表示还有更多窗口未显示。实际运行时，已激活过的窗口显示内存中的缓存快照，尚未激活或无法截图的窗口显示应用图标。

## 功能介绍

- **窗口切换**：当前活动窗口留在前台，不出现在右侧列表；右侧只展示其他后台窗口。点击卡片即可切换当前窗口：目标窗口恢复并置顶，旧窗口和其他普通窗口收起；同一次展开期间，旧当前窗口会占据目标卡片原来的位置，其余卡片保持不动并显示缓存快照。
- **近期使用频率排序**：每次重新展开侧栏时，按最近一段统计窗口内的使用次数从高到低排列；次数相同时按最近使用顺序（MRU）优先。窗口每次成为前台窗口或通过卡片切换成功计为一次使用，但同一次展开期间不重新排序，收起后再次展开才按最新频次重排。统计窗口默认 30 分钟，可通过设置文件中的 `RecentUsageMinutes` 调整为 1–1440 分钟；使用记录仅保存在内存中，退出后清空。
- **自动跟随后台切换**：通过 Alt+Tab、任务栏或其他方式切换到普通应用窗口时，自动切换当前窗口并收起其他窗口；当前窗口始终从右侧列表排除。若侧栏正处于展开状态且目标窗口在列表中，原当前窗口同样与目标窗口互换卡片位置，不立即触发重排。
- **新开窗口自动接管**：新窗口创建初期即使短暂处于标题未就绪、不可见或 cloaked 状态，也会在窗口可管理后自动纳入管理，收起旧窗口并成为唯一留在前台的当前窗口。
- **半透明侧栏浮层**：展开时宽 192 px（96 DPI），整体约 86% 不透明，可透出背后的窗口和壁纸；不使用模糊、毛玻璃或 Acrylic，保持低开销。
- **自动收起为蓝色细条**：当前活动窗口覆盖右侧且鼠标离开列表后约 0.3 秒，列表收成贴靠右侧中部、不透明的亮蓝色细条（96 DPI 下约 4×72 px）；收起状态只显示蓝色细条，不保留黑色底条或外框。
- **右侧边缘热区唤出**：鼠标进入主显示器右边缘中间 1/2、宽约 2 px（96 DPI）的不可见热区（即蓝色细条最右侧约 2 px 范围）即自动展开列表。没有手动展开/折叠按钮、全局热键或托盘双击切换。
- **单页预览卡片**：每页最多显示 6 张卡片，小屏按可用高度自动减少；超出部分不渲染，标题旁以 `6+` 之类的计数提示还有更多后台窗口。支持卡片悬停高亮与空列表提示。
- **静态快照预览**：当前活动窗口在前台期间约每 2.5 秒更新一次小尺寸快照，供其切到后台后展示；快照只保存在内存中，不写磁盘、不上传。无法截图的窗口回退为应用图标。
- **托盘常驻**：只在系统通知区域显示亮蓝图标，不在任务栏留按钮，也不出现在 Alt+Tab 列表；右键菜单仅含「退出」，左键单击或双击无动作。程序为单实例，再次启动会直接退出。
- **轻量、本地优先**：单个 x64 WinForms 可执行文件，仅依赖系统自带的 .NET Framework 4.8；无安装器、常驻服务、开机自启项、后台更新、网络访问或遥测。

## 运行

1. 从 [GitHub Releases](https://github.com/ChicWu/WinStageManager/releases/latest) 下载 `WinStageManager-v1.2.11-win-x64.zip` 并解压到普通用户目录（不要放在带 Low 完整性标签的受限目录）。
2. 双击 `WinStageManager.exe`，无需安装。托盘出现亮蓝图标，右侧出现其他窗口的卡片列表；若当前只有 Win Stage Manager 自己，列表显示「暂无其他窗口」。
3. 点击右侧卡片切换到目标窗口；用 Alt+Tab 或任务栏切换时同样自动收起旧窗口。
4. 退出：右键托盘图标，选择唯一的菜单项「退出」。程序会释放浮层并删除托盘图标。

系统要求：Windows 10 / 11 x64，系统自带 .NET Framework 4.8。可执行文件约 111 KiB，无其他运行时依赖。

## 操作方式

| 操作 | 效果 |
|---|---|
| 左键点击卡片 | 目标窗口恢复并置顶成为当前窗口；旧当前窗口与其他普通窗口收起，目标窗口从右侧列表消失并计一次使用，旧当前窗口占据该卡片原来的位置；收起后再次展开才按最新频次重新排序 |
| 鼠标移到主显示器右边缘中间 1/2、约 2 px 宽的窄热区（蓝色细条最右侧约 2 px 范围） | 半透明列表自动展开；当前窗口未遮挡右侧时保持展开 |
| 鼠标离开列表，且活动窗口覆盖右侧 | 约 0.3 秒后自动收成蓝色细条；鼠标在列表上操作时保持展开 |
| 右键托盘图标 →「退出」 | 完全退出并清理托盘图标与浮层 |
| 左键单击 / 双击托盘图标 | 无动作 |
| 再次运行 `WinStageManager.exe` | 因单实例限制直接退出，不激活已有窗口 |

启动后有一段短暂展示宽限，随后完全按上述自动规则收起或展开。列表只显示第一页，鼠标滚轮不翻页；需要访问未列出的窗口时，可用 Alt+Tab / 任务栏切换，或先切换到已列出的窗口以提升其近期使用次数。

## 轻量设计

- 单个 C# WinForms 可执行文件，使用系统自带 .NET Framework 4.8；无常驻服务、无安装器、无后台更新、无网络访问、无遥测。
- 不使用毛玻璃、模糊、Acrylic、GPU 动画或全局键盘/鼠标钩子；半透明仅使用系统自带的窗口级 alpha。
- 约每 300 ms 一次轻量窗口枚举与非阻塞焦点进度检查；窗口恢复和最小化使用异步请求，慢应用不会卡住界面线程。
- 预览只需小尺寸内存快照（约 336×188）或应用图标，不持续渲染或录制后台窗口。
- 本地运行诊断只写入 `%LOCALAPPDATA%\WinStageManager\runtime.log`（启动、窗口增删、切换结果等，不含窗口内容）；未捕获异常写入 `%TEMP%\WinStageManager-error.log`。

## 已知边界

- 只管理普通顶层应用窗口：跳过无标题、隐藏、工具窗口、拥有者对话框、被 DWM cloak 的窗口、其他虚拟桌面上的窗口及自身。
- 单页最多 6 张卡片，超出部分不能通过滚动查看；通过切换窗口可提升其近期使用次数，在下次重新展开侧栏后让常用窗口排到前面。
- 默认以普通权限运行，受 Windows 安全限制无法可靠控制管理员权限窗口（如任务管理器）；需要管理时可右键 exe 选择「以管理员身份运行」。
- 同一应用的多个顶层窗口各占一张卡片，按各自窗口的近期使用频率排序，不按应用合并。
- 收起即最小化，不会降低被收起应用自身的内存 / CPU 占用；退出本工具也不会自动恢复已最小化的窗口。
- 列表只停靠主显示器右边缘；独占全屏游戏、受保护视频、UAC 安全桌面等可能不在管理范围。
- 可执行文件未做商业代码签名，Windows SmartScreen 可能提示未知发布者；源码与构建脚本均在本仓库，可自行审查重编。

## 从源码构建

无需 Visual Studio，使用系统自带的 .NET Framework 4.x C# 编译器：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Tests
```

生成 `dist\WinStageManager.exe`；`-Tests` 额外生成 `tests\WinStageManagerTest.exe` 与 `tests\NewWindowRaceTest.exe`。`dist/`、测试二进制和日志均为构建输出，不纳入版本控制；发布包见 [GitHub Releases](https://github.com/ChicWu/WinStageManager/releases)。

| 路径 | 说明 |
|---|---|
| `WinStageManager.cs` | 全部应用逻辑：窗口枚举与排序、窗口切换、浮层、托盘、绘制、快照 |
| `app.manifest` | 应用清单（DPI 感知等） |
| `assets/`、`tools/make_icon.py` | 自绘应用图标、托盘 PNG 资源及图标生成脚本 |
| `tools/make_preview.py` | 生成 README 展示效果图 `docs/preview.png`（Pillow + NumPy） |
| `tests/WinStageManagerTest.cs` | 多窗口测试程序，支持 `--count=N --rotate=毫秒` |
| `tests/NewWindowRaceTest.cs` | 新窗口延迟就绪回归程序，支持 `--blank=毫秒`、`--lifetime=毫秒`、`--title=标题` |
| `tests/AppBarProbe.cs` | AppBar 注册可用性探针 |

仅用于开发诊断的启动参数（普通使用不需要）：`--only=进程名` 限定管理范围、`--log=路径` 指定日志、`--no-appbar`、`--no-tidy`、`--no-settings`、`--test-visible`。自动收起默认开启；可通过设置文件 `%APPDATA%\WinStageManager\settings.ini` 中的 `AutoTidy=false`（或诊断参数 `--no-tidy`）关闭，用于排查或开发调试。同一设置文件中的 `RecentUsageMinutes` 控制近期使用频率的统计窗口时长（默认 30 分钟，范围 1–1440 分钟）。

## 卸载

从托盘右键退出并删除 `WinStageManager.exe` 即可；如需同时清理本地设置与日志，可删除 `%LOCALAPPDATA%\Programs\WinStageManager`、`%LOCALAPPDATA%\WinStageManager` 和 `%APPDATA%\WinStageManager`。

## 开源许可证

本项目采用 [MIT License](LICENSE) 开源。你可以自由使用、复制、修改、合并、发布、分发、再许可和/或销售本软件的副本，但需在副本或实质性部分中保留版权声明和许可声明。软件按“原样”提供，不附带任何明示或暗示的担保。
