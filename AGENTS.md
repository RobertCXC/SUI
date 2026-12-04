# SUI 项目协作规则

## 本地 Debug 构建与交付

- 本仓库有改动时，交付前必须从仓库根目录使用固定 .NET SDK 10.0.302 构建 `SUI.slnx` 的 Debug 版本。该解决方案包含 `SUI.csproj` 和 `samples/SUI.Gallery/SUI.Gallery.csproj`，一次构建两个项目的所有现有目标框架。
- 先确认固定版本的 `MSBuild.exe` 存在。缺失时停止构建并报告。不要直接使用默认 SDK 的 `dotnet build`、`dotnet pack`、`dotnet test`，也不要用默认 SDK 的 `dotnet run` 隐式重建。不要擅自升级 SDK、修改 `TargetFramework` / `TargetFrameworks`，或创建、修改 `global.json`。

```powershell
$suiMsbuild = 'C:\Program Files\dotnet\sdk\10.0.302\MSBuild.exe'
if (-not (Test-Path -LiteralPath $suiMsbuild -PathType Leaf)) {
    throw '找不到 .NET SDK 10.0.302 的 MSBuild.exe'
}
& $suiMsbuild .\SUI.slnx /restore /t:Build /p:Configuration=Debug
if ($LASTEXITCODE -ne 0) {
    throw "SUI Debug 构建失败，退出码 $LASTEXITCODE"
}
```

- 检查构建退出码、库的 `bin/Debug/<目标框架>/SUI.dll`，以及 Gallery 的 `samples/SUI.Gallery/bin/Debug/<目标框架>/SUI.Gallery.exe` 和同目录的 `SUI.dll`。本机已有桌面 Gallery 快捷方式时，确认它指向本次构建的 Debug EXE，工作目录与 EXE 所在目录一致。
- 验收默认从 `samples/SUI.Gallery/bin/Debug/net10.0-windows/SUI.Gallery.exe` 直接启动。涉及特定框架时，启动对应框架的 Debug 产物。交付时说明实际运行和检查过的内容。构建受 SDK 缺失、文件占用等条件阻碍时，报告具体原因及产物是否已更新。

## 控件与 Gallery 同步

- 涉及控件、功能、样式、主题、资源或交互实现时，检查 `samples/SUI.Gallery/Pages/` 中的对应展示页及其引用的 `Examples/` 示例。新增控件、样式，或改变外观、交互、展示内容时，在同一批改动中更新对应展示页及受影响的示例。
- 使用真实控件和资源覆盖本次改动涉及的变体、状态与操作，现有示例覆盖不足时在对应页面补充。视觉或交互有变化时，从 Debug Gallery 进入对应页面实际检查。无需修改 Gallery 时，在交付说明中简要说明原因。
- `doc/样式开发任务单.md` 的通用样式和验收要求继续适用。各任务条目记录了当时的实现范围，维护已有控件时先核对当前源码、使用手册和 Gallery。与本文件的 Gallery 同步要求冲突时，以本文件为准。

## 主题资源分工

- `Themes/Colors.xaml` 仅定义颜色和画刷。`Themes/Metrics.xaml` 定义字体、字号、高度、边框厚度、圆角与间距。保留已有资源键，样式通过 `StaticResource` 引用。
- `SUIStyles.xaml` 是宿主合并的样式入口。`Themes/Generic.xaml` 提供自定义控件的默认样式及其依赖。两个入口均先合并 Colors、再合并 Metrics，最后合并所需控件样式。可独立使用的样式字典也要加载所需基础字典。

## 网页说明书与 Git 提交

- 文档维护遵循 `doc/网页说明书维护规范.md`。`doc/使用手册.md` 是说明书正文的唯一内容源。`docs/index.html` 由脚本生成，禁止直接编辑。说明书要明确已实现的能力和控件骨架，WPF 实际效果以运行 Gallery 的结果为准。
- 每次提交前，核对本批改动涉及的已实现能力、公开 API 和使用方式是否与手册一致。有差异时同步更新手册并提交。无需修改手册时，在提交说明中简要说明原因。
- 每次提交前，先运行 `pwsh -File scripts/Build-Docs.ps1` 生成网页，再运行 `pwsh -File scripts/Build-Docs.ps1 -Check`。将变更后的生成结果与对应源文件一并提交。网页交互有变化时，在浏览器检查目录、搜索、代码复制和窄屏布局。
- Git 提交标题和正文使用中文，写清变更目的、主要内容和实际验证结果。提交前检查完整提交信息，标题和正文均不得出现 `HL5000` 字样（不区分大小写）。
