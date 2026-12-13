using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KP
{
    public enum CaptchaVariant
    {
        ClassicNoiseLines = 0,     // Вариант 1: Точечный шум + перечёркивающие линии
        OverlappingChars = 1,      // Вариант 2: Плотное наложение цветных символов + дуги
        RotatedWave = 2,           // Вариант 3: Поворот каждого символа под разным углом + сетка
        DarkContrast = 3,          // Вариант 4: Тёмный графитовый фон + светлые перечёркнутые символы
        GeometricMesh = 4          // Вариант 5: Геометрические кольца шума + волновое смещение
    }

    public static class CaptchaHelper
    {
        private static readonly Random random = new Random();
        public const int VariantsCount = 5;

        public static string GenerateText()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
            StringBuilder result = new StringBuilder(4);
            for (int i = 0; i < 4; i++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }
            return result.ToString();
        }

        public static Bitmap GenerateImage(string text, int width, int height)
        {
            CaptchaVariant randomVariant = (CaptchaVariant)random.Next(VariantsCount);
            return GenerateImage(text, width, height, randomVariant);
        }

        public static Bitmap GenerateImage(string text, int width, int height, CaptchaVariant variant)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                switch (variant)
                {
                    case CaptchaVariant.OverlappingChars:
                        DrawOverlappingVariant(bmp, g, text, width, height);
                        break;
                    case CaptchaVariant.RotatedWave:
                        DrawRotatedWaveVariant(bmp, g, text, width, height);
                        break;
                    case CaptchaVariant.DarkContrast:
                        DrawDarkContrastVariant(bmp, g, text, width, height);
                        break;
                    case CaptchaVariant.GeometricMesh:
                        DrawGeometricMeshVariant(bmp, g, text, width, height);
                        break;
                    default:
                        DrawClassicVariant(bmp, g, text, width, height);
                        break;
                }
            }
            return bmp;
        }

        // Вариант 1: Классический точечный шум + перечёркивающие линии + разная высота
        private static void DrawClassicVariant(Bitmap bmp, Graphics g, string text, int width, int height)
        {
            g.Clear(Color.FromArgb(248, 250, 252));

            for (int i = 0; i < 180; i++)
            {
                bmp.SetPixel(random.Next(width), random.Next(height),
                    Color.FromArgb(random.Next(120, 210), random.Next(120, 210), random.Next(120, 210)));
            }

            using (Font font = new Font("Segoe UI", 20, FontStyle.Bold))
            {
                float currentX = 12;
                for (int i = 0; i < text.Length; i++)
                {
                    float y = random.Next(3, Math.Max(6, height - 34));
                    g.DrawString(text[i].ToString(), font, Brushes.Black, currentX, y);
                    currentX += random.Next(18, 24);
                }
            }

            using (Pen pen = new Pen(Color.FromArgb(100, 116, 139), 2))
            {
                for (int i = 0; i < 4; i++)
                {
                    g.DrawLine(pen, random.Next(width), random.Next(height), random.Next(width), random.Next(height));
                }
            }
        }

        // Вариант 2: Плотное наложение цветных символов друг на друга + кривые Безье
        private static void DrawOverlappingVariant(Bitmap bmp, Graphics g, string text, int width, int height)
        {
            g.Clear(Color.FromArgb(239, 246, 255));
            Color[] colors = { Color.FromArgb(15, 23, 42), Color.FromArgb(37, 99, 235), Color.FromArgb(185, 28, 28), Color.FromArgb(4, 120, 87) };

            using (Font font = new Font("Arial", 22, FontStyle.Bold | FontStyle.Italic))
            {
                float currentX = 14;
                for (int i = 0; i < text.Length; i++)
                {
                    float y = random.Next(2, Math.Max(5, height - 36));
                    using (SolidBrush brush = new SolidBrush(colors[i % colors.Length]))
                    {
                        g.DrawString(text[i].ToString(), font, brush, currentX, y);
                    }
                    // Малый шаг по X гарантирует наложение символов друг на друга
                    currentX += random.Next(13, 17);
                }
            }

            using (Pen pen = new Pen(Color.FromArgb(37, 99, 235), 2))
            {
                g.DrawBezier(pen,
                    new Point(0, random.Next(height)),
                    new Point(width / 3, random.Next(height)),
                    new Point(2 * width / 3, random.Next(height)),
                    new Point(width, random.Next(height)));
            }
        }

        // Вариант 3: Индивидуальный угол поворота каждого символа + диагональная сетка
        private static void DrawRotatedWaveVariant(Bitmap bmp, Graphics g, string text, int width, int height)
        {
            g.Clear(Color.White);

            using (Pen gridPen = new Pen(Color.FromArgb(203, 213, 225), 1))
            {
                for (int x = 0; x < width; x += 14)
                    g.DrawLine(gridPen, x, 0, x + 10, height);
            }

            using (Font font = new Font("Verdana", 19, FontStyle.Bold))
            {
                float currentX = 18;
                for (int i = 0; i < text.Length; i++)
                {
                    float y = (i % 2 == 0) ? 6 : Math.Max(8, height - 34);
                    float angle = random.Next(-28, 29);

                    GraphicsState state = g.Save();
                    g.TranslateTransform(currentX + 10, y + 14);
                    g.RotateTransform(angle);
                    g.DrawString(text[i].ToString(), font, Brushes.DarkSlateBlue, -10, -14);
                    g.Restore(state);

                    currentX += 22;
                }
            }

            using (Pen strikePen = new Pen(Color.Crimson, 2))
            {
                g.DrawLine(strikePen, 5, height / 2 + random.Next(-6, 7), width - 5, height / 2 + random.Next(-6, 7));
            }
        }

        // Вариант 4: Тёмный корпоративный фон Slate + светлые перечёркнутые символы
        private static void DrawDarkContrastVariant(Bitmap bmp, Graphics g, string text, int width, int height)
        {
            g.Clear(Color.FromArgb(15, 23, 42));

            for (int i = 0; i < 160; i++)
            {
                bmp.SetPixel(random.Next(width), random.Next(height), Color.FromArgb(56, 189, 248));
            }

            using (Font font = new Font("Consolas", 21, FontStyle.Bold))
            {
                float currentX = 12;
                for (int i = 0; i < text.Length; i++)
                {
                    float y = random.Next(3, Math.Max(6, height - 34));
                    g.DrawString(text[i].ToString(), font, Brushes.White, currentX, y);
                    currentX += random.Next(17, 23);
                }
            }

            using (Pen pen = new Pen(Color.FromArgb(56, 189, 248), 2))
            {
                g.DrawLine(pen, 0, random.Next(height), width, random.Next(height));
                g.DrawLine(pen, 0, random.Next(height), width, random.Next(height));
            }
        }

        // Вариант 5: Геометрический шум (кольца и эллипсы) + ступенчатое смещение символов
        private static void DrawGeometricMeshVariant(Bitmap bmp, Graphics g, string text, int width, int height)
        {
            g.Clear(Color.FromArgb(241, 245, 249));

            using (Pen circlePen = new Pen(Color.FromArgb(148, 163, 184), 1))
            {
                for (int i = 0; i < 14; i++)
                {
                    int r = random.Next(12, 32);
                    g.DrawEllipse(circlePen, random.Next(width - r), random.Next(height - r), r, r);
                }
            }

            using (Font font = new Font("Tahoma", 20, FontStyle.Bold | FontStyle.Strikeout))
            {
                float currentX = 12;
                for (int i = 0; i < text.Length; i++)
                {
                    float y = random.Next(3, Math.Max(6, height - 34));
                    g.DrawString(text[i].ToString(), font, Brushes.MidnightBlue, currentX, y);
                    currentX += random.Next(18, 24);
                }
            }
        }
    }
}
