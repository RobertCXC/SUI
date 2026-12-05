<div align="center">

# SUI

### Small UI. Sharp Experience.

轻量、原生、可组合的 WPF UI 基础组件库

`WPF` · `.NET Framework 4.8 / .NET 8 / .NET 10` · `XAML` · `MVVM-friendly`

[GitHub 项目](https://github.com/RobertCXC/SUI) · [在线网页说明书](https://robertcxc.github.io/SUI/) · [NuGet 包](https://www.nuget.org/packages/SUI)

[Markdown 手册](https://github.com/RobertCXC/SUI/blob/main/manual/使用手册.md) · [许可证](https://github.com/RobertCXC/SUI/blob/main/LICENSE)

</div>

---

> 用小而可靠的组件，做出好看、顺手、动效流畅的桌面体验。

## ✦ SUI 是什么

SUI 是一套为 Windows 桌面应用准备的 WPF UI 基础设施。它把常用控件、主题资源、样式字典和转换器收拢到一个简洁的项目中，让界面可以快速成型，也让视觉规范能够持续沉淀。

SUI 不接管你的业务。页面路由、数据状态、文件流程和应用结构仍然属于宿主项目；SUI 专注于把控件做好、把边界留清楚、把组合变简单。

SUI 的体验重点是**界面好看、动画流畅**。通过排版、留白、颜色层次和控件细节形成清爽耐看的界面；动效用来辅助状态反馈和操作衔接，保持自然、连贯、克制，不追求炫技效果。

## ◈ 组件矩阵

| 模块 | 组件 | 关键词 |
| --- | --- | --- |
| 状态与反馈 | `SUIBadge` / `SUIInfoBar` / `SUIToastHost` / `SUIDialog` / `SUIStepper` | 胶囊 / 圆角徽标 · 提示条（含紧凑态） · ClearType Toast · 模态确认 · 步骤条 |
| 内容与设置 | `SUICard` / `SUISettingsCard` / `Expander` / `GroupBox` | 图标 · 标题 · 描述 · 交互与扩展插槽 · 四方向折叠 · 设置条目 |
| 输入与选择 | `TextBox` / `PasswordBox` / `SUINumberBox` / `FileUpload` / `TimePicker` / `SUIDateTimePicker` | 占位提示 · 密码小眼睛明文切换 · 数值步进 · 文件拖放与单行模式 · 日期时间联动 |
| 应用导航 | `SUINavigationView` / `SUINavigationItem` / `TabControlAssist` | 窄栏 / 横向宽栏 · 底部入口 · 统一选中 · 可关闭与横向滚动页签 |
| 视觉资源 | `SUIStyles.xaml` / `Styles/` / `Themes/` | Fluent 3 设计令牌 · 隐式与紧凑皮肤 · Button（含 Subtle）· Pill · DataGrid（含表内按钮） |
| 数据转换 | `Converters/` | 可见性 · 颜色 · 相等与多值比较 |

## ⟡ 设计语言

> **Native First**  
> 使用 WPF 原生控件、依赖属性、模板和资源字典，保持熟悉的开发体验。

> **Low Coupling**  
> 控件只关心自身的状态和表达，不绑定任何业务页面或产品流程。

> **Composable**  
> 控件、样式和主题各自独立，可以从一个小卡片逐步扩展成完整桌面界面。

> **Built to Evolve**  
> 先把基础体验做稳，再以清晰 API 持续扩展组件能力。

> **Polished, not flashy:** 美感来自统一的视觉细节，动效服务于理解与反馈；不添加只为吸睛的装饰。

## 🚀 开始使用

推荐通过 [NuGet 包 SUI](https://www.nuget.org/packages/SUI) 接入现有 WPF 应用。需要修改库源码或联调时，也可以使用本地项目引用。

SUI 面向 Windows 10 / 11 上的 WPF 应用。一个 NuGet 包包含 `net48`、`net8.0-windows`、`net10.0-windows` 三个目标的 DLL，分别供 Framework 4.8 / 4.8.1、.NET 8 / 9 和 .NET 10 使用。仓库中的 Gallery 通过 `ProjectReference` 引用 SUI；运行时打开对应目标目录的 EXE 即可。

### 1. 通过 NuGet 安装

在你的 WPF 项目 `.csproj` 所在目录执行，安装最新稳定版：

```powershell
dotnet add package SUI
```

需要固定版本时，可指定已发布版本，例如：

```powershell
dotnet add package SUI --version 0.1.3
```

NuGet 会通过 `PackageReference` 管理包内的 `SUI.dll` 引用。安装后继续合并样式、添加 XAML 命名空间即可。

源码开发时，可改用本地项目引用，并按实际目录调整相对路径：

```xml
<ItemGroup>
    <ProjectReference Include="..\SUI\src\SUI\SUI.csproj" />
</ItemGroup>
```

同一宿主项目选择 NuGet 包引用或本地项目引用中的一种。完整 API 说明按仓库当前源码编写；使用 NuGet 时请核对安装版本是否包含所用功能。

### 2. 在应用中加载样式

将 SUI 样式字典合并到 `App.xaml`。合并后，常用 WPF 原生控件会自动使用 SUI 样式：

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

状态徽标示例（需要包含 SUIBadge 的版本）：

```xml
<sui:SUIBadge Content="已连接" Variant="Success" Shape="Pill" />
```

默认是两端半圆、上下平直的浅色胶囊；支持 Neutral、Success、Warning、Danger、Info 五种语义颜色。连接状态由宿主绑定，控件不负责连接设备。完整属性和限制见使用手册的“SUIBadge 状态徽标”章节。

想试用控件，可以下载 [Gallery ZIP](https://github.com/RobertCXC/SUI/releases/latest)。也可以按下方命令完成 Debug 构建，再从仓库根目录运行：

```powershell
& .\samples\SUI.Gallery\bin\Debug\net10.0-windows\SUI.Gallery.exe
```

<div align="center">

### [→ 在线阅读完整使用手册](https://robertcxc.github.io/SUI/)

</div>

手册包含命名空间、控件属性、导航接入、主题资源和常见问题。Markdown 正文位于 [GitHub 上的 `manual/使用手册.md`](https://github.com/RobertCXC/SUI/blob/main/manual/使用手册.md)，在线网页由默认分支上的 GitHub Actions 自动部署。

网页说明书支持章节目录、本地全文搜索、代码复制和文档明暗主题，无需安装前端依赖。克隆仓库后也可以直接打开 `docs/index.html` 离线阅读；该文件由 Markdown 手册生成，请勿手工编辑。

修改手册后，在仓库根目录用 PowerShell 7 重新生成并检查网页：

```powershell
pwsh -File scripts/Build-Docs.ps1
pwsh -File scripts/Build-Docs.ps1 -Check
```

## 🧭 文档导航

- [在线网页说明书](https://robertcxc.github.io/SUI/) —— GitHub Pages 上的在线版本；克隆后也可打开 `docs/index.html` 离线阅读。
- [使用手册](https://github.com/RobertCXC/SUI/blob/main/manual/使用手册.md) —— 完整接入流程、设计令牌与控件 API（唯一正文源）。
- [网页说明书维护规范](https://github.com/RobertCXC/SUI/blob/main/manual/网页说明书维护规范.md) —— 生成脚本、链接校验与验收规范。
- [Gallery 示例指南](https://github.com/RobertCXC/SUI/blob/main/samples/SUI.Gallery/README.md) —— 10 个分类专页与本地交互验收清单。
- [许可证](https://github.com/RobertCXC/SUI/blob/main/LICENSE) —— SUI UI License 1.0 自定义授权条款。

## 🗂️ 项目结构

```text
SUI/
├─ .github/workflows/   # 文档站部署与版本发布流程
├─ docs/                # 自动生成的网页说明书及静态资源
├─ manual/              # Markdown 使用手册与维护规范
├─ samples/
│  └─ SUI.Gallery/      # 按控件职责分区的 10 专题展示程序（Controls / Pages / Examples）
├─ scripts/             # 文档生成脚本与 Release Notes 脚本
├─ src/
│  └─ SUI/
│     ├─ Assist/        # 附加行为与辅助类（TextBoxAssist / ComboBoxAssist / TabControlAssist / TreeStyles）
│     ├─ Controls/      # 自定义与复合控件（SUICard / FileUpload / TimePicker / SUIBadge / SUIDialog 等）
│     ├─ Converters/    # WPF 值转换器
│     ├─ Navigation/    # SUINavigationView 与 SUINavigationItem
│     ├─ Styles/        # WPF 原生与自定义控件样式字典（含 NavigationViewStyles.xaml）
│     ├─ Themes/        # Colors.xaml（颜色画刷）、Metrics.xaml（字体/圆角/间距/尺寸）与 Generic.xaml
│     ├─ SUIStyles.xaml # 宿主应用统一样式入口
│     └─ SUI.csproj     # WPF 控件库项目
├─ tests/
│  └─ SUI.TabLayoutChecks/ # Tab 布局 NuGet 回归校验工具
└─ SUI.slnx             # 控件库与 Gallery 解决方案
```

## 📦 发布与交付

- **源码**：在 GitHub 仓库中持续维护。
- **NuGet**：推送 `v*.*.*` 版本标签后，Release 工作流构建并发布 SUI 包。
- **变动日志**：Release 自动收录上一个标签到本次标签之间的全部提交（含合并提交），按从旧到新展示标题、完整正文和提交哈希，不筛选或摘要。上一个标签通过当前标签提交的第一父提交向历史查找最近的可达标签；首个标签收录截至该标签的全部提交。可在仓库根目录运行 `pwsh -File scripts/Build-ReleaseNotes.ps1 -Tag v0.0.7 -OutputPath release-notes.md` 本地预览；新流程不会自动修改已发布的 Release。
- **Gallery**：同一版本流程为三个目标分别编译 Gallery，并将带框架名称的 ZIP 附加到 GitHub Release；现代 .NET 版本需对应的 Desktop Runtime。
- **网页说明书**：文档相关改动合并到默认分支并通过检查后，自动部署到 [GitHub Pages](https://robertcxc.github.io/SUI/)。

## ⚙️ 工程信息

| 项目 | 配置 |
| --- | --- |
| 平台 | Windows 10 / 11 |
| UI 框架 | WPF |
| Target Framework | `net48`、`net8.0-windows`、`net10.0-windows` |
| 构建工具 | .NET 10 SDK，Framework 4.8 目标包；C# 12 |

构建全部目标框架：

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

## 📍 项目状态

接入前可查阅[版本能力对照](https://robertcxc.github.io/SUI/#按版本选择功能)和 [发布说明](https://github.com/RobertCXC/SUI/releases)。

## ⚖️ 许可证

SUI 使用 [SUI UI License 1.0](https://github.com/RobertCXC/SUI/blob/main/LICENSE)。个人、学习、研究和非商业使用可免费进行；商业项目可以使用、修改、集成和分发。当某个商业项目或产品累计取得人民币 10,000 元或以上的等值商业收入时，需要向作者支付一次性人民币 500 元授权费。完整条款以 `LICENSE` 为准。

<div align="center">

**SUI · Keep it small. Make it sharp.**

</div>
