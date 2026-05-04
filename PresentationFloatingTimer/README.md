# Presentation Floating Timer

中文名：答辩悬浮倒计时工具

这是一个 Windows 桌面端 WPF 小工具，用于比赛答辩、路演、PPT 放映过程中的悬浮倒计时。窗口默认始终置顶，支持拖动、全局快捷键和右键菜单。

当前版本：`v1.5-lite`

## 功能

- 默认显示 `03:00`
- 无边框、圆角、半透明悬浮窗口
- 始终置顶，尽量覆盖 PowerPoint 放映窗口
- 鼠标左键拖动窗口
- 默认最后 30 秒文字变红，可自定义提前变红秒数
- 倒计时到 `00:00` 后停止，不显示负数
- 右键菜单支持开始、暂停、重置、预设时间和退出
- 支持按“时 / 分 / 秒”精确设置自定义倒计时时长
- 支持透明度预设，也支持拉条自定义透明度
- 支持数字颜色预设，也支持 RGB 拉条自定义颜色
- 支持拉条调整悬浮窗宽度、高度和数字字号适配
- 轻量版 exe 约 180 KB

## 运行环境

- Windows 10 / Windows 11
- 运行轻量版需要安装 `.NET 8 Desktop Runtime`
- 开发和重新打包需要 `.NET 8 SDK` 或更高版本
- 不需要联网、登录、数据库或后台服务

## 快捷键

| 快捷键 | 功能 |
| --- | --- |
| F9 | 开始 / 暂停 |
| F10 | 重置 |
| F11 | 隐藏 / 显示 |

快捷键使用 Win32 全局热键注册。若被其他软件占用，程序不会崩溃，右键菜单仍然可用，窗口获得焦点时也可使用普通按键控制。

## 右键菜单

- 开始 / 暂停
- 重置
- 3 分钟
- 5 分钟
- 8 分钟
- 10 分钟
- 自定义时长：按时 / 分 / 秒输入
- 透明度：60% / 70% / 80% / 90% / 100%
- 数字颜色：白色 / 黄色 / 青色 / 绿色 / 红色
- 自定义设置：拉条调整透明度、RGB 数字颜色、提前变红秒数、窗口大小
- 说明 / 快捷键
- 退出

选择时间预设会停止当前倒计时，并刷新为对应时长。

默认最后 30 秒会自动切换为红色警告状态，也可以在自定义设置中改为其他秒数。

透明度使用“透明程度”的含义：`0%` 表示背景不透明，`100%` 表示背景全透明。

自定义时长支持示例：

```text
0 时 2 分 30 秒
0 时 0 分 45 秒
1 时 0 分 0 秒
```

时长小于 1 小时时显示为 `mm:ss`，达到 1 小时及以上时显示为 `hh:mm:ss`。

## 开发运行

在项目目录执行：

```bash
dotnet run
```

## 编译

```bash
dotnet build -c Release
```

## 打包为单个 exe

默认推荐轻量版：

```bash
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true /p:DebugType=None /p:DebugSymbols=false
```

轻量版输出的 exe 很小，但目标电脑需要安装 `.NET 8 Desktop Runtime`。

如果要发布为不依赖运行时的自包含版本：

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

发布输出目录：

```text
bin/Release/net8.0-windows/win-x64/publish/
```

双击 `PresentationFloatingTimer.exe` 即可运行。

当前已生成的轻量版成品：

```text
C:\Users\21232\Desktop\kaifa\Timer\PresentationFloatingTimer-v1.5-lite.exe
```

## 常见问题

### 为什么快捷键没反应？

F9、F10、F11 可能被其他软件占用。可以先关闭占用快捷键的软件，或使用右键菜单操作。

### 为什么窗口没有出现在 PPT 上方？

程序同时使用 WPF `Topmost=true` 和 Win32 `SetWindowPos(HWND_TOPMOST)` 增强置顶。若极少数全屏程序使用了更高优先级显示模式，可以尝试退出全屏后重新进入放映，或按 F11 隐藏再显示。

### 是否需要联网？

不需要。程序不依赖登录、数据库、接口请求或云端服务。

### 为什么轻量版在其他电脑打不开？

轻量版没有内置 .NET 运行时。请在目标电脑安装 `.NET 8 Desktop Runtime`，或改用自包含发布命令生成体积更大的独立 exe。
