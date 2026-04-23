using System.Drawing;

namespace MovieAppSoftware.Infrastructure;

public static class UiTheme
{
    public static Color Background = Color.FromArgb(18, 18, 24);
    public static Color Surface = Color.FromArgb(24, 24, 32);
    public static Color SurfaceAlt = Color.FromArgb(40, 40, 52);

    public static Color Primary = Color.FromArgb(229, 9, 20);
    public static Color Secondary = Color.FromArgb(50, 50, 62);

    public static Color TextPrimary = Color.White;
    public static Color TextSecondary = Color.Gainsboro;
    public static Color TextMuted = Color.Silver;
    public static Color Accent = Color.Gold;

    public static Font TitleFont = new("Segoe UI", 18F, FontStyle.Bold);
    public static Font SubtitleFont = new("Segoe UI", 12F, FontStyle.Bold);
    public static Font DefaultFont = new("Segoe UI", 10F, FontStyle.Regular);
    public static Font SmallFont = new("Segoe UI", 9F, FontStyle.Regular);
}