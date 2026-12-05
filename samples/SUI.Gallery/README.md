# SUI Gallery

Gallery 用于展示控件的实际外观、状态与交互效果。使用说明和 API 参考统一放在仓库的 `manual/使用手册.md` 中。

在仓库根目录按[手册中的构建命令](../../manual/使用手册.md#构建命令)使用固定 .NET SDK 构建 Debug 解决方案，再运行：

```powershell
& .\samples\SUI.Gallery\bin\Debug\net10.0-windows\SUI.Gallery.exe
```

## 展示架构

左侧导航采用 `SUINavigationView` 将高频组件按职责拆分为 **10 个独立专页**（顶部「概览」+ 8 个主区专题页 + 底部固定「设计基础」），每个专页顶部提供「本页直达」胶囊，所有 `Example` 标有控件/样式标签，避免控件重复与页面长篇杂糅：

- **概览 (`home`)**：全控件分类索引卡片与设计高亮入口。
- **按钮与菜单 (`buttons`)**：`Button` 权重矩阵、试验台（含 32/28px 切换）、`ToggleButton`、`SUIDropDownButton`、`Menu / ContextMenu / ToolTip`。
- **文本与数值 (`text-inputs`)**：`TextBox`、`PasswordBox`、`28px Compact` 对齐、`SUINumberBox` 全变体与校验。
- **选择与开关 (`selection`)**：`ComboBox`（标准与紧凑）、`CheckBox / RadioButton / SUI.Switch`、筛选药丸 `Filter Pill`。
- **日期、时间与文件 (`pickers`)**：`DatePicker` & 内嵌 `Calendar`、`TimePicker`、`SUIDateTimePicker`、`FileUpload` 四种模式。
- **数据与列表 (`data`)**：`TreeView + DataGrid + GridSplitter` 工作区、`SUI.DataGrid.Compact`、`ListBox / SUI.ListBox.Card / ScrollViewer`。
- **容器与标签页 (`containers`)**：`TabControl`（基础/默认填充/`TabControlAssist`）、`GroupBox / SUI.Border.Card`、`Expander`（含四方向对照）、`SUICard`、`SUISettingsCard`。
- **反馈、弹窗与进度 (`feedback`)**：`SUIBadge`、`SUIInfoBar` & `SUIToastHost`、`SUIDialog`、`SUIStepper`、`ProgressBar`。
- **应用导航 (`navigation`)**：`SUINavigationView` 紧凑侧栏/横向模式、`SUI.ListBox.Navigation`。
- **设计基础 (`tokens`)**：分组语义色板、7 级字号阶梯、四级圆角、间距尺与控件高度密度。

## 展示约定

Gallery 与库同时面向 `net48`、`net8.0-windows`、`net10.0-windows`。运行时打开对应目标目录的 Debug EXE；首页显示当前编译目标。`net48` 使用 Framework 4.8 / 4.8.1，现代目标使用对应的 Desktop Runtime。主要验收系统为 Windows 10 / 11。

- 使用真实库控件与主题资源，保持预览与实际实现一致。
- `Examples/` 放置可操作的展示控件；页面使用 `Controls/Example` 组织标题、控件标签、效果预览与操作提示。
- Gallery 不提供源码面板、代码生成、代码复制、项目导出或接入模板。
- 展示说明应解释控件的用途、视觉状态与操作方式；接入方法、资源名和实现原理留在使用手册中。
- 可用操作应有可见结果。模拟操作只修改会话数据，不读写业务文件。
- 同时覆盖常用变体、禁用与选择状态；焦点和悬停通过真实键鼠操作体验。
- 颜色来自 `SUI.Brush.*`。Gallery 自己的标题与留白在 `App.xaml` 中集中维护，不能修改库样式来迁就展示页。
- `MainWindow` 管理分类目录、搜索和页面缓存；嵌套导航事件必须检查来源，避免触发外层路由。
- 页面缓存保留输入、滚动与选择状态。后台计时和动画必须在页面不可见时停止。
- `FileUpload` 演示本地文件选择、过滤、拖放与移除；`TimePicker` 演示时间输入与弹出选择。

## 验收

1. 用指定 SDK 构建 `SUI.slnx` Debug 的全部目标，再启动当前目标的 Gallery EXE。
2. 首页索引打开对应专页；用 `Ctrl+K` 搜索中英文名称、控件标签或样式键（如 `SUINumberBox`、`Expander`），按方向键、Enter 或点击结果直接定位；页面顶部「本页直达」胶囊可快速滚动到指定示例。
3. 「查看用法」打开对应在线章节。按钮试验台支持即时改字、切换视觉变体、切换 28px Compact 与禁用态。下拉面板按钮用 `Space` 打开后应进入表单，用 `Esc` 收起后焦点应返回触发器。
4. 「文本与数值」页验证单行/多行/密码对齐、数值框步进与越界修正及校验报错；「选择与开关」页检查下拉键盘/滚轮、复选三态、开关与筛选药丸摘要联动；「日期、时间与文件」页检查日历、时间与文件上传。
5. 「数据与列表」页检查 200 行数据、树筛选、排序、多选、`Ctrl+C`、横竖分隔线、紧凑编辑表格，以及 `ListBox` 多选、`SUI.ListBox.Card` 与滚动条效果。
6. 「容器与标签页」页检查基础/填充/可关闭与溢出滚动标签页、`GroupBox`、`Expander`（卡片/`Plain`/四方向）与 `SUICard` / `SUISettingsCard`；「反馈、弹窗与进度」页检查 `SUIBadge`、`SUIInfoBar`/`SUIToastHost`、`SUIDialog`、`SUIStepper` 与 `ProgressBar` 模拟任务暂停与重置。
7. 「应用导航」页检查顶部滚动与底部固定入口、`Horizontal` 布局与动态显示/禁用回退，以及 `SUI.ListBox.Navigation`。
8. 「设计基础」页检查三组色板、7 级字号阶梯、圆角、间距尺与控件高度密度，并在不同窗口宽度下检查滚动与裁切。
