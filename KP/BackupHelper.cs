using System;
using System.IO;
using System.Linq;
using MySql.Data.MySqlClient;
using KP.Properties;
using System.Windows.Forms;

namespace KP
{
    public static class BackupHelper
    {
        private const int MaxAutoBackups = 20;

        /// <summary>
        /// Папка C:\ProgramData\MotoSalon\Backups.
        /// </summary>
        public static string GetBackupFolder()
        {
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string folder = Path.Combine(programData, "MotoSalon", "Backups");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            return folder;
        }

        private static string GetServerConnectionString()
        {
            return $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};charset=utf8mb4;";
        }

        private static string GetDatabaseConnectionString()
        {
            return $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db};charset=utf8mb4;";
        }

        /// <summary>
        /// Проверяет, доступен ли сам сервер MySQL.
        /// </summary>
        public static bool CanConnectToServer(out string errorMessage)
        {
            try
            {
                using (var con = new MySqlConnection(GetServerConnectionString()))
                {
                    con.Open();
                    errorMessage = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Проверяет, существует ли база данных на сервере.
        /// </summary>
        public static bool DatabaseExists()
        {
            string dbName = Settings.Default.db;
            if (string.IsNullOrWhiteSpace(dbName)) return false;

            using (var con = new MySqlConnection(GetServerConnectionString()))
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @db;", con))
            {
                cmd.Parameters.AddWithValue("@db", dbName);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>
        /// Экспорт БД напрямую в файл с автоматическим добавлением CREATE DATABASE и USE силами MySqlBackup.
        /// </summary>
        public static void ExportDatabaseToFile(string filePath)
        {
            if (!DatabaseExists())
            {
                throw new InvalidOperationException($"База данных «{Settings.Default.db}» не найдена на сервере.");
            }

            using (var con = new MySqlConnection(GetDatabaseConnectionString()))
            using (var cmd = new MySqlCommand { Connection = con })
            using (var mb = new MySqlBackup(cmd))
            {
                con.Open();
                mb.ExportInfo.AddCreateDatabase = true;
                mb.ExportToFile(filePath);
            }
        }

        /// <summary>
        /// Прямой импорт БД из .sql файла через подключение к серверу (без привязки к существующей БД).
        /// </summary>
        public static void ImportDatabaseFromFile(string filePath)
        {
            using (var con = new MySqlConnection(GetServerConnectionString()))
            using (var cmd = new MySqlCommand { Connection = con })
            using (var mb = new MySqlBackup(cmd))
            {
                con.Open();
                mb.ImportFromFile(filePath);
            }
        }

        /// <summary>
        /// Автоматический тихий бэкап при выходе из профиля роли.
        /// </summary>
        public static void CreateAutoBackup(string roleName = "User")
        {
            try
            {
                if (!DatabaseExists()) return;

                string folder = GetBackupFolder();
                string safeRole = string.IsNullOrWhiteSpace(roleName) ? "User" : roleName.Trim();
                string fileName = $"auto_backup_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{safeRole}.sql";
                string fullPath = Path.Combine(folder, fileName);

                ExportDatabaseToFile(fullPath);
                CleanupOldBackups(folder);
            }
            catch
            {
                // Тихий режим при выходе из профиля
            }
        }

        private static void CleanupOldBackups(string folder)
        {
            var files = new DirectoryInfo(folder)
                .GetFiles("auto_backup_*.sql")
                .OrderByDescending(f => f.CreationTimeUtc)
                .Skip(MaxAutoBackups);

            foreach (var file in files)
            {
                try { file.Delete(); } catch { }
            }
        }

        public static string GetDefaultDumpPath()
        {
            string localDump = Path.Combine(Application.StartupPath, "database", "motosalon_dump.sql");
            if (File.Exists(localDump)) return localDump;

            // Поиск вверх по каталогам (при запуске из Visual Studio bin\Debug)
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "database", "auto_backup_2026-12-10_23-59-07_Manager.sql");
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            return null;
        }
    }
}
