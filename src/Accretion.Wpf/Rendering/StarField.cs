using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Accretion.Wpf.Rendering;

/// <summary>Decorative background of faint stars, regenerated when the window is resized.</summary>
public static class StarField
{
    private static readonly Brush[] StarBrushes =
    {
        Frozen(Color.FromArgb(0x70, 0xFF, 0xFF, 0xFF)),
        Frozen(Color.FromArgb(0x50, 0xB8, 0xC8, 0xFF)),
        Frozen(Color.FromArgb(0x40, 0xFF, 0xE8, 0xC8)),
    };

    public static void Populate(Canvas canvas, Size size, int seed = 3080)
    {
        canvas.Children.Clear();
        var random = new Random(seed);
        int count = (int)(size.Width * size.Height / 5000);

        for (int i = 0; i < count; i++)
        {
            double diameter = 0.6 + random.NextDouble() * random.NextDouble() * 2.4;
            var star = new Ellipse
            {
                Width = diameter,
                Height = diameter,
                Fill = StarBrushes[random.Next(StarBrushes.Length)],
                IsHitTestVisible = false,
            };
            Canvas.SetLeft(star, random.NextDouble() * size.Width);
            Canvas.SetTop(star, random.NextDouble() * size.Height);
            canvas.Children.Add(star);
        }
    }

    private static Brush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
