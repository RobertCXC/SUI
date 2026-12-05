using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace SUI.Gallery.Controls;

/// <summary>Groups a live preview with its control tag, description and interaction hints.</summary>
public class Example : ContentControl
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(Example));
    public static readonly DependencyProperty ControlTagProperty = DependencyProperty.Register(nameof(ControlTag), typeof(string), typeof(Example));
    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(nameof(Description), typeof(string), typeof(Example));
    public static readonly DependencyProperty HintProperty = DependencyProperty.Register(nameof(Hint), typeof(string), typeof(Example));
    public static readonly DependencyProperty ManualSectionProperty = DependencyProperty.Register(nameof(ManualSection), typeof(string), typeof(Example));

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string ControlTag { get => (string)GetValue(ControlTagProperty); set => SetValue(ControlTagProperty, value); }
    public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
    public string Hint { get => (string)GetValue(HintProperty); set => SetValue(HintProperty, value); }
    public string ManualSection { get => (string)GetValue(ManualSectionProperty); set => SetValue(ManualSectionProperty, value); }
    public string SearchKeywords { get; set; } = string.Empty;

    protected override AutomationPeer OnCreateAutomationPeer() => new ExampleAutomationPeer(this);
}

/// <summary>Attached helper allowing jump chips to scroll to a named Example in the current page.</summary>
public static class ExampleJump
{
    public static readonly DependencyProperty TargetProperty = DependencyProperty.RegisterAttached(
        "Target",
        typeof(FrameworkElement),
        typeof(ExampleJump),
        new PropertyMetadata(null, OnTargetChanged));

    public static FrameworkElement? GetTarget(DependencyObject obj) => (FrameworkElement?)obj.GetValue(TargetProperty);
    public static void SetTarget(DependencyObject obj, FrameworkElement? value) => obj.SetValue(TargetProperty, value);

    private static void OnTargetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Button button) return;
        button.Click -= OnJumpClick;
        if (e.NewValue is not null)
        {
            button.Click += OnJumpClick;
        }
    }

    private static void OnJumpClick(object sender, RoutedEventArgs e)
    {
        if (sender is not DependencyObject source) return;
        var target = GetTarget(source);
        if (target is null || !target.IsVisible) return;

        var ancestor = VisualTreeHelper.GetParent(target);
        while (ancestor is not null && ancestor is not ScrollViewer)
            ancestor = VisualTreeHelper.GetParent(ancestor);

        if (ancestor is ScrollViewer scrollViewer)
        {
            var top = target.TranslatePoint(new Point(), scrollViewer).Y;
            scrollViewer.ScrollToVerticalOffset(Math.Max(0, scrollViewer.VerticalOffset + top - 16));
        }

        target.Focus();
    }
}

internal sealed class ExampleAutomationPeer(Example owner) : FrameworkElementAutomationPeer(owner)
{
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;
    protected override string GetClassNameCore() => nameof(Example);
    protected override string GetNameCore() => ((Example)Owner).Title ?? base.GetNameCore();
}
