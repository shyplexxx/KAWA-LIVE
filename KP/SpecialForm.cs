using CsvHelper;
using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CsvHelper.Configuration;



namespace KP
{
    public partial class SpecialForm : Form
    {
        public SpecialForm()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();

            AdminForm mainForm = new AdminForm();
            mainForm.ShowDialog();

            this.Close();
        }

        private void SpecialForm_Load(object sender, EventArgs e)
        {
            dis();

            LoadTablesList();
        }

        private void LoadTablesList()
        {
            string server = Settings.Default.host;
            string user = Settings.Default.user;
            string pwd = Settings.Default.pass; ;
            string db = Settings.Default.db;

            string connStr = $"server={server};user={user};password={pwd};database={db}";
            using (var con = new MySqlConnection(connStr))
            {
                con.Open();
                // Получаем список всех таблиц текущей базы
                DataTable schema = con.GetSchema("Tables");
                var tables = schema.AsEnumerable()
                                   .Select(row => row["TABLE_NAME"].ToString())
                                   .OrderBy(name => name)
                                   .ToList();

                cmbImportTable.DataSource = tables.ToList(); // ComboBox для импорта
                cmbExportTable.DataSource = tables.ToList(); // ComboBox для экспорта
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string server = Settings.Default.host;
            string user = Settings.Default.user;
            string pwd = Settings.Default.pass; ;
            string db = Settings.Default.db;

            string connStr = $"server={server};user={user};password={pwd};database={db}";

            if (cmbExportTable.SelectedItem == null) return;
            string tableName = cmbExportTable.SelectedItem.ToString();

            using (var sfd = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = $"{tableName}_{DateTime.Now:yyyyMMdd}.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var con = new MySqlConnection(connStr))
                    using (var da = new MySqlDataAdapter($"SELECT * FROM `{tableName}`", con))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);

                        var config = new CsvConfiguration(CultureInfo.GetCultureInfo("ru-RU"))
                        {
                            Delimiter = ";"
                        };

                        // UTF8Encoding(true) добавляет BOM, чтобы Excel открывал кириллицу без кракозябр
                        using (var writer = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                        using (var csv = new CsvWriter(writer, config))
                        {
                            // Заголовки столбцов
                            foreach (DataColumn col in dt.Columns)
                                csv.WriteField(col.ColumnName);
                            csv.NextRecord();

                            // Данные таблицы
                            foreach (DataRow row in dt.Rows)
                            {
                                foreach (var item in row.ItemArray)
                                    csv.WriteField(item);
                                csv.NextRecord();
                            }
                        }
                    }

                    ModernMessageBox.Show($"Таблица «{tableName}» успешно экспортирована!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }





        }

        private void button1_Click(object sender, EventArgs e)
        {
            string server = Settings.Default.host;
            string user = Settings.Default.user;
            string pwd = Settings.Default.pass;
            string db = Settings.Default.db;

            string connStr = $"server={server};user={user};password={pwd};database={db}";

            if (cmbImportTable.SelectedItem == null) return;
            string tableName = cmbImportTable.SelectedItem.ToString();

            using (var ofd = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv" })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;

                using (var con = new MySqlConnection(connStr))
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        try
                        {
                            var csvTable = new DataTable();
                            var config = new CsvConfiguration(CultureInfo.GetCultureInfo("ru-RU"))
                            {
                                Delimiter = ";"
                            };

                            using (var reader = new StreamReader(ofd.FileName, Encoding.UTF8))
                            using (var csv = new CsvReader(reader, config))
                            using (var dr = new CsvDataReader(csv))
                            {
                                csvTable.Load(dr);
                            }

                            // Загружаем текущие данные из таблицы БД для проверки дублей
                            var targetTable = new DataTable();
                            using (var da = new MySqlDataAdapter($"SELECT * FROM `{tableName}`", con))
                            {
                                da.SelectCommand.Transaction = transaction;
                                da.Fill(targetTable);
                            }

                            // Берем имя самого первого столбца (индекс 0)
                            string firstColName = targetTable.Columns.Count > 0 ? targetTable.Columns[0].ColumnName : "";

                            int addedRows = 0;
                            int skippedRows = 0;

                            foreach (DataRow csvRow in csvTable.Rows)
                            {
                                // 1. Проверяем, есть ли уже такая строка в БД (игнорируя первый столбец ID)
                                bool isDuplicate = false;

                                foreach (DataRow dbRow in targetTable.Rows)
                                {
                                    bool allColumnsMatch = true;
                                    bool hasComparableColumns = false;

                                    foreach (DataColumn col in csvTable.Columns)
                                    {
                                        // Пропускаем первый столбец (индекс 0), чтобы сбитые ID не мешали найти дубль
                                        if (string.Equals(col.ColumnName, firstColName, StringComparison.OrdinalIgnoreCase))
                                            continue;

                                        if (targetTable.Columns.Contains(col.ColumnName) && !string.IsNullOrWhiteSpace(csvRow[col]?.ToString()))
                                        {
                                            hasComparableColumns = true;
                                            string csvVal = csvRow[col].ToString().Trim();
                                            string dbVal = dbRow[col.ColumnName]?.ToString().Trim() ?? "";

                                            if (!string.Equals(csvVal, dbVal, StringComparison.OrdinalIgnoreCase))
                                            {
                                                allColumnsMatch = false;
                                                break;
                                            }
                                        }
                                    }

                                    if (hasComparableColumns && allColumnsMatch)
                                    {
                                        isDuplicate = true;
                                        break;
                                    }
                                }

                                if (isDuplicate)
                                {
                                    skippedRows++;
                                    continue;
                                }

                                // 2. Формируем прямой SQL-запрос INSERT, чтобы сохранить родной ID из файла (1, 2, 3...)
                                var colsToInsert = new List<string>();
                                var paramsToInsert = new List<string>();

                                using (var cmd = new MySqlCommand("", con, transaction))
                                {
                                    foreach (DataColumn col in csvTable.Columns)
                                    {
                                        if (targetTable.Columns.Contains(col.ColumnName) && !string.IsNullOrWhiteSpace(csvRow[col]?.ToString()))
                                        {
                                            string paramName = $"@p_{colsToInsert.Count}";
                                            colsToInsert.Add($"`{col.ColumnName}`");
                                            paramsToInsert.Add(paramName);
                                            cmd.Parameters.AddWithValue(paramName, csvRow[col]);
                                        }
                                    }

                                    if (colsToInsert.Count > 0)
                                    {
                                        cmd.CommandText = $"INSERT IGNORE INTO `{tableName}` ({string.Join(", ", colsToInsert)}) VALUES ({string.Join(", ", paramsToInsert)})";
                                        int affected = cmd.ExecuteNonQuery();
                                        if (affected > 0)
                                        {
                                            addedRows++;
                                            // Добавляем вставленную строку в targetTable, чтобы отсечь дубли внутри самого CSV
                                            DataRow addedRow = targetTable.NewRow();
                                            foreach (DataColumn col in csvTable.Columns)
                                            {
                                                if (targetTable.Columns.Contains(col.ColumnName) && !string.IsNullOrWhiteSpace(csvRow[col]?.ToString()))
                                                    addedRow[col.ColumnName] = csvRow[col];
                                            }
                                            targetTable.Rows.Add(addedRow);
                                        }
                                        else
                                        {
                                            skippedRows++;
                                        }
                                    }
                                }
                            }

                            transaction.Commit();
                            ModernMessageBox.Show($"Импорт завершен!\nДобавлено новых: {addedRows}\nПропущено дублей: {skippedRows}", "Импорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ModernMessageBox.Show($"Ошибка импорта (изменения отменены): {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string server = Settings.Default.host;
            string user = Settings.Default.user;
            string pwd = Settings.Default.pass; ;
            string db = Settings.Default.db;

            string connStr = $"server={server};user={user};password={pwd};database={db}";
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "SQL дамп (*.sql)|*.sql";
                sfd.FileName = $"backup_{DateTime.Now:yyyy-MM-dd_HH-mm}.sql";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var con = new MySqlConnection(connStr))
                    using (var cmd = new MySqlCommand { Connection = con })
                    using (var mb = new MySqlBackup(cmd))
                    {
                        con.Open();
                        mb.ExportToFile(sfd.FileName);
                    }

                    ModernMessageBox.Show("Резервная копия базы данных успешно создана!", "Бэкап", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка при создании резервной копии: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.Width = Math.Min(1160, workArea.Width - 40);
            this.Height = Math.Min(610, workArea.Height - 40);

            if (workArea.Width <= 1150)
            {
                tableTopCards.Left = 16;
                tableTopCards.Width = this.ClientSize.Width - 32;

                panelBackupCard.Left = 16;
                panelBackupCard.Width = this.ClientSize.Width - 32;
            }

            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string server = Settings.Default.host;
            string user = Settings.Default.user;
            string pwd = Settings.Default.pass; ;
            string db = Settings.Default.db;

            string connStr = $"server={server};user={user};password={pwd};database={db}";
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "SQL дамп (*.sql)|*.sql";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                // Предупреждаем пользователя, так как текущие данные будут перезаписаны
                var confirm = ModernMessageBox.Show(
                    "Текущие данные в базе будут заменены данными из резервной копии. Продолжить?",
                    "Подтверждение восстановления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                try
                {
                    using (var con = new MySqlConnection(connStr))
                    using (var cmd = new MySqlCommand { Connection = con })
                    using (var mb = new MySqlBackup(cmd))
                    {
                        con.Open();
                        mb.ImportFromFile(ofd.FileName);
                    }

                    ModernMessageBox.Show("База данных успешно восстановлена!", "Восстановление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка при восстановлении БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

