
using SkiaSharp;
using System.Security.Cryptography;

namespace Comments.Server.Services
{
    public class CaptchaService
    {
        private const string Chars =
            "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        [Obsolete]
        public (string Code, byte[] Image) Generate()
        {
            string code = new string(
                Enumerable.Range(0, 6)
                    .Select(_ =>
                        Chars[RandomNumberGenerator.GetInt32(Chars.Length)])
                    .ToArray());

            var info = new SKImageInfo(
                220, 70,
                SKColorType.Rgba8888,
                SKAlphaType.Premul);

            using var surface = SKSurface.Create(info);
            var canvas = surface.Canvas;

            canvas.Clear(SKColors.White);

            // Рисуем случайные линии
            using var linePaint = new SKPaint
            {
                Color = SKColors.LightGray,
                StrokeWidth = 2f,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke
            };

            for (int i = 0; i < 10; i++)
            {
                float x1 = RandomNumberGenerator.GetInt32(220);
                float y1 = RandomNumberGenerator.GetInt32(70);
                float x2 = RandomNumberGenerator.GetInt32(220);
                float y2 = RandomNumberGenerator.GetInt32(70);

                canvas.DrawLine(x1, y1, x2, y2, linePaint);
            }

            // Рисуем символы CAPTCHA
            using var typeface = SKTypeface.FromFamilyName(
                "Arial",
                SKFontStyle.Bold);

            using var textPaint = new SKPaint();

            textPaint.Color = SKColors.DarkBlue;
            textPaint.TextSize = 34;
            textPaint.Typeface = SKTypeface.FromFamilyName(
                "Arial",
                SKFontStyle.Bold);
            textPaint.IsAntialias = true;

            for (int i = 0; i < code.Length; i++)
            {
                canvas.DrawText(
                    code[i].ToString(),
                    15 + i * 32,
                    48,
                    textPaint);
            }

            // Сохраняем PNG
            using var snapshot = surface.Snapshot();
            using var data = snapshot.Encode(
                SKEncodedImageFormat.Png, 100);

            return (code, data.ToArray());
        }
    }
}
