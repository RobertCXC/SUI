using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SUI.Gallery.Controls;
using SUI.Gallery.Pages;
using SUI.Navigation;

namespace SUI.Gallery;

public partial class MainWindow : Window
{
    private const string ManualUrl = "https://robertcxc.github.io/SUI/";
    private readonly Dictionary<string, UserControl> _cache = new();
    private readonly (string Key, string Title, string Glyph, bool IsFooter, Func<UserControl> Create)[] _catalog =
    [
        ("home", "概览", "\uE80F", false, () => new HomePage()),
        ("buttons", "按钮与菜单", "\uE8A7", false, () => new ButtonsPage()),
        ("text-inputs", "文本与数值", "\uE70F", false, () => new TextInputsPage()),
        ("selection", "选择与开关", "\uE73A", false, () => new SelectionPage()),
        ("pickers", "日期、时间与文件", "\uE787", false, () => new PickersPage()),
        ("data", "数据与列表", "\uE80A", false, () => new DataPage()),
        ("containers", "容器与标签页", "\uE737", false, () => new ContainersPage()),
        ("feedback", "反馈、弹窗与进度", "\uE946", false, () => new FeedbackPage()),
        ("navigation", "应用导航", "\uE700", false, () => new NavigationPage()),
        ("tokens", "设计基础", "\uE790", true, () => new TokensPage()),
    ];
    private readonly List<SUINavigationItem> _allItems;
    private List<SearchEntry>? _searchIndex;

    public MainWindow()
    {
        InitializeComponent();
        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        Height = Math.Min(Height, SystemParameters.WorkArea.Height);

        var mainItems = new List<SUINavigationItem>();
        var footerItems = new List<SUINavigationItem>();
        _allItems = new List<SUINavigationItem>();

        foreach (var page in _catalog)
        {
            var navItem = new SUINavigationItem
            {
                Key = page.Key,
                Title = page.Title,
                IconGlyph = page.Glyph,
            };
            _allItems.Add(navItem);
            if (page.IsFooter)
                footerItems.Add(navItem);
            else
                mainItems.Add(navItem);
        }

        Navigation.ItemsSource = mainItems;
        Navigation.FooterItemsSource = footerItems;
        Navigate("home");
    }

    private void Navigate(string key)
    {
        Search.Clear();
        Navigation.SelectedItem = _allItems.First(item => item.Key == key);
    }

    private UserControl GetPage(string key)
    {
        if (!_cache.TryGetValue(key, out var page))
        {
            page = _catalog.First(entry => entry.Key == key).Create();
            _cache.Add(key, page);
        }
        return page;
    }

    private void OnNavigationSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, Navigation)) return;
        if (e.AddedItems.Count != 1 || e.AddedItems[0] is not SUINavigationItem item) return;
        Search.Clear();
        PageHost.Content = GetPage(item.Key);
        Status.Text = $"{item.Title} · 切换分类后仍保留示例状态";
    }

    private List<SearchEntry> BuildSearchIndex() => _catalog.SelectMany(page =>
        FindExamples(GetPage(page.Key)).Select(example => new SearchEntry(page.Key, page.Title, example))).ToList();

    private static IEnumerable<Example> FindExamples(DependencyObject root)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            if (child is Example example)
                yield return example;
            else
                foreach (var descendant in FindExamples(child)) yield return descendant;
        }
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        var terms = Search.Text.Normalize(NormalizationForm.FormKC)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (terms.Length == 0)
        {
            SearchPanel.Visibility = Visibility.Collapsed;
            PageHost.Visibility = Visibility.Visible;
            SearchResults.ItemsSource = null;
            return;
        }

        _searchIndex ??= BuildSearchIndex();
        var matches = _searchIndex.Where(entry => terms.All(term => Contains(entry.Text, term)))
            .OrderByDescending(entry => terms.Count(term => Contains(entry.Title, term) || Contains(entry.ControlTag, term)))
            .ThenByDescending(entry => terms.Count(term => Contains(entry.Example.SearchKeywords, term)))
            .ToList();

        PageHost.Visibility = Visibility.Hidden;
        SearchPanel.Visibility = Visibility.Visible;
        SearchResults.ItemsSource = matches;
        SearchResults.Visibility = matches.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        SearchResults.SelectedIndex = matches.Count == 0 ? -1 : 0;
        if (matches.Count > 0) SearchResults.ScrollIntoView(matches[0]);
        SearchSummary.Text = matches.Count == 0
            ? "没有匹配的示例。试试「SUINumberBox」「弹窗」「SUI.Switch」或「SUI.DataGrid.Compact」。"
            : $"找到 {matches.Count} 个示例。按 ↑ / ↓ 选择，Enter 打开，Esc 返回。";
    }

    private static bool Contains(string text, string term) => text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.K && Keyboard.Modifiers == ModifierKeys.Control)
        {
            Search.Focus();
            Search.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && SearchPanel.IsVisible)
        {
            Search.Focus();
            Search.Clear();
            e.Handled = true;
        }
        else if (SearchPanel.IsVisible && (Search.IsKeyboardFocused || SearchResults.IsKeyboardFocusWithin))
        {
            if (e.Key == Key.Enter && SearchResults.SelectedItem is SearchEntry entry)
            {
                OpenSearchResult(entry);
                e.Handled = true;
            }
            else if (Search.IsKeyboardFocused && (e.Key == Key.Up || e.Key == Key.Down) && SearchResults.Items.Count > 0)
            {
                var step = e.Key == Key.Down ? 1 : -1;
                SearchResults.SelectedIndex = (SearchResults.SelectedIndex + step + SearchResults.Items.Count) % SearchResults.Items.Count;
                SearchResults.ScrollIntoView(SearchResults.SelectedItem);
                e.Handled = true;
            }
        }
    }

    private void OnSearchResultClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(SearchResults, source) is ListBoxItem { Content: SearchEntry entry })
        {
            OpenSearchResult(entry);
            e.Handled = true;
        }
    }

    private void OpenSearchResult(SearchEntry entry)
    {
        Navigate(entry.PageKey);
        Status.Text = $"{entry.Category} / {entry.Title}";
        Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() =>
        {
            var example = entry.Example;
            if (!example.IsVisible) return;
            example.Focus();

            // Nested tabs can request scrolling during Loaded. Position the example after layout settles.
            var ancestor = VisualTreeHelper.GetParent(example);
            while (ancestor is not null && ancestor is not ScrollViewer)
                ancestor = VisualTreeHelper.GetParent(ancestor);

            if (ancestor is ScrollViewer scrollViewer)
            {
                var top = example.TranslatePoint(new Point(), scrollViewer).Y;
                scrollViewer.ScrollToVerticalOffset(Math.Max(0, scrollViewer.VerticalOffset + top - 16));
            }
        }));
    }

    private void OnPageAction(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not Button { Tag: string tag } button) return;
        if (_catalog.Any(page => page.Key == tag))
        {
            Navigate(tag);
        }
        else if (tag == "manual" || button.TemplatedParent is Example)
        {
            var url = tag == "manual" ? ManualUrl : ManualUrl + "#" + Uri.EscapeDataString(tag);
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Win32Exception)
            {
                Status.Text = "无法打开浏览器。可访问 robertcxc.github.io/SUI/ 查看使用手册。";
            }
            e.Handled = true;
        }
    }

    private sealed class SearchEntry(string pageKey, string category, Example example)
    {
        public string PageKey { get; } = pageKey;
        public string Category { get; } = category;
        public Example Example { get; } = example;
        public string Title => Example.Title;
        public string ControlTag => Example.ControlTag ?? string.Empty;
        public string Text { get; } = $"{category} {example.Title} {example.ControlTag} {example.SearchKeywords} {example.Description} {example.Hint}".Normalize(NormalizationForm.FormKC);
    }
}
