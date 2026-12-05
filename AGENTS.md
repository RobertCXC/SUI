# SUI 项目协作规范

SUI 是纯 WPF 组件与 Fluent 3 样式库（零第三方运行依赖、零业务耦合），目标框架为 `net48;net8.0-windows;net10.0-windows`（C# 12）。

## 1. 工程与构建规则
- 严禁擅自修改 `TargetFrameworks` / `LangVersion`、新增 `global.json` 或引入第三方包。
- 禁止使用默认 `dotnet build/pack/test/run` 隐式重建；必须从仓库根目录使用本机 .NET 10 SDK 的 `MSBuild.exe` 执行 Debug 全量构建，要求 **0 警告 0 错误**：
  ```powershell
  $msbuild = Get-ChildItem 'C:\Program Files\dotnet\sdk\10.0.*\MSBuild.exe' -ErrorAction SilentlyContinue |
      Sort-Object { [version]$_.Directory.Name } -Descending | Select-Object -First 1 -ExpandProperty FullName
  if (-not $msbuild) { throw '找不到 .NET 10 SDK MSBuild.exe' }
  & $msbuild .\SUI.slnx /restore /t:Build /p:Configuration=Debug
  ```
- 验收须核对三框架 `src/SUI/bin/Debug/<TFM>/SUI.dll` 与 `samples/SUI.Gallery/bin/Debug/<TFM>/SUI.Gallery.exe` 已更新，并直接启动 `samples/SUI.Gallery/bin/Debug/net10.0-windows/SUI.Gallery.exe` 验证真实 UI（如有桌面快捷方式须指向当前 Debug EXE）。

## 2. WPF 样式与主题铁律
- `src/SUI/Themes/Colors.xaml` 仅放 `po:Freeze="True"` 画刷；`src/SUI/Themes/Metrics.xaml` 仅放字体、字号、圆角、高度、厚度与间距。`src/SUI/Styles/` 中严禁出现颜色字面量，一律 `StaticResource` 引用并保留已有资源键。
- `src/SUI/SUIStyles.xaml` 与 `src/SUI/Themes/Generic.xaml` 均须按「Colors → Metrics → 控件样式」顺序合并；可单独加载的样式字典须自合并所需基础字典。
- **禁止对冻结画刷动画化 `Color`**（改用叠层 `Opacity` 或 `RenderTransform`）。
- 透明浮层/弹窗使用 `DropShadowEffect` 时，必须置于独立兄弟背景层，并对内容层开启 `RenderOptions.ClearTypeHint="Enabled"` 保护文字清晰度。
- `VisualStateManager.VisualStateGroups` 必须直接挂在 `ControlTemplate` 根节点；交互列表项与开关的键盘焦点框优先使用 `FocusVisualStyle`，避免鼠标点击出现硬质外框。

## 3. Gallery、文档与 Git 提交
- 外观、样式、交互或 API 变动须在同一批改动中同步更新 `samples/SUI.Gallery/`（Gallery 不放源码展示或复制面板）与 `manual/使用手册.md`（正文唯一内容源，禁止手改 `docs/index.html`；规范见 `manual/网页说明书维护规范.md`）。
- 提交前须运行 `pwsh -File scripts/Build-Docs.ps1` 与 `pwsh -File scripts/Build-Docs.ps1 -Check` 通过，并与生成后的 `docs/index.html` 一同提交。
- Git 提交标题与正文统一使用中文，写清目的、主要改动与实际验证结果；标题与正文**严禁出现 `HL5000`（不区分大小写）**。
