# SUI

**Small UI. Sharp Experience.**

轻量、原生、可组合的 WPF UI 基础组件库，面向 Windows 10 / 11 桌面应用。SUI 提供适合在 MVVM 项目中使用的控件、主题资源、样式字典和转换器。页面路由、数据状态和文件流程由宿主应用管理。

[在线使用手册](https://robertcxc.github.io/SUI/) · [下载 Gallery 示例](https://github.com/RobertCXC/SUI/releases/latest) · [NuGet 包](https://www.nuget.org/packages/SUI) · [GitHub 仓库](https://github.com/RobertCXC/SUI)

## 快速开始

同一个 NuGet 包支持以下 WPF 项目。使用具体控件前，可查阅[版本能力对照](https://robertcxc.github.io/SUI/#按版本选择功能)。

| 项目使用的框架 | 包内目标框架 |
| --- | --- |
| .NET Framework 4.8 / 4.8.1 | `net48` |
| .NET 8 / 9 | `net8.0-windows` |
| .NET 10 | `net10.0-windows` |

### 1. 安装 NuGet 包

在 WPF 项目的 `.csproj` 所在目录执行以下命令，安装最新稳定版。

```powershell
dotnet add package SUI
```

NuGet 通过 `PackageReference` 管理 `SUI.dll` 引用。如需固定版本，可在命令末尾指定版本号，例如 `dotnet add package SUI --version 0.1.3`。

### 2. 在 App.xaml 中加载样式

将 `SUIStyles.xaml` 合并到应用资源字典。合并后，常用 WPF 原生控件会自动使用 SUI 样式。

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="/SUI;component/SUIStyles.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

### 3. 在 XAML 中使用控件

在窗口上声明 `sui` 命名空间，即可在同一个布局中使用 WPF 按钮和 SUI 卡片。

```xml
<Window
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:sui="clr-namespace:SUI;assembly=SUI">
    <StackPanel Margin="24">
        <Button Content="保存" Style="{StaticResource SUI.Button.Primary}" />
        <sui:SUICard
            Margin="0,16,0,0"
            Title="项目状态"
            Description="SUI 控件可以和 WPF 原生控件一起组合使用。"
            IconText="S" />
    </StackPanel>
</Window>
```

如果安装的版本包含 `SUIBadge`，也可以用徽标展示由宿主绑定的连接状态。

```xml
<sui:SUIBadge Content="已连接" Variant="Success" Shape="Pill" />
```

徽标默认使用浅色胶囊样式，支持 `Neutral`、`Success`、`Warning`、`Danger` 和 `Info` 五种语义颜色。属性和使用限制见[状态徽标手册](https://robertcxc.github.io/SUI/#suibadge-状态徽标)。

## 组件一览

| 模块 | 控件与资源 |
| --- | --- |
| 状态与反馈 | `SUIBadge` 胶囊与圆角徽标、`SUIInfoBar` 提示条（含紧凑态）、`SUIToastHost` ClearType Toast、`SUIDialog` 模态确认、`SUIStepper` 步骤条 |
| 内容与设置 | `SUICard` 与 `SUISettingsCard` 组合图标、标题、描述和交互插槽，`Expander` 支持四方向折叠，`GroupBox` 用于内容分组 |
| 输入与选择 | `TextBox` 占位提示、`PasswordBox` 密码显隐、`SUINumberBox` 数值步进、`FileUpload` 文件拖放与单行模式、`TimePicker` 时间选择、`SUIDateTimePicker` 日期时间联动 |
| 应用导航 | `SUINavigationView` 与 `SUINavigationItem` 支持窄栏、横向宽栏、底部入口与统一选中状态，`TabControlAssist` 提供页签关闭与横向滚动 |
| 视觉资源 | `SUIStyles.xaml` 统一加载 `Styles/` 和 `Themes/` 中的 Fluent 3 设计令牌、隐式与紧凑样式，涵盖 Button（含 Subtle）、Pill 和 DataGrid（含表内按钮） |
| 数据转换 | `Converters/` 提供可见性、颜色、相等与多值比较转换器 |

## 设计语言

- **Native First** — 使用 WPF 原生控件、依赖属性、模板和资源字典，保持熟悉的开发体验。
- **Low Coupling** — 控件只关心自身的状态和表达，业务页面与产品流程由宿主管理。
- **Composable** — 控件、样式和主题各自独立，可以从一个小卡片逐步扩展成完整桌面界面。
- **Built to Evolve** — 先把基础体验做稳，再以清晰的 API 扩展组件能力。
- **Polished, not flashy** — 通过排版、留白和颜色层次统一视觉细节，用动效辅助状态反馈和操作衔接。

## 使用手册与示例

- [在线使用手册](https://robertcxc.github.io/SUI/)支持章节导航、全文搜索、代码复制和明暗主题。克隆仓库后，直接打开 `docs/index.html` 即可离线阅读。
- [Markdown 使用手册](https://github.com/RobertCXC/SUI/blob/main/manual/使用手册.md)按当前仓库源码编写，包含接入流程、控件 API、导航、主题资源和常见问题。
- [Gallery 示例指南](https://github.com/RobertCXC/SUI/blob/main/samples/SUI.Gallery/README.md)介绍 10 个分类示例页，并附有本地交互验收清单。[从发布页下载对应框架的 ZIP](https://github.com/RobertCXC/SUI/releases/latest)，解压后运行 `SUI.Gallery.exe` 即可试用。.NET 8 和 .NET 10 版本需安装对应的 Desktop Runtime。

## 本地开发

### 从源码引用 SUI

需要修改库源码或联调时，可在宿主项目中使用 `ProjectReference`，按实际目录调整相对路径。仓库中的 Gallery 也采用这种方式。每个宿主项目在 NuGet 包引用和本地项目引用中选择一种即可。

```xml
<ItemGroup>
    <ProjectReference Include="..\SUI\src\SUI\SUI.csproj" />
</ItemGroup>
```

### 构建并运行 Gallery

构建环境为 .NET 10 SDK、.NET Framework 4.8 目标包和 C# 12。在仓库根目录执行以下 PowerShell 命令，可构建所有目标框架的 Debug 版本。

```powershell
$suiMsbuild = Get-ChildItem 'C:\Program Files\dotnet\sdk\10.0.*\MSBuild.exe' -ErrorAction SilentlyContinue |
    Sort-Object { [version]$_.Directory.Name } -Descending |
    Select-Object -First 1 -ExpandProperty FullName
if (-not $suiMsbuild) {
    throw '找不到 .NET 10 SDK 的 MSBuild.exe'
}
& $suiMsbuild .\SUI.slnx /restore /t:Build /p:Configuration=Debug
if ($LASTEXITCODE -ne 0) {
    throw "SUI Debug 构建失败，退出码 $LASTEXITCODE"
}
```

构建完成后，从仓库根目录启动对应框架的 Gallery。以下命令启动 .NET 10 版本。

```powershell
& .\samples\SUI.Gallery\bin\Debug\net10.0-windows\SUI.Gallery.exe
```

### 项目结构

```text
SUI/
├─ .github/workflows/         # 文档部署与版本发布
├─ docs/                      # 生成的网页说明书及静态资源
├─ manual/                    # Markdown 手册与维护规范
├─ samples/SUI.Gallery/       # Gallery 展示程序
├─ scripts/                   # 文档生成与发布说明脚本
├─ src/SUI/
│  ├─ Assist/                 # 附加行为与辅助类
│  ├─ Controls/               # 自定义与复合控件
│  ├─ Converters/             # WPF 值转换器
│  ├─ Navigation/             # 导航视图与导航项
│  ├─ Styles/                 # WPF 原生与自定义控件样式字典
│  ├─ Themes/                 # 颜色画刷、尺寸令牌与默认主题
│  ├─ SUIStyles.xaml          # 宿主应用的统一样式入口
│  └─ SUI.csproj              # WPF 控件库项目
├─ tests/SUI.TabLayoutChecks/ # Tab 布局的 NuGet 回归校验
└─ SUI.slnx                   # 控件库与 Gallery 解决方案
```

### 维护网页说明书

`manual/使用手册.md` 是网页正文的唯一来源。修改手册后，在仓库根目录用 PowerShell 7 生成并检查 `docs/index.html`，无需安装前端依赖。

```powershell
pwsh -File scripts/Build-Docs.ps1
pwsh -File scripts/Build-Docs.ps1 -Check
```

文档改动合并到默认分支并通过检查后，GitHub Actions 会自动部署网页。生成流程、链接校验与验收要求见[网页说明书维护规范](https://github.com/RobertCXC/SUI/blob/main/manual/网页说明书维护规范.md)。

### 发布与变更记录

推送 `v*.*.*` 版本标签会触发 Release 工作流，发布 SUI NuGet 包，并将三个目标框架的 Gallery 分别打包为 ZIP，附到对应的 [GitHub Release](https://github.com/RobertCXC/SUI/releases)。

**变更记录范围** — 从当前标签提交的第一父提交向历史查找最近的可达标签，收录两次标签之间的全部提交（含合并提交）。首个标签收录截至该标签的全部提交。

**展示顺序** — 从旧到新列出每次提交的标题、完整正文和哈希。已发布的 Release 保留原有记录。

在仓库根目录可预览指定标签的发布说明。

```powershell
pwsh -File scripts/Build-ReleaseNotes.ps1 -Tag v0.0.7 -OutputPath release-notes.md
```

## 许可证

SUI 使用 [SUI UI License 1.0](https://github.com/RobertCXC/SUI/blob/main/LICENSE)。

- 个人、学习、研究和非商业使用可免费进行。
- 商业项目可以使用、修改、集成和分发。当某个商业项目或产品因使用 SUI 而累计取得人民币 **10,000 元或以上**的等值商业收入时，需要向作者支付一次性人民币 **500 元**授权费。

完整条款以 `LICENSE` 为准。
