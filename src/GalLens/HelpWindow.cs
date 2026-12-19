using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GalLens;

public sealed class HelpWindow : Window
{
    private const string Body = @"【三步开始】

顶部有「翻译工作台」和「服务与术语」两个页签：
翻译工作台放游戏窗口、字幕外观、窗口背景、识别与译文和常用快捷键；
「服务与术语」是独立配置页，放翻译服务（地址 / Key / 模型）和术语表。

① 选择游戏窗口
   下拉框里选你的游戏。列表没有就点「刷新列表」。
   游戏必须先切成「窗口」或「无边框窗口」，独占全屏截不到图。

② 框选台词区域
   点「框选台词区域」，在截图预览上拖一个框，只框文字。
   每个游戏会分别记住自己的框，下次自动恢复。

③ 填写翻译服务并开始
   接口地址、API Key、模型，填一次就记住。
   点「开始翻译」，切回游戏即可看到字幕。

【翻译中怎么操作】

· 按住 Alt 在字幕上拖动 —— 直接挪字幕位置，松手即保存
· 「重译」按钮 / Ctrl+Alt+R —— 文字没认错、但译文不满意时重来
· 「图像翻译」按钮 / Ctrl+Alt+V —— 让模型直接看图重翻这一屏
· Alt+H / 托盘菜单 —— 看最近的字幕历史
· 按住 Alt 时字幕上会出现「历史 / 重译 / 图像」三个小按钮
· 「移动字幕位置」按钮 / Alt+M —— 锁定拖动模式，适合精确微调
· Alt+T —— 开始 / 停止
· Alt+R —— 重新框选台词区域
· 点窗口的 X —— 收进托盘，翻译不中断；右键托盘图标可退出

【字幕外观】

字体、字号、颜色、描边、背景不透明度，改完立即生效。
描边在画面比较花的时候更好读；背景不透明度拉到 1 就是完全盖住原文。

【窗口背景】

左栏可以在「字幕外观 / 窗口背景」两个页签间切换。
点「选择壁纸…」可选本地 JPG / PNG / BMP / GIF（GIF 会动）。
「虚化」调节背景模糊程度；「暗化」越高原文越淡；「移除」恢复默认深色背景。
壁纸只影响主窗口外观，不参与屏幕截图与翻译。

【图像识别（OCR 认不准时）】

两条路：

· 自动 —— 当 OCR 认出来的东西明显是乱码（几乎没有假名/汉字，或者全是符号），
  程序自动把那一小块画面发给模型看图翻译。可在「翻译服务」里关掉。
· 手动 —— 按「图像翻译」或 Ctrl+Alt+V，直接把当前这一屏交给模型。
  适用于两种情况：文字认对了但译文不对；以及画面上根本不是可识别的文本
  （竖排、艺术字、标题、本身就是一张图）。

需要所选模型支持图像输入；换纯文本模型请关掉自动那条。

【术语表】

一行一个「日文=中文」，例如：

    遠野=远野
    ノエル=诺艾尔

它随每次请求一起发给模型，用来固定人名、地名、设定词的译法。
按游戏分别保存，关掉程序也不会丢；「清空」只清当前这个游戏。

【常见问题】

· 字幕不出现：游戏不在前台；或还没框选区域；或没填 API Key
· 全黑：游戏是独占全屏，改成无边框
· 识别乱：重新框选，框得紧一点，只框文字
· 报 401：Key 错了；报 402/429：余额不足或请求过频
";

    public HelpWindow()
    {
        Title = "GalLens 帮助";
        Width = 640;
        Height = 720;
        MinWidth = 520;
        MinHeight = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = HexBrush("#0E1116");
        FontFamily = new FontFamily("Microsoft YaHei UI");
        ResizeMode = ResizeMode.CanResizeWithGrip;

        var sections = new StackPanel { Margin = new Thickness(24, 4, 24, 18) };
        foreach (var (heading, text) in ParseSections(Body))
            sections.Children.Add(BuildSection(heading, text));

        var scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = sections
        };

        var header = new StackPanel { Margin = new Thickness(24, 20, 24, 14) };
        header.Children.Add(new TextBlock
        {
            Text = "使用帮助",
            FontSize = 22,
            FontWeight = FontWeights.Bold,
            Foreground = HexBrush("#E9EEF7")
        });
        header.Children.Add(new TextBlock
        {
            Text = "三步上手：选择窗口 → 框选台词 → 开始翻译",
            FontSize = 12,
            Foreground = HexBrush("#97A2B7"),
            Margin = new Thickness(0, 4, 0, 0)
        });

        var close = new Button { Content = "知道了", Width = 104, Height = 34 };
        close.Click += (_, _) => Close();

        var authorLink = new TextBlock
        {
            Text = "作者 ymkdr　·　github.com/ymkdr/GalLens",
            Foreground = HexBrush("#8FA8FF"),
            FontSize = 12,
            VerticalAlignment = VerticalAlignment.Center,
            Cursor = Cursors.Hand
        };
        authorLink.MouseLeftButtonUp += (_, _) => MainWindow.OpenUrl("https://github.com/ymkdr/GalLens");

        var footer = new DockPanel { Margin = new Thickness(24, 6, 24, 16) };
        DockPanel.SetDock(close, Dock.Right);
        footer.Children.Add(close);
        footer.Children.Add(authorLink);

        var dock = new DockPanel();
        DockPanel.SetDock(header, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        dock.Children.Add(header);
        dock.Children.Add(footer);
        dock.Children.Add(scroll);
        Content = dock;

        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };

        SourceInitialized += (_, _) =>
        {
            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            Native.UseDarkTitleBar(hwnd);
        };
    }

    private static Border BuildSection(string heading, string text)
    {
        var stack = new StackPanel();

        var head = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
        head.Children.Add(new Border
        {
            Width = 3,
            Height = 14,
            CornerRadius = new CornerRadius(1.5),
            Background = HexBrush("#8FA8FF"),
            Margin = new Thickness(0, 0, 8, 0),
            VerticalAlignment = VerticalAlignment.Center
        });
        head.Children.Add(new TextBlock
        {
            Text = heading,
            FontSize = 14,
            FontWeight = FontWeights.SemiBold,
            Foreground = HexBrush("#E9EEF7"),
            VerticalAlignment = VerticalAlignment.Center
        });
        stack.Children.Add(head);

        stack.Children.Add(new TextBlock
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            Foreground = HexBrush("#C6D0E0"),
            FontSize = 13,
            LineHeight = 22,
            LineStackingStrategy = LineStackingStrategy.BlockLineHeight
        });

        return new Border
        {
            Background = HexBrush("#151A22"),
            BorderBrush = HexBrush("#28303F"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(16, 13, 16, 14),
            Margin = new Thickness(0, 0, 0, 10),
            Child = stack
        };
    }

    private static IEnumerable<(string Title, string Text)> ParseSections(string body)
    {
        string? title = null;
        var sb = new StringBuilder();
        foreach (var raw in body.Replace("\r\n", "\n").Split('\n'))
        {
            var line = raw.TrimEnd();
            if (line.StartsWith("【") && line.EndsWith("】"))
            {
                if (title != null) yield return (title, sb.ToString().Trim());
                title = line.Trim('【', '】');
                sb.Clear();
            }
            else if (title != null)
            {
                sb.AppendLine(raw);
            }
        }
        if (title != null) yield return (title, sb.ToString().Trim());
    }

    private static SolidColorBrush HexBrush(string hex) =>
        (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
}