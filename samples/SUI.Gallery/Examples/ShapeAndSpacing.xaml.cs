using System.Windows.Controls;

namespace SuiExamples;

public partial class ShapeAndSpacing : UserControl
{
    public ShapeAndSpacing()
    {
        InitializeComponent();
        Spacing.ItemsSource = Enumerable.Range(1, 4).Select(i =>
        {
            var key = $"SUI.Space.{i}";
            var value = (double)FindResource(key);
            return new { Label = $"{key} · {value:0} px", Value = value };
        }).ToList();

        (string Key, string Desc)[] heightTokens =
        [
            ("SUI.Control.PillHeight.Compact", "紧凑筛选药丸"),
            ("SUI.Control.Height.Compact", "高密度行内与工具栏"),
            ("SUI.Control.Height", "标准表单与按钮"),
            ("SUI.Control.TabHeight", "标签页头条"),
        ];
        Heights.ItemsSource = heightTokens.Select(h =>
        {
            var value = (double)FindResource(h.Key);
            return new { Label = h.Desc, Value = value, ValueText = $"{value:0} px" };
        }).ToList();
    }
}
