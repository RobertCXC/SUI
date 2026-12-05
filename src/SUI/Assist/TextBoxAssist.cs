using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SUI;

/// <summary>为 TextBox、PasswordBox 与 DatePicker 提供占位提示文字及密码明文切换辅助能力。</summary>
public static class TextBoxAssist
{
    private static bool _isSyncingPassword;

    /// <summary>输入内容为空时显示的占位提示；为 null 或空字符串时不显示。</summary>
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.RegisterAttached("PlaceholderText", typeof(string), typeof(TextBoxAssist),
            new FrameworkPropertyMetadata(null, OnPasswordAssistHookChanged));

    public static string? GetPlaceholderText(DependencyObject element) =>
        (string?)element.GetValue(PlaceholderTextProperty);

    public static void SetPlaceholderText(DependencyObject element, string? value) =>
        element.SetValue(PlaceholderTextProperty, value);

    /// <summary>是否在 PasswordBox 右侧显示明文切换按钮（“小眼睛”），默认 True。</summary>
    public static readonly DependencyProperty ShowPasswordRevealProperty =
        DependencyProperty.RegisterAttached("ShowPasswordReveal", typeof(bool), typeof(TextBoxAssist),
            new FrameworkPropertyMetadata(true, OnShowPasswordRevealChanged));

    public static bool GetShowPasswordReveal(DependencyObject element) =>
        (bool)element.GetValue(ShowPasswordRevealProperty);

    public static void SetShowPasswordReveal(DependencyObject element, bool value) =>
        element.SetValue(ShowPasswordRevealProperty, value);

    /// <summary>PasswordBox 当前是否处于明文显示状态，可双向控制或绑定。</summary>
    public static readonly DependencyProperty IsPasswordRevealedProperty =
        DependencyProperty.RegisterAttached("IsPasswordRevealed", typeof(bool), typeof(TextBoxAssist),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsPasswordRevealedChanged));

    public static bool GetIsPasswordRevealed(DependencyObject element) =>
        (bool)element.GetValue(IsPasswordRevealedProperty);

    public static void SetIsPasswordRevealed(DependencyObject element, bool value) =>
        element.SetValue(IsPasswordRevealedProperty, value);

    private static readonly DependencyPropertyKey IsEmptyPropertyKey =
        DependencyProperty.RegisterAttachedReadOnly("IsEmpty", typeof(bool), typeof(TextBoxAssist),
            new FrameworkPropertyMetadata(true));

    /// <summary>PasswordBox 当前是否没有输入内容（只读，由 SUI 自动维护）。</summary>
    public static readonly DependencyProperty IsEmptyProperty = IsEmptyPropertyKey.DependencyProperty;

    public static bool GetIsEmpty(DependencyObject element) => (bool)element.GetValue(IsEmptyProperty);

    /// <summary>内部模板挂接属性：在 SUI PasswordBox 样式应用后自动维护 IsEmpty 与禁用态复位。</summary>
    public static readonly DependencyProperty AttachPasswordHooksProperty =
        DependencyProperty.RegisterAttached("AttachPasswordHooks", typeof(bool), typeof(TextBoxAssist),
            new FrameworkPropertyMetadata(false, OnPasswordAssistHookChanged));

    public static bool GetAttachPasswordHooks(DependencyObject element) =>
        (bool)element.GetValue(AttachPasswordHooksProperty);

    public static void SetAttachPasswordHooks(DependencyObject element, bool value) =>
        element.SetValue(AttachPasswordHooksProperty, value);

    /// <summary>内部模板挂接属性：绑定 PasswordBox 模板中的明文编辑框与宿主密码同步。</summary>
    public static readonly DependencyProperty IsRevealHostProperty =
        DependencyProperty.RegisterAttached("IsRevealHost", typeof(bool), typeof(TextBoxAssist),
            new FrameworkPropertyMetadata(false, OnIsRevealHostChanged));

    public static bool GetIsRevealHost(DependencyObject element) =>
        (bool)element.GetValue(IsRevealHostProperty);

    public static void SetIsRevealHost(DependencyObject element, bool value) =>
        element.SetValue(IsRevealHostProperty, value);

    private static void OnPasswordAssistHookChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox passwordBox) return;

        passwordBox.PasswordChanged -= OnPasswordChanged;
        passwordBox.IsEnabledChanged -= OnPasswordBoxIsEnabledChanged;
        passwordBox.PasswordChanged += OnPasswordChanged;
        passwordBox.IsEnabledChanged += OnPasswordBoxIsEnabledChanged;
        UpdatePasswordState(passwordBox);
    }

    private static void OnShowPasswordRevealChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PasswordBox passwordBox && e.NewValue is false && GetIsPasswordRevealed(passwordBox))
        {
            SetIsPasswordRevealed(passwordBox, false);
        }
    }

    private static void OnPasswordBoxIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is PasswordBox passwordBox && !passwordBox.IsEnabled && GetIsPasswordRevealed(passwordBox))
        {
            SetIsPasswordRevealed(passwordBox, false);
        }
    }

    private static void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        var passwordBox = (PasswordBox)sender;
        UpdatePasswordState(passwordBox);

        if (!_isSyncingPassword && GetIsPasswordRevealed(passwordBox) && FindRevealTextBox(passwordBox) is { } revealBox)
        {
            _isSyncingPassword = true;
            try
            {
                if (!string.Equals(revealBox.Text, passwordBox.Password, StringComparison.Ordinal))
                {
                    revealBox.Text = passwordBox.Password;
                    revealBox.CaretIndex = revealBox.Text.Length;
                }
            }
            finally
            {
                _isSyncingPassword = false;
            }
        }
    }

    private static void OnIsPasswordRevealedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox passwordBox) return;
        if (!passwordBox.IsEnabled || !GetShowPasswordReveal(passwordBox))
        {
            if (e.NewValue is true)
                SetIsPasswordRevealed(passwordBox, false);
            return;
        }

        var revealBox = FindRevealTextBox(passwordBox);
        if (revealBox is null) return;

        var revealed = e.NewValue is true;
        _isSyncingPassword = true;
        try
        {
            if (revealed)
            {
                revealBox.Text = passwordBox.Password;
                passwordBox.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    if (!GetIsPasswordRevealed(passwordBox) || !revealBox.IsVisible) return;
                    revealBox.Focus();
                    revealBox.CaretIndex = revealBox.Text.Length;
                }));
            }
            else
            {
                revealBox.Text = string.Empty;
                passwordBox.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
                {
                    if (GetIsPasswordRevealed(passwordBox) || !passwordBox.IsEnabled) return;
                    passwordBox.Focus();
                }));
            }
        }
        finally
        {
            _isSyncingPassword = false;
        }
    }

    private static void OnIsRevealHostChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBox revealBox) return;
        revealBox.TextChanged -= OnRevealTextChanged;
        if (e.NewValue is true)
        {
            revealBox.TextChanged += OnRevealTextChanged;
            if (revealBox.TemplatedParent is PasswordBox pb && GetIsPasswordRevealed(pb))
            {
                _isSyncingPassword = true;
                try
                {
                    revealBox.Text = pb.Password;
                }
                finally
                {
                    _isSyncingPassword = false;
                }
            }
        }
    }

    private static void OnRevealTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncingPassword || sender is not TextBox revealBox || revealBox.TemplatedParent is not PasswordBox pb)
            return;
        if (!GetIsPasswordRevealed(pb))
            return;

        _isSyncingPassword = true;
        try
        {
            if (!string.Equals(pb.Password, revealBox.Text, StringComparison.Ordinal))
            {
                pb.Password = revealBox.Text;
            }
        }
        finally
        {
            _isSyncingPassword = false;
        }
    }

    private static TextBox? FindRevealTextBox(PasswordBox passwordBox) =>
        passwordBox.Template?.FindName("PART_RevealTextBox", passwordBox) as TextBox;

    private static void UpdatePasswordState(PasswordBox passwordBox)
    {
        using var password = passwordBox.SecurePassword;
        passwordBox.SetValue(IsEmptyPropertyKey, password.Length == 0);
    }
}
