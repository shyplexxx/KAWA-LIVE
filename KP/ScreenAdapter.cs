using System;
using System.Drawing;
using System.Windows.Forms;

namespace KP // Твой namespace
{
    public static class ScreenAdapter
    {
        public static void FitToScreen(Form form)
        {
            if (form == null) return;

            // Отключаем раздувание от системного шрифта Windows (125% / 150%)
            form.AutoScaleMode = AutoScaleMode.None;
            form.MinimumSize = Size.Empty;

            Rectangle workArea = Screen.FromControl(form).WorkingArea;

            // Если экран проектора меньше нашей формы (например, 1024x768)
            if (form.Width > workArea.Width - 16 || form.Height > workArea.Height - 16)
            {
                float scaleX = (float)(workArea.Width - 16) / form.Width;
                float scaleY = (float)(workArea.Height - 16) / form.Height;
                float scale = Math.Min(scaleX, scaleY);

                // Нативный метод Scale движка WinForms — сжимает форму и все контролы пропорционально 1:1
                form.Scale(new SizeF(scale, scale));
                ScaleFonts(form, scale);
            }

            // Центрируем окно строго по центру экрана проектора
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(
                workArea.Left + Math.Max(0, (workArea.Width - form.Width) / 2),
                workArea.Top + Math.Max(0, (workArea.Height - form.Height) / 2)
            );
        }

        private static void ScaleFonts(Control parent, float scale)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Font != null)
                {
                    c.Font = new Font(c.Font.FontFamily, Math.Max(7f, c.Font.Size * scale), c.Font.Style);
                }
                if (c.HasChildren)
                {
                    ScaleFonts(c, scale);
                }
            }
        }
    }
}
