using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GalLens;

/// <summary>最近的字幕历史，只存在内存里，退出即清。</summary>
public sealed class HistoryWindow : Window
{
    public HistoryWindow(IReadOnlyList<(string Jp, string Zh)> entries)
    {
        Title = "字幕历史";
        Width = 660;
        Height = 560;
        MinWidth = 480;
        MinHeight = 360;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = HexBrush("#0E1116");
        FontFamily = new FontFamily("Microsoft YaHei UI");
        ResizeMode = ResizeMode.CanResizeWithGrip;

        var root = new Grid { Margin = new Thickness(22, 18, 22, 18) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var header = new Grid { Margin = new Thickness(0, 0, 0, 12) };
        var titleBlock = new StackPanel();
        titleBlock.Children.Add(new TextBlock { Text = "字幕历史", FontSize = 20, FontWeight = FontWeights.Bold });
        titleBlock.Children.Add(new TextBlock
        {
            Text = "最近读到的原句与译文 · 只在本次运行中保留",
            FontSize = 12,
            Foreground = HexBrush("#97A2B7"),
            Margin = new Thickness(0, 3, 0, 0)
        });
        var count = new TextBlock
        {
            Text = entries.Count + " 条",
            FontSize = 12,
            Foreground = HexBrush("#8FA8FF"),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, 2)
        };
        header.Children.Add(titleBlock);
        header.Children.Add(count);
        Grid.SetRow(header, 0);
        root.Children.Add(header);

        var list = new ListBox
        {
            Background = HexBrush("#151A22"),
            BorderBrush = HexBrush("#28303F"),
            BorderThickness = new Thickness(1),
            FontSize = 13,
            Padding = new Thickness(6)
        };

        foreach (var (jp, zh) in entries)
        {
            var panel = new StackPanel { Margin = new Thickness(4, 2, 4, 8) };
            panel.Children.Add(new TextBlock
            {
                Text = jp.Replace("\n", " "),
                Foreground = HexBrush("#8E9AB0"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap
            });
            panel.Children.Add(new TextBlock
            {
                Text = zh.Replace("\n", " "),
                Foreground = HexBrush("#E9EEF7"),
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 3, 0, 0)
            });
            list.Items.Add(panel);
        }

        if (entries.Count == 0)
            list.Items.Add(new TextBlock
            {
                Text = "还没有记录。翻译几句之后再看。",
                Foreground = HexBrush("#97A2B7"),
                Margin = new Thickness(10, 12, 10, 12)
            });

        Grid.SetRow(list, 1);
        root.Children.Add(list);

        var close = new Button
        {
            Content = "关闭",
            Width = 100,
            Height = 34,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 12, 0, 0)
        };
        close.Click += (_, _) => Close();
        Grid.SetRow(close, 2);
        root.Children.Add(close);

        Content = root;

        SourceInitialized += (_, _) =>
            Native.UseDarkTitleBar(new System.Windows.Interop.WindowInteropHelper(this).Handle);
    }

    private static SolidColorBrush HexBrush(string hex) =>
        (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
}