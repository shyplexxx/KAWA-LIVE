using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;


namespace KP
{
    public static class PhotoStorage
    {
        public static string GetPhotoDirectory()
        {
            string commonAppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string photoDir = Path.Combine(commonAppData, "MotoSalon", "photo");

            // Если папки нет (запуск из Visual Studio или папку удалили вручную) — создаём заново
            if (!Directory.Exists(photoDir))
            {
                Directory.CreateDirectory(photoDir);

                // Если в папке с .exe лежат стартовые фото (при запуске из VS) — подтягиваем их
                string localFallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo");
                if (Directory.Exists(localFallback))
                {
                    foreach (string file in Directory.GetFiles(localFallback))
                    {
                        string dest = Path.Combine(photoDir, Path.GetFileName(file));
                        if (!File.Exists(dest))
                            File.Copy(file, dest, true);
                    }
                }
            }

            return photoDir;
        }

        // Полный путь к файлу по имени из БД
        public static string GetFullPath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return string.Empty;
            return Path.Combine(GetPhotoDirectory(), Path.GetFileName(fileName));
        }

        // Безопасная загрузка картинки без блокировки файла на диске
        public static Image LoadImageSafe(string fileName)
        {
            // 1. Пытаемся загрузить конкретное фото товара
            Image targetImg = TryReadImageFromDisk(GetFullPath(fileName));
            if (targetImg != null)
                return targetImg;

            // 2. Если фото не найдено или переименовано — подставляем твой фирменный default.jpg
            string defaultPath = GetFullPath("default.jpg");
            if (!File.Exists(defaultPath))
            {
                // Если default.jpg еще лежит в папке с .exe (при тесте из VS) — подтягиваем его
                string localDefault = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo", "default.jpg");
                if (File.Exists(localDefault))
                {
                    try { File.Copy(localDefault, defaultPath, true); } catch { }
                }
            }

            Image defaultImg = TryReadImageFromDisk(defaultPath);
            if (defaultImg != null)
                return defaultImg;

            // 3. Последний рубеж: если преподаватель снес всю папку целиком — рисуем заглушку кодом
            return CreatePlaceholderImage();
        }

        public static Image CreatePlaceholderImage()
        {
            int w = 400;
            int h = 300;
            Bitmap bmp = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // Мягкий фон карточки (#F8FAFC)
                g.Clear(Color.FromArgb(248, 250, 252));

                // Тонкая пунктирная рамка внутри
                using (Pen dashPen = new Pen(Color.FromArgb(203, 213, 225), 2f))
                {
                    dashPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawRectangle(dashPen, 20, 20, w - 40, h - 40);
                }

                // Иконка перечеркнутого кадра / камеры по центру
                using (Pen iconPen = new Pen(Color.FromArgb(148, 163, 184), 2.5f))
                {
                    g.DrawRectangle(iconPen, w / 2 - 28, h / 2 - 42, 56, 40);
                    g.DrawEllipse(iconPen, w / 2 - 10, h / 2 - 32, 20, 20);
                    g.DrawLine(iconPen, w / 2 - 34, h / 2 - 46, w / 2 + 34, h / 2 + 4);
                }

                // Текст под иконкой
                using (Font titleFont = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold))
                using (Font subFont = new Font("Segoe UI", 9.5f))
                using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(148, 163, 184)))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };

                    g.DrawString("Изображение отсутствует", titleFont, titleBrush, new RectangleF(20, h / 2 + 12, w - 40, 26), sf);
                    g.DrawString("Файл не найден или был перемещён", subFont, subBrush, new RectangleF(20, h / 2 + 36, w - 40, 22), sf);
                }
            }

            return bmp;
        }

        private static Image TryReadImageFromDisk(string fullPath)
        {
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath))
                return null;

            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                using (var ms = new MemoryStream(bytes))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }

        // Безопасное копирование нового фото при добавлении/редактировании товара
        public static string SaveNewPhoto(string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
                return string.Empty;

            // Проверяем, что файл действительно является картинкой (защита от переименованного .txt)
            using (var testImg = Image.FromFile(sourceFilePath)) { }

            string ext = Path.GetExtension(sourceFilePath);
            string uniqueFileName = $"{Guid.NewGuid():N}{ext}";
            string destPath = Path.Combine(GetPhotoDirectory(), uniqueFileName);

            File.Copy(sourceFilePath, destPath, true);
            return uniqueFileName;
        }
    }
}

