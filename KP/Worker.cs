using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KP
{
    public partial class Worker : Form
    {
        public Worker()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;

        }
        int role = 0;
        string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
        private void Worker_Load(object sender, EventArgs e)
        {
            dis();


            label3.Text = $"Администратор: {SessionManager.GetShortFullName(SessionManager.CurrentUserFullName)}";
            label3.Left = button4.Left - label3.Width - 16;
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(label3, SessionManager.CurrentUserFullName);


            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            strCmd = $"SELECT EmployeeID, EmployeeFIO, EmployeeLogin, EmployeePassword, RoleName FROM employee JOIN `role` ON employee.EmployeeRoleID = role.RoleID ORDER BY EmployeeFIO ASC LIMIT {off}, 20";
            button5.Enabled = false;
            button3.Enabled = false;
            FillRoles();
            FillDataGrid(strCmd);
            
        }
        int off = 0;
        int click = 1;
        string strCmd = $"SELECT EmployeeID, EmployeeFIO, EmployeeLogin, RoleName FROM employee JOIN `role` ON employee.EmployeeRoleID = role.RoleID order by EmployeeFIO asc LIMIT 0, 20";

        public void FillDataGrid(string strCmd)
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                MySqlCommand command = new MySqlCommand(strCmd, con);
                MySqlDataAdapter da = new MySqlDataAdapter(command);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns["EmployeeID"].Visible = false;
                if (dataGridView1.Columns.Contains("EmployeePassword"))
                {
                    dataGridView1.Columns["EmployeePassword"].Visible = false;
                }
                dataGridView1.Columns["EmployeeFIO"].HeaderText = "ФИО";
                dataGridView1.Columns["EmployeeLogin"].HeaderText = "Логин";
                dataGridView1.Columns["RoleName"].HeaderText = "Роль";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 20; // Сдвигаемся на 20 записей назад

                strCmd = GetEmployeeQuery(off); // Генерируем запрос с ТЕКУЩЕЙ сортировкой ролей
                FillDataGrid(strCmd);
            }
            else
            {
                return; // Если мы уже на самой первой странице (off == 0), ничего не делаем
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }
        private bool IsLoginTaken(string login, int excludeEmployeeId = -1)
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                // Замените Employee и EmployeeID на точные названия вашей таблицы и колонки ID, если они отличаются
                string query = "SELECT COUNT(*) FROM employee WHERE EmployeeLogin = @Login AND EmployeeID != @ExcludeId";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Login", login.Trim());
                    cmd.Parameters.AddWithValue("@ExcludeId", excludeEmployeeId);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }



        private void button7_Click(object sender, EventArgs e)
        {
            off = off + 20;
            strCmd = GetEmployeeQuery(off);
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 20;
                strCmd = GetEmployeeQuery(off);
                FillDataGrid(strCmd);
                click--;
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // ФИО -> textBox2
                    textBox2.Text = row.Cells["EmployeeFIO"].Value?.ToString() ?? "";

                    // Логин -> textBox6
                    textBox6.Text = row.Cells["EmployeeLogin"].Value?.ToString() ?? "";

                    // Пароль -> textBox5
                    //textBox5.Text = row.Cells["EmployeePassword"].Value?.ToString() ?? "";

                    // Роль -> comboBox1
                    string roleName = row.Cells["RoleName"].Value?.ToString();
                    if (!string.IsNullOrEmpty(roleName))
                    {
                        comboBox1.Text = roleName;
                    }
                }
                button5.Enabled = true;
                button3.Enabled = true;
            }
            catch(Exception ex)
            {

            }
            
        }


        private void FillRoles()
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = "SELECT RoleID, RoleName FROM `role` ORDER BY RoleName";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "RoleName"; // то, что видит пользователь
                comboBox1.ValueMember = "RoleID";     // ID роли для записи в БД
                comboBox1.SelectedIndex = -1;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
        string.IsNullOrWhiteSpace(textBox6.Text) ||
        string.IsNullOrWhiteSpace(textBox5.Text) ||
        comboBox1.SelectedValue == null)
            {
                ModernMessageBox.Show("Заполните все поля перед добавлением!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fio = textBox2.Text.Trim();
            string[] fioParts = fio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Проверяем, что введены минимум Фамилия и Имя, нет висячего дефиса и каждая часть слова минимум из 2 букв
            if (fioParts.Length < 2 || fio.EndsWith("-") || fio.Contains(" -") || fio.Contains("- "))
            {
                ModernMessageBox.Show("Введите корректные Фамилию и Имя (при наличии — Отчество)!", "Ошибка ввода ФИО", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBox6.Text.Length < 4)
            {
                ModernMessageBox.Show("Минимальная длина логина - 4 символа!", "Ошибка ввода логина", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем ID выбранного сотрудника из таблицы (замените "EmployeeID" на точное имя вашей колонки)
            int selectedEmployeeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EmployeeID"].Value);

            if (IsLoginTaken(textBox6.Text, selectedEmployeeId))
            {
                ModernMessageBox.Show("Сотрудник с таким логином уже существует. Выберите другой логин.",
                                "Дубликат логина", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (textBox5.Text.Length < 8)
            {
                ModernMessageBox.Show("Минимальная длина пароля - 8 символов!", "Ошибка ввода пароля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            

            string pasHash = PasswordHasher.HashPassword(textBox6.Text.Trim());


            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = @"INSERT INTO employee (EmployeeFIO, EmployeeLogin, EmployeePassword, EmployeeRoleID)
                         VALUES (@fio, @login, @pass, @roleId)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@fio", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", textBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", pasHash);
                    cmd.Parameters.AddWithValue("@roleId", comboBox1.SelectedValue);



                    cmd.ExecuteNonQuery();
                }
            }

            ModernMessageBox.Show("Сотрудник успешно добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            textBox2.Text = ""; textBox5.Text = ""; textBox6.Text = ""; comboBox1.SelectedIndex = -1;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                ModernMessageBox.Show("Выберите запись для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text)  || string.IsNullOrWhiteSpace(textBox6.Text) || comboBox1.SelectedItem == null)
            {
                ModernMessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fio = textBox2.Text.Trim();
            string[] fioParts = fio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Проверяем, что введены минимум Фамилия и Имя, нет висячего дефиса и каждая часть слова минимум из 2 букв
            if (fioParts.Length < 2 || fio.EndsWith("-") || fio.Contains(" -") || fio.Contains("- "))
            {
                ModernMessageBox.Show("Введите корректные Фамилию и Имя (при наличии — Отчество)!", "Ошибка ввода ФИО", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            

            // Получаем ID выбранного сотрудника из таблицы (замените "EmployeeID" на точное имя вашей колонки)
            int selectedEmployeeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EmployeeID"].Value);

            if (textBox6.Text.Length < 4)
            {
                ModernMessageBox.Show("Минимальная длина логина - 4 символа!", "Ошибка ввода логина", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsLoginTaken(textBox6.Text, selectedEmployeeId))
            {
                ModernMessageBox.Show("Сотрудник с таким логином уже существует. Выберите другой логин.",
                                "Дубликат логина", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string newPassword = textBox5.Text.Trim();
            bool hasNewPassword = !string.IsNullOrWhiteSpace(newPassword);

            if (hasNewPassword && newPassword.Length < 8)
            {
                ModernMessageBox.Show("Минимальная длина пароля - 8 символов!", "Ошибка ввода пароля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = hasNewPassword
    ? @"UPDATE employee
        SET EmployeeFIO = @fio,
            EmployeeLogin = @login,
            EmployeePassword = @pass,
            EmployeeRoleID = @roleId
        WHERE EmployeeID = @id"
    : @"UPDATE employee
        SET EmployeeFIO = @fio,
            EmployeeLogin = @login,
            EmployeeRoleID = @roleId
        WHERE EmployeeID = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@fio", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", textBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@roleId", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", selectedEmployeeId);

                    if (hasNewPassword)
                    {
                        cmd.Parameters.AddWithValue("@pass", PasswordHasher.HashPassword(newPassword));
                    }

                    cmd.ExecuteNonQuery();

                    if (selectedEmployeeId == SessionManager.CurrentUserId)
                    {
                        ModernMessageBox.Show("Вы отредактировали текущего пользователя. Система автоматически перезапустится, для продолжения нажмите ОК",
                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Program.ReleaseAppMutex();
                        Application.Restart();
                        Environment.Exit(0);
                        return;

                    }
                }
            }

            ModernMessageBox.Show("Данные сотрудника обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FillDataGrid(strCmd);

            textBox2.Text = ""; textBox5.Text = ""; textBox6.Text = ""; comboBox1.SelectedIndex = -1;

            button5.Enabled = false;
            button3.Enabled = false;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                ModernMessageBox.Show("Выберите запись для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = ModernMessageBox.Show("Вы действительно хотите удалить выбранного сотрудника?",
                                                  "Подтверждение удаления",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int employeeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EmployeeID"].Value);

                    if (SessionManager.CurrentUserId == employeeId)
                    {
                        ModernMessageBox.Show("Вы не можете удалить собственную учётную запись администратора, под которой выполнен вход в систему!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (MySqlConnection con = new MySqlConnection(connStr))
                    {
                        con.Open();
                        string query = "DELETE FROM employee WHERE EmployeeID = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", employeeId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    ModernMessageBox.Show("Сотрудник удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FillDataGrid(strCmd);
                    label1.Text = $"Количество записей на форме - {dataGridView1.RowCount}";

                    // Очистка полей ввода
                    textBox2.Clear();
                    textBox6.Clear();
                    textBox5.Clear();
                    comboBox1.SelectedIndex = -1;
                }
                catch(Exception ex)
                {
                    ModernMessageBox.Show("Удаление невозможно, Сотрудник связан с заказами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
               
            }

            if (textBox2.Text == "" && textBox5.Text == "" && textBox6.Text == "" && comboBox1.SelectedIndex == -1)
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            off = 0;

            if (role == 0)
            {
                role = 1;
            }
            else if (role == 1)
            {
                role = 2;
            }
            else if (role == 2)
            {
                role = 3;
            }
            else if (role == 3)
            {
                role = 1;
            }

            strCmd = GetEmployeeQuery(off); // Получаем строку с нужным ORDER BY ролей
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";


            //off = 0;
            //if(role == 1)
            //{
            //    role = 2;
            //    strCmd = $"SELECT EmployeeID, EmployeeFIO, EmployeeLogin, RoleName FROM employee JOIN `role` ON employee.EmployeeRoleID = role.RoleID WHERE RoleID = {role} order by EmployeeFIO asc LIMIT {off}, 20;";
            //    FillDataGrid(strCmd);
            //    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            //    return;
            //}

            //if(role == 2)
            //{
            //    role = 3;
            //    strCmd = $"SELECT EmployeeID, EmployeeFIO, EmployeeLogin, RoleName FROM employee JOIN `role` ON employee.EmployeeRoleID = role.RoleID WHERE RoleID = {role} order by EmployeeFIO asc LIMIT {off}, 20;";
            //    FillDataGrid(strCmd);
            //    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            //    return;
            //}

            //if (role == 3)
            //{
            //    role = 1;
            //    strCmd = $"SELECT EmployeeID, EmployeeFIO, EmployeeLogin, RoleName FROM employee JOIN `role` ON employee.EmployeeRoleID = role.RoleID WHERE RoleID = {role} order by EmployeeFIO asc LIMIT {off}, 20;";
            //    FillDataGrid(strCmd);
            //    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            //    return;
            //}
        }


        private string GetEmployeeQuery(int currentOffset)
        {
            string baseQuery = "SELECT EmployeeID, EmployeeFIO, EmployeeLogin, RoleName FROM employee JOIN `role` ON employee.EmployeeRoleID = role.RoleID";
            string orderBy = "";

            if (role == 1)
            {
                orderBy = "ORDER BY RoleName ASC";  // Администратор -> Менеджер -> Продавец (А-Я)
            }
            else if (role == 2)
            {
                orderBy = "ORDER BY RoleName DESC"; // Продавец -> Менеджер -> Администратор (Я-А)
            }
            else if (role == 3)
            {
                orderBy = "ORDER BY EmployeeID ASC"; // 3-й клик: исходный порядок по ID (роли вразнобой)
            }


            // Собираем всё в одну строчку и возвращаем
            return $"{baseQuery} {orderBy} LIMIT {currentOffset}, 20;";
        }

        private bool isUpdatingFIO = false;
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingFIO) return;
            isUpdatingFIO = true;

            try
            {
                int currentPosition = textBox2.SelectionStart;
                string originalText = textBox2.Text;

                // 1. Оставляем только русские буквы (включая ё/Ё), пробел и дефис
                string text = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^а-яА-ЯёЁ\- ]", "");

                // 2. Убираем пробелы и дефисы в самом начале строки
                text = text.TrimStart(' ', '-');

                // 3. Схлопываем двойные пробелы и дефисы, убираем пробелы вокруг дефисов
                text = System.Text.RegularExpressions.Regex.Replace(text, @" {2,}", " ");
                text = System.Text.RegularExpressions.Regex.Replace(text, @"-{2,}", "-");
                text = text.Replace(" -", "-").Replace("- ", "-");

                // 4. Ограничиваем количество слов (максимум 3: Фамилия, Имя, Отчество -> до 2 пробелов)
                // и количество дефисов внутри каждого слова (не более 1 в Фамилии/Имени, 0 в Отчестве)
                bool hasTrailingSpace = text.EndsWith(" ");
                string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (words.Length > 3)
                {
                    Array.Resize(ref words, 3);
                    hasTrailingSpace = false; // 4-е слово вводить не даем
                }

                for (int w = 0; w < words.Length; w++)
                {
                    int maxHyphens = (w < 2) ? 1 : 0; // В Фамилии (0) и Имени (1) можно 1 дефис, в Отчестве (2) — 0
                    int hyphenCount = 0;
                    System.Text.StringBuilder cleanWord = new System.Text.StringBuilder();

                    foreach (char c in words[w])
                    {
                        if (c == '-')
                        {
                            if (hyphenCount < maxHyphens)
                            {
                                cleanWord.Append(c);
                                hyphenCount++;
                            }
                        }
                        else
                        {
                            cleanWord.Append(c);
                        }
                    }
                    words[w] = cleanWord.ToString();
                }

                text = string.Join(" ", words);
                if (hasTrailingSpace && words.Length < 3)
                {
                    text += " ";
                }

                // 5. Форматируем регистр: заглавная буква в начале строки, после пробела и после дефиса
                char[] chars = text.ToCharArray();
                bool makeUpper = true;

                for (int i = 0; i < chars.Length; i++)
                {
                    if (chars[i] == ' ' || chars[i] == '-')
                    {
                        makeUpper = true;
                    }
                    else
                    {
                        chars[i] = makeUpper ? char.ToUpper(chars[i]) : char.ToLower(chars[i]);
                        makeUpper = false;
                    }
                }

                string formattedText = new string(chars);

                // 6. Применяем изменения и возвращаем курсор на место
                if (originalText != formattedText)
                {
                    int diff = originalText.Length - formattedText.Length;
                    textBox2.Text = formattedText;
                    textBox2.SelectionStart = Math.Max(0, Math.Min(formattedText.Length, currentPosition - diff));
                }
            }
            finally
            {
                isUpdatingFIO = false;
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox6.SelectionStart;
            string originalText = textBox6.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^a-zA-Z0-9]", "");
            if (originalText != cleanedText)
            {
                textBox6.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox6.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox5.SelectionStart;
            string originalText = textBox5.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^a-zA-Z0-9!@#$:;/.,<>~`%^&*()_+=]", "");
            if (originalText != cleanedText)
            {
                textBox5.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox5.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "EmployeeFIO" && e.Value != null)
            {
                string fullFio = e.Value.ToString().Trim();
                string[] parts = fullFio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 3 && parts.GetValue(2).ToString().Length > 1)
                {
                    // Меняем местами: на 1-е место ставим parts(1), на 2-е — parts(2), в конец — первую букву parts(0)
                    string p0 = parts.GetValue(0).ToString();
                    string p1 = parts.GetValue(1).ToString();
                    string p2 = parts.GetValue(2).ToString();

                    e.Value = $"{p1} {p2}" + $"\u00A0{p0.Substring(0, 1).ToUpper()}.";
                    e.FormattingApplied = true;
                }
            }

        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = workArea.Location;
            this.Size = workArea.Size;

            if (workArea.Width <= 1150)
            {
                int contentWidth = this.ClientSize.Width - 24;

                button2.Left = 12;

                dataGridView1.Left = 12;
                dataGridView1.Width = contentWidth;

                panelFormCard.Left = 12;
                panelFormCard.Width = contentWidth;

                tableButtons.Left = 12;
                tableButtons.Width = contentWidth;

                label8.Left = 12;
                button7.Left = 12 + contentWidth - button7.Width;
                button6.Left = button7.Left - button6.Width - 8;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
