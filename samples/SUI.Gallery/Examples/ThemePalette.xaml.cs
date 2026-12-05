using System.Windows.Controls;
using System.Windows.Media;

namespace SuiExamples;

public partial class ThemePalette : UserControl
{
    public ThemePalette()
    {
        InitializeComponent();

        HierarchyPalette.ItemsSource = ResolveTokens(
        [
            ("Background", "应用底色"),
            ("Surface", "卡片表面"),
            ("SurfaceAlt", "次级表面"),
            ("ControlFillSecondary", "辅填充底色"),
            ("Text", "主要文字"),
            ("TextSecondary", "辅助文字"),
            ("TextPlaceholder", "占位提示文字"),
            ("TextDisabled", "禁用文字"),
            ("Border", "常规边框"),
            ("BorderSubtle", "极细分隔线"),
            ("BorderHover", "悬停边框"),
            ("ControlBorderBottom", "输入底唇线"),
        ]);

        InteractionPalette.ItemsSource = ResolveTokens(
        [
            ("Accent", "主题强调色"),
            ("AccentHover", "强调悬停"),
            ("AccentPressed", "强调按下"),
            ("TextOnAccent", "强调色上文字"),
            ("Selected", "选中背景"),
            ("Focus", "键盘焦点框"),
            ("Hover", "普通悬停底"),
            ("Pressed", "普通按下底"),
            ("OverlayHover", "透明悬停叠层"),
            ("OverlayPressed", "透明按下叠层"),
            ("ScrollBarThumb", "滚动条滑块"),
            ("Disabled", "禁用控件底"),
        ]);

        SemanticPalette.ItemsSource = ResolveTokens(
        [
            ("Success", "成功前景"),
            ("SuccessSubtle", "成功浅底"),
            ("SuccessSubtleBorder", "成功柔边"),
            ("Warning", "告警前景"),
            ("WarningSubtle", "告警浅底"),
            ("WarningSubtleBorder", "告警柔边"),
            ("Danger", "危险前景"),
            ("DangerSubtle", "危险浅底"),
            ("DangerSubtleBorder", "危险柔边"),
            ("Info", "信息前景"),
            ("InfoSubtle", "信息浅底"),
            ("NeutralSubtle", "中性浅底"),
        ]);
    }

    private IEnumerable<object> ResolveTokens((string Name, string Role)[] colors) =>
        colors.Select(c =>
        {
            var key = $"SUI.Brush.{c.Name}";
            var brush = (SolidColorBrush)FindResource(key);
            var hex = brush.Color.A == 255
                ? $"#{brush.Color.R:X2}{brush.Color.G:X2}{brush.Color.B:X2}"
                : $"#{brush.Color.A:X2}{brush.Color.R:X2}{brush.Color.G:X2}{brush.Color.B:X2}";
            return new { c.Role, Key = key, Brush = brush, Hex = hex };
        }).ToList();
}
