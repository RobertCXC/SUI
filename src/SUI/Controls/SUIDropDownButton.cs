using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace SUI;

/// <summary>下拉浮层相对触发按钮的水平对齐方式。</summary>
public enum DropDownPlacement
{
    BottomLeft,
    BottomRight
}

/// <summary>带可定制弹出面板的下拉触发按钮，适合顶部配置浮层、筛选面板与多字段表单弹层。</summary>
[TemplatePart(Name = ToggleButtonPartName, Type = typeof(ToggleButton))]
[TemplatePart(Name = PopupPartName, Type = typeof(Popup))]
public class SUIDropDownButton : ContentControl
{
    private const string ToggleButtonPartName = "PART_ToggleButton";
    private const string PopupPartName = "PART_Popup";
    private const double PopupHorizontalShadowMargin = 10d;

    private ToggleButton? _toggleButton;
    private Popup? _popup;

    static SUIDropDownButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(SUIDropDownButton), new FrameworkPropertyMetadata(typeof(SUIDropDownButton)));
        FocusableProperty.OverrideMetadata(typeof(SUIDropDownButton), new FrameworkPropertyMetadata(false));
        IsTabStopProperty.OverrideMetadata(typeof(SUIDropDownButton), new FrameworkPropertyMetadata(false));
    }

    public static readonly DependencyProperty DropDownContentProperty = DependencyProperty.Register(
        nameof(DropDownContent), typeof(object), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(null));

    /// <summary>弹出面板内部展示的内容。</summary>
    public object? DropDownContent
    {
        get => GetValue(DropDownContentProperty);
        set => SetValue(DropDownContentProperty, value);
    }

    public static readonly DependencyProperty DropDownContentTemplateProperty = DependencyProperty.Register(
        nameof(DropDownContentTemplate), typeof(DataTemplate), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(null));

    /// <summary>弹出面板内容的数据模板。</summary>
    public DataTemplate? DropDownContentTemplate
    {
        get => (DataTemplate?)GetValue(DropDownContentTemplateProperty);
        set => SetValue(DropDownContentTemplateProperty, value);
    }

    public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
        nameof(IsDropDownOpen), typeof(bool), typeof(SUIDropDownButton),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>弹出面板当前是否处于展开状态。</summary>
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    public static readonly DependencyProperty ShowChevronProperty = DependencyProperty.Register(
        nameof(ShowChevron), typeof(bool), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(true));

    /// <summary>是否在按钮内容右侧显示下拉箭头。</summary>
    public bool ShowChevron
    {
        get => (bool)GetValue(ShowChevronProperty);
        set => SetValue(ShowChevronProperty, value);
    }

    public static readonly DependencyProperty DropDownPlacementProperty = DependencyProperty.Register(
        nameof(DropDownPlacement), typeof(DropDownPlacement), typeof(SUIDropDownButton),
        new FrameworkPropertyMetadata(DropDownPlacement.BottomLeft));

    /// <summary>弹出面板相对按钮的水平对齐方式（左对齐或右对齐）。</summary>
    public DropDownPlacement DropDownPlacement
    {
        get => (DropDownPlacement)GetValue(DropDownPlacementProperty);
        set => SetValue(DropDownPlacementProperty, value);
    }

    public static readonly DependencyProperty DropDownWidthProperty = DependencyProperty.Register(
        nameof(DropDownWidth), typeof(double), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(double.NaN));

    /// <summary>弹出面板固定宽度；默认 NaN 表示随内容自适应。</summary>
    public double DropDownWidth
    {
        get => (double)GetValue(DropDownWidthProperty);
        set => SetValue(DropDownWidthProperty, value);
    }

    public static readonly DependencyProperty DropDownMinWidthProperty = DependencyProperty.Register(
        nameof(DropDownMinWidth), typeof(double), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(0d));

    /// <summary>弹出面板最小宽度。</summary>
    public double DropDownMinWidth
    {
        get => (double)GetValue(DropDownMinWidthProperty);
        set => SetValue(DropDownMinWidthProperty, value);
    }

    public static readonly DependencyProperty DropDownMaxHeightProperty = DependencyProperty.Register(
        nameof(DropDownMaxHeight), typeof(double), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(double.PositiveInfinity));

    /// <summary>弹出面板最大高度。</summary>
    public double DropDownMaxHeight
    {
        get => (double)GetValue(DropDownMaxHeightProperty);
        set => SetValue(DropDownMaxHeightProperty, value);
    }

    public static readonly DependencyProperty DropDownPaddingProperty = DependencyProperty.Register(
        nameof(DropDownPadding), typeof(Thickness), typeof(SUIDropDownButton), new FrameworkPropertyMetadata(new Thickness(16)));

    /// <summary>弹出面板内边距（默认 16；使用自定义分段头部时可设为 0）。</summary>
    public Thickness DropDownPadding
    {
        get => (Thickness)GetValue(DropDownPaddingProperty);
        set => SetValue(DropDownPaddingProperty, value);
    }

    /// <summary>弹出面板展开后触发。</summary>
    public event EventHandler? DropDownOpened;

    /// <summary>弹出面板关闭后触发。</summary>
    public event EventHandler? DropDownClosed;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_toggleButton is not null)
            _toggleButton.PreviewKeyDown -= OnDropDownPreviewKeyDown;

        if (_popup is not null)
        {
            _popup.Opened -= OnPopupOpened;
            _popup.Closed -= OnPopupClosed;
            _popup.PreviewKeyDown -= OnDropDownPreviewKeyDown;
            _popup.CustomPopupPlacementCallback = null;
        }

        _toggleButton = GetTemplateChild(ToggleButtonPartName) as ToggleButton;
        _popup = GetTemplateChild(PopupPartName) as Popup;

        if (_toggleButton is not null)
            _toggleButton.PreviewKeyDown += OnDropDownPreviewKeyDown;

        if (_popup is not null)
        {
            _popup.Opened += OnPopupOpened;
            _popup.Closed += OnPopupClosed;
            _popup.PreviewKeyDown += OnDropDownPreviewKeyDown;
            _popup.CustomPopupPlacementCallback = PlacePopup;
        }
    }

    private CustomPopupPlacement[] PlacePopup(Size popupSize, Size targetSize, Point offset)
    {
        var x = DropDownPlacement == DropDownPlacement.BottomRight
            ? targetSize.Width - popupSize.Width + PopupHorizontalShadowMargin
            : -PopupHorizontalShadowMargin;
        var yBelow = targetSize.Height;
        var yAbove = -popupSize.Height;

        return
        [
            new CustomPopupPlacement(new Point(x, yBelow), PopupPrimaryAxis.Vertical),
            new CustomPopupPlacement(new Point(x, yAbove), PopupPrimaryAxis.Vertical)
        ];
    }

    private void OnPopupOpened(object? sender, EventArgs e)
    {
        if (_toggleButton?.IsKeyboardFocusWithin == true && _popup?.Child is FrameworkElement content)
            content.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));

        DropDownOpened?.Invoke(this, EventArgs.Empty);
    }

    private void OnPopupClosed(object? sender, EventArgs e) => DropDownClosed?.Invoke(this, EventArgs.Empty);

    private void OnDropDownPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || !IsDropDownOpen)
            return;

        SetCurrentValue(IsDropDownOpenProperty, false);
        e.Handled = true;
        _toggleButton?.Focus();
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new DropDownButtonAutomationPeer(this);

    private sealed class DropDownButtonAutomationPeer : FrameworkElementAutomationPeer
    {
        public DropDownButtonAutomationPeer(SUIDropDownButton owner) : base(owner) { }
        protected override string GetClassNameCore() => nameof(SUIDropDownButton);
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Button;
    }
}
