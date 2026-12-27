
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PolesieDataValidation.Services;

public class CaptchaService
{
    private const string Characters =
        "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private readonly Random _random = new();

    public string GenerateCode(int length = 5)
    {
        char[] result = new char[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = Characters[_random.Next(Characters.Length)];
        }

        return new string(result);
    }

    public BitmapSource GenerateImage(string code)
    {
        const int width = 280;
        const int height = 90;

        var visual = new DrawingVisual();

        using (DrawingContext drawing = visual.RenderOpen())
        {
            drawing.DrawRectangle(
                Brushes.WhiteSmoke,
                null,
                new Rect(0, 0, width, height));

            for (int i = 0; i < 10; i++)
            {
                var pen = new Pen(
                    new SolidColorBrush(Color.FromRgb(
                        (byte)_random.Next(100, 190),
                        (byte)_random.Next(100, 190),
                        (byte)_random.Next(100, 190))),
                    1.5);

                drawing.DrawLine(
                    pen,
                    new Point(_random.Next(width), _random.Next(height)),
                    new Point(_random.Next(width), _random.Next(height)));
            }

            for (int i = 0; i < code.Length; i++)
            {
                var text = new FormattedText(
                    code[i].ToString(),
                    CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Arial"),
                    38,
                    Brushes.DarkBlue,
                    96);

                double x = 22 + i * 48;
                double y = _random.Next(15, 35);
                double angle = _random.Next(-20, 21);

                drawing.PushTransform(
                    new RotateTransform(angle, x + 15, y + 20));

                drawing.DrawText(text, new Point(x, y));

                drawing.Pop();
            }

            for (int i = 0; i < 100; i++)
            {
                drawing.DrawEllipse(
                    Brushes.Gray,
                    null,
                    new Point(_random.Next(width), _random.Next(height)),
                    1,
                    1);
            }
        }

        var bitmap = new RenderTargetBitmap(
            width, height, 96, 96, PixelFormats.Pbgra32);

        bitmap.Render(visual);
        bitmap.Freeze();

        return bitmap;
    }

    public bool Validate(string enteredCode, string actualCode)
    {
        return !string.IsNullOrWhiteSpace(enteredCode) &&
               string.Equals(
                   enteredCode.Trim(),
                   actualCode,
                   StringComparison.OrdinalIgnoreCase);
    }
}
