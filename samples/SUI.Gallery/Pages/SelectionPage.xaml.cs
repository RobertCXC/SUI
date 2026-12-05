using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace SUI.Gallery.Pages;

public partial class SelectionPage : UserControl
{
    public SelectionPage()
    {
        InitializeComponent();
        UpdatePillSummary();
    }

    private void OnPillChanged(object sender, RoutedEventArgs e) => UpdatePillSummary();

    private void UpdatePillSummary()
    {
        if (PillSummary is null || RadioPillGroup is null || TogglePillGroup is null || CompactPillGroup is null) return;

        var category = RadioPillGroup.Children.OfType<RadioButton>()
            .FirstOrDefault(r => r.IsChecked == true)?.Content?.ToString() ?? "无";

        var conditions = TogglePillGroup.Children.OfType<ToggleButton>()
            .Where(t => t.IsChecked == true)
            .Select(t => t.Content?.ToString() ?? string.Empty)
            .Where(s => s.Length > 0)
            .ToList();

        var compactRadio = CompactPillGroup.Children.OfType<RadioButton>()
            .FirstOrDefault(r => r.IsChecked == true)?.Content?.ToString() ?? "无";

        var compactFlags = CompactPillGroup.Children.OfType<ToggleButton>()
            .Where(t => t.IsChecked == true)
            .Select(t => t.Content?.ToString() ?? string.Empty)
            .Where(s => s.Length > 0)
            .ToList();

        var condText = conditions.Count == 0 ? "无" : string.Join(" / ", conditions);
        var compactText = compactFlags.Count == 0 ? compactRadio : $"{compactRadio} + {string.Join(" / ", compactFlags)}";
        PillSummary.Text = $"当前筛选状态 · 分栏：{category}  |  条件：{condText}  |  标题栏：{compactText}";
    }
}
