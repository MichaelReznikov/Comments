using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.Fonts;
using System.Security.Cryptography;

namespace Comments.Server.Services
{
    public class CaptchaService
    {
        private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public (string Code, byte[] Image) Generate()
        {
            string code = new string(
                Enumerable.Range(0, 6)
                    .Select(_ => Chars[RandomNumberGenerator.GetInt32(Chars.Length)])
                    .ToArray());

            using var image = new Image<Rgba32>(220, 70);

            image.Mutate(ctx =>
            {
                ctx.Fill(Color.White);

                var font = SystemFonts.CreateFont("Arial", 34, FontStyle.Bold);

                for (int i = 0; i < code.Length; i++)
                {
                    ctx.DrawText(
                        code[i].ToString(),
                        font,
                        Color.DarkBlue,
                        new PointF(15 + i * 32, 12));
                }

                var pen = Pens.Solid(Color.LightGray, 2f);

                for (int i = 0; i < 10; i++)
                {
                    var points = new[]
                    {
                        new PointF(
                            RandomNumberGenerator.GetInt32(220),
                            RandomNumberGenerator.GetInt32(70)),
                        new PointF(
                            RandomNumberGenerator.GetInt32(220),
                            RandomNumberGenerator.GetInt32(70))
                    };

                    ctx.DrawLine(pen, points); // або ctx.DrawLines(pen, points)
                }
            });

            using var ms = new MemoryStream();
            image.SaveAsPng(ms);

            return (code, ms.ToArray());
        }
    }
}