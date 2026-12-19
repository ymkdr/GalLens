using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace GalLens;

/// <summary>
/// 主窗口的背景壁纸层：静态图片或 GIF 动图，支持虚化与暗化。
/// 只负责背景的加载与播放，不参与翻译业务逻辑。
/// </summary>
public sealed class WallpaperController
{
    private readonly Image _image;
    private readonly Border _shade;
    private readonly BlurEffect _blur = new() { KernelType = KernelType.Gaussian, RenderingBias = RenderingBias.Performance };
    private readonly DispatcherTimer _timer = new();
    private IReadOnlyList<BitmapSource>? _frames;
    private int[] _delays = Array.Empty<int>();
    private int _index;
    private bool _visible = true;

    public string? Error { get; private set; }
    public bool HasImage { get; private set; }
    public bool IsAnimated => _frames is { Count: > 1 };

    public WallpaperController(Image image, Border shade)
    {
        _image = image;
        _shade = shade;
        _image.Effect = _blur;
        _timer.Tick += OnTick;
    }

    public void SetBlur(double radius)
    {
        _blur.Radius = Math.Clamp(radius, 0, 64);
        // 模糊会把元素边缘向内收，放大一点避免窗口四周出现毛边。
        double m = _blur.Radius + 2;
        _image.Margin = new Thickness(-m, -m, -m, -m);
    }

    public void SetDim(double dim) => _shade.Opacity = Math.Clamp(dim, 0, 1);

    public void SetVisible(bool visible)
    {
        _visible = visible;
        if (visible)
        {
            if (_frames is { Count: > 1 }) _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    /// <summary>加载 / 刷新壁纸。path 为空或加载失败会清空背景。</summary>
    public void Load(string? path)
    {
        _timer.Stop();
        _frames = null;
        _delays = Array.Empty<int>();
        _index = 0;
        Error = null;
        HasImage = false;

        if (string.IsNullOrWhiteSpace(path))
        {
            _image.Source = null;
            return;
        }

        if (!File.Exists(path))
        {
            Error = "壁纸文件不存在";
            _image.Source = null;
            return;
        }

        try
        {
            if (IsGif(path)) LoadGif(path);
            else LoadStill(path);
            HasImage = _image.Source != null;
            if (HasImage && IsAnimated && _visible) _timer.Start();
        }
        catch (Exception ex)
        {
            Error = "壁纸加载失败：" + ex.Message;
            _frames = null;
            _image.Source = null;
            HasImage = false;
        }
    }

    private static bool IsGif(string path) =>
        Path.GetExtension(path).Equals(".gif", StringComparison.OrdinalIgnoreCase);

    private void LoadStill(string path)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
        bmp.UriSource = new Uri(path, UriKind.Absolute);
        bmp.EndInit();
        bmp.Freeze();
        _image.Source = bmp;
    }

    private void LoadGif(string path)
    {
        using var fs = File.OpenRead(path);
        var decoder = new GifBitmapDecoder(fs, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var frames = new List<BitmapSource>();
        var delays = new List<int>();
        foreach (var frame in decoder.Frames)
        {
            frames.Add(frame);
            delays.Add(ReadDelay(frame));
        }
        if (frames.Count == 0)
        {
            _image.Source = null;
            return;
        }
        _frames = frames;
        _delays = delays.ToArray();
        _index = 0;
        _image.Source = _frames[0];
        _timer.Interval = TimeSpan.FromMilliseconds(_delays[0]);
    }

    private static int ReadDelay(BitmapFrame frame)
    {
        try
        {
            if (frame.Metadata is BitmapMetadata md && md.ContainsQuery("/grctlext/Delay"))
            {
                if (md.GetQuery("/grctlext/Delay") is ushort d && d > 0)
                    return Math.Clamp(d * 10, 20, 2000);
            }
        }
        catch
        {
        }
        return 100;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_frames is not { Count: > 1 } frames)
        {
            _timer.Stop();
            return;
        }
        _index = (_index + 1) % frames.Count;
        _image.Source = frames[_index];
        _timer.Interval = TimeSpan.FromMilliseconds(_delays[_index]);
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTick;
        _frames = null;
        _image.Source = null;
        _image.Effect = null;
    }
}