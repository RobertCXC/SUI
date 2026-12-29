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
        UpdateSegmentedSummary();
    }

    private void OnPillChanged(object sender, RoutedEventArgs e) => UpdatePillSummary();

    private void OnSegmentedChanged(object sender, RoutedEventArgs e) => UpdateSegmentedSummary();

    private void OnSegmentedListChanged(object sender, SelectionChangedEventArgs e) => UpdateSegmentedSummary();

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

    private void UpdateSegmentedSummary()
    {
        if (SegmentedSummary is null ||
            SegmentedParityGroup is null ||
            SegmentedViewGroup is null ||
            SegmentedStopBitsGroup is null ||
            SegmentedLogicGroup is null ||
            SegmentedListBox is null ||
            SegmentedCompactListBox is null)
        {
            return;
        }

        static string GetCheckedText(Panel panel) =>
            panel.Children.OfType<RadioButton>()
                .FirstOrDefault(r => r.IsChecked == true)?.Content?.ToString() ?? "无";

        static string GetSelectedListText(ListBox listBox) =>
            (listBox.SelectedItem as ListBoxItem)?.Content?.ToString()
            ?? listBox.SelectedItem?.ToString()
            ?? "无";

        var parity = GetCheckedText(SegmentedParityGroup);
        var view = GetCheckedText(SegmentedViewGroup);
        var stopBits = GetCheckedText(SegmentedStopBitsGroup);
        var logic = GetCheckedText(SegmentedLogicGroup);
        var listMode = GetSelectedListText(SegmentedListBox);
        var encoding = GetSelectedListText(SegmentedCompactListBox);

        SegmentedSummary.Text =
            $"当前分段状态 · 校验位：{parity}  |  视图：{view}  |  停止位：{stopBits}  |  逻辑：{logic}  |  列表版：{listMode} / {encoding}";
    }
}