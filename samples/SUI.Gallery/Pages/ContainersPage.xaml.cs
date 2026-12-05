using System.Windows;
using System.Windows.Controls;

namespace SUI.Gallery.Pages;

public partial class ContainersPage : UserControl
{
    private int _nextTabIndex = 4;

    public ContainersPage() => InitializeComponent();

    private void OnInteractiveCardClick(object sender, RoutedEventArgs e)
    {
        if (sender is SUICard card)
            ToastHost.Show($"已点击卡片「{card.Title}」。", InfoSeverity.Info, "SUICard 交互");
    }

    private void OnCardActionClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string name })
            ToastHost.Show($"已打开「{name}」的参数配置（未误触发卡片点击）。", InfoSeverity.Success, "ActionContent 插槽");
    }

    private void OnAddClosableTab(object sender, RoutedEventArgs e)
    {
        var idx = _nextTabIndex++;
        var tab = new TabItem
        {
            Header = $"工作文档 #{idx}",
            Content = new TextBlock
            {
                Margin = new Thickness(12),
                Text = $"这是动态创建的第 {idx} 个可关闭文档页。可使用右侧 ×、中键或 Ctrl+F4 关闭。",
                TextWrapping = TextWrapping.Wrap,
            },
        };
        ClosableTabs.Items.Add(tab);
        ClosableTabs.SelectedItem = tab;
    }

    private void OnResetClosableTabs(object sender, RoutedEventArgs e)
    {
        while (ClosableTabs.Items.Count > 1)
            ClosableTabs.Items.RemoveAt(ClosableTabs.Items.Count - 1);
        _nextTabIndex = 1;
        for (var i = 0; i < 3; i++) OnAddClosableTab(sender, e);
        ClosableTabs.SelectedIndex = 0;
    }
}
