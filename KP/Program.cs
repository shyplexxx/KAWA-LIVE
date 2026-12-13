using System;
using System.Threading;
using System.Windows.Forms;

namespace KP
{
    internal static class Program
    {
        private static Mutex _mutex = null;

        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            const string appName = "Global\\MotoSalon_AIS_SingleInstance_2026";
            bool createdNew;

            _mutex = new Mutex(true, appName, out createdNew);

            if (!createdNew)
            {
                ModernMessageBox.Show(
                    "Приложение KAWA-LIVE» уже запущено!\nОдновременная работа в двух окнах запрещена.",
                    "Повторный запуск",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Глобальный перехват необработанных ошибок интерфейса
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, args) =>
            {
                ModernMessageBox.Show(
                    $"Произошла системная ошибка при выполнении операции:\n{args.Exception.Message}",
                    "Системное уведомление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            };

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
            finally
            {
                ReleaseAppMutex();
            }
        }

        public static void ReleaseAppMutex()
        {
            if (_mutex != null)
            {
                try
                {
                    _mutex.ReleaseMutex();
                    _mutex.Dispose();
                    _mutex = null;
                }
                catch
                {
                    // Игнорируем, если мьютекс уже освобожден
                }
            }
        }
    }
}
