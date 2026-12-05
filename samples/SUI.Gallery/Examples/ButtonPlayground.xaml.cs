using System.Windows;
using System.Windows.Controls;

namespace SuiExamples;

public partial class ButtonPlayground : UserControl
{
    private int _previewClicks;

    public ButtonPlayground()
    {
        InitializeComponent();
        UpdatePreview();
    }

    private void OnPreviewClick(object sender, RoutedEventArgs e) => PreviewResult.Text = $"已点击 {++_previewClicks} 次";
    private void OnPlaygroundChanged(object sender, RoutedEventArgs e) => UpdatePreview();

    private void UpdatePreview()
    {
        if (Preview is null || Variant is null || ButtonText is null || DisablePreview is null || CompactPreview is null || AppliedStyleKey is null) return;
        var variant = (Variant.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Default";
        var isCompact = CompactPreview.IsChecked == true;
        var styleKey = (variant, isCompact) switch
        {
            ("Default", false) => null,
            ("Default", true) => "SUI.Button.Compact",
            (_, true) => $"SUI.Button.{variant}.Compact",
            (_, false) => $"SUI.Button.{variant}",
        };

        Preview.Content = ButtonText.Text;
        Preview.Style = styleKey is null ? (Style)FindResource(typeof(Button)) : (Style)FindResource(styleKey);
        Preview.IsEnabled = DisablePreview.IsChecked != true;
        AppliedStyleKey.Text = styleKey is null ? "Style: 默认 (Default · 32px)" : $"Style: {styleKey}";
    }
}
