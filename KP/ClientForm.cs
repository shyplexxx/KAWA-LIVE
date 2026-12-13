using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KP
{
    public partial class ClientForm : Form
    {
        public ClientForm(bool isSelectMode = false)
        {
            InitializeComponent();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            button5.Visible = isSelectMode;
        }





        // Эти свойства будут доступны для чтения из формы заказа
        public int SelectedClientIdOut { get; private set; } = -1;
        public string SelectedClientFIO { get; private set; } = "";
        public string SelectedClientPhone { get; private set; } = "";

        string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";

        public void FillDataGrid(string strCmd)
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                MySqlCommand command = new MySqlCommand(strCmd, con);
                MySqlDataAdapter da = new MySqlDataAdapter(command);
                DataTable dt = new DataTable();

                da.Fill(dt);


                //foreach (DataRow dr in dt.Rows)
                //{
                //    string userPhone = dr["ClientNumberPhone"].ToString();



                //    if (userPhone.Length > 7)
                //    {
                //        dr["ClientNumberPhone"] = userPhone.Substring(0, 7) + new string('*', userPhone.Length - 7);
                //    }



                //}


                dataGridView1.DataSource = dt;

                dataGridView1.Columns["CleintID"].Visible = false;
                dataGridView1.Columns["ClentFIO"].HeaderText = "ФИО";
                dataGridView1.Columns["ClientNumberPhone"].HeaderText = "Номер телефона";
            }
        }

        int off = 0;
        int click = 1;

        private string GetClientQuery(int currentOffset)
        {
            // Было примерно так:
            // string searchPhone = textBox4.Text.Trim();

            // Станет так (без скобок и дефисов, ровно как в базе):
            string searchText = GetRawPhoneForSearch();


            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Обычный запрос без поиска
                return $"SELECT * FROM client order by ClentFIO asc LIMIT {currentOffset}, 20;";
            }
            else
            {
                // Запрос с фильтрацией по номеру телефона
                return $"SELECT * FROM client WHERE ClientNumberPhone LIKE '%{searchText}%' order by ClentFIO asc LIMIT {currentOffset}, 20;";
            }
        }

        string strCmd = $"SELECT * FROM client order by ClentFIO asc LIMIT 0, 20;";

        private void button6_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 20;

                strCmd = GetClientQuery(off); // Генерируем правильный запрос
                FillDataGrid(strCmd);
            }
            else
            {
                return;
            }
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private bool IsExists(string phoneNumber, string connectionString, int excludeClientId = -1)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM client WHERE ClientNumberPhone = @sup AND CleintID != @excludeId";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@sup", phoneNumber);
                    checkCmd.Parameters.AddWithValue("@excludeId", excludeClientId);

                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }


        private void button7_Click(object sender, EventArgs e)
        {
            off = off + 20;
            strCmd = GetClientQuery(off); // Генерируем правильный запрос
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 20;
                strCmd = GetClientQuery(off); // Возвращаем запрос для предыдущей страницы
                FillDataGrid(strCmd);
                click--;
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            dis();


            label3.Text = $"Продавец: {SessionManager.GetShortFullName(SessionManager.CurrentUserFullName)}";
            label3.Left = button4.Left - label3.Width - 16;
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(label3, SessionManager.CurrentUserFullName);


            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            button2.Enabled = false;
            button3.Enabled = false;
        }
        int selectedClientId = -1;
        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox6.Text.Length < 18)
            {
                ModernMessageBox.Show("Введите корректный номер телефона полностью!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Убираем скобки, пробелы и дефисы — для базы получаем чистый формат "+79991234567"
            string phoneForDb = "+" + System.Text.RegularExpressions.Regex.Replace(textBox6.Text, @"\D", "");


            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(phoneForDb))
            {
                ModernMessageBox.Show("Заполните ФИО и Номер телефона!");
                return;
            }
            string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";

            if (IsExists(phoneForDb, connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Проверяем, что в поле введены все 18 символов маски "+7 (999) 000-00-00"
            



            string insertQuery = "INSERT INTO client (ClentFIO, ClientNumberPhone) VALUES (@fio, @phone);";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        {
                            insertCmd.Parameters.AddWithValue("@fio", textBox2.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@phone", phoneForDb);

                            insertCmd.ExecuteNonQuery();
                        }

                        ModernMessageBox.Show("Клиент успешно добавлен!");

                        textBox2.Clear();
                        textBox6.Clear();
                        FillDataGrid(strCmd);
                    }
                }
                
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Запоминаем ID клиента из скрытой или видимой колонки "CleintID"
                selectedClientId = Convert.ToInt32(row.Cells["CleintID"].Value);

                // Переносим ФИО и телефон в твои текстбоксы для редактирования
                textBox2.Text = row.Cells["ClentFIO"].Value?.ToString();
                textBox6.Text = row.Cells["ClientNumberPhone"].Value?.ToString();
            }
            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox6.Text.Length < 18)
            {
                ModernMessageBox.Show("Введите корректный номер телефона полностью!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Убираем скобки, пробелы и дефисы — для базы получаем чистый формат "+79991234567"
            // 1. Очищаем номер от скобок и дефисов для поиска в БД
            string phoneForDb = "+" + System.Text.RegularExpressions.Regex.Replace(textBox6.Text, @"\D", "");

            // 2. Получаем ID текущего редактируемого клиента из таблицы (проверьте имя столбца: "CleintID" или "ID")
            int currentClientId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CleintID"].Value);

            string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";

            // 3. Проверяем, не занят ли этот номер ДРУГИМ клиентом
            if (IsExists(phoneForDb, connStr, currentClientId))
            {
                ModernMessageBox.Show("Клиент с таким номером телефона уже существует!",
                                      "Дубликат номера", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (selectedClientId == -1)
            {
                ModernMessageBox.Show("Сначала выберите клиента в таблице для редактирования!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(phoneForDb))
            {
                ModernMessageBox.Show("Поля не могут быть пустыми!");
                return;
            }

            
            


            //string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
            // Запрос меняет ФИО и Телефон строго по выбранному ID

            


            string updateQuery = "UPDATE client SET ClentFIO = @fio, ClientNumberPhone = @phone WHERE CleintID = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@fio", textBox2.Text.Trim());
                        updateCmd.Parameters.AddWithValue("@phone", phoneForDb);
                        updateCmd.Parameters.AddWithValue("@id", selectedClientId);

                        updateCmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Данные клиента успешно обновлены!");

                    // Очищаем боксы и сбрасываем ID
                    textBox2.Clear();
                    textBox6.Clear();
                    selectedClientId = -1;

                    // Твой метод обновления таблицы из рабочего кода
                    FillDataGrid(strCmd);
                }
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show("Ошибка при изменении: " + ex.Message);
            }

            if(textBox2.Text == "" && textBox6.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                ModernMessageBox.Show("Сначала выберите клиента в таблице для удаления!");
                return;
            }

            // 2. Спрашиваем подтверждение, чтобы не удалить случайно
            DialogResult result = ModernMessageBox.Show(
                $"Вы уверены, что хотите удалить выбранного клиента ?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No) return; // Если передумал, выходим

            // 3. Строка подключения и SQL-запрос на удаление
            string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
            string deleteQuery = "DELETE FROM client WHERE CleintID = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn))
                    {
                        // Привязываем сохраненный из CellClick айдишник
                        deleteCmd.Parameters.AddWithValue("@id", selectedClientId);

                        deleteCmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Клиент успешно удален!");

                    // 4. Очищаем форму и сбрасываем ID
                    textBox2.Clear();
                    textBox6.Clear();
                    selectedClientId = -1; // Сбрасываем, так как этого клиента больше нет в базе

                    // 5. Твой метод обновления таблицы, чтобы строка пропала с экрана
                    FillDataGrid(strCmd);
                }
            }
            catch (Exception ex)
            {
                // Выдаст ошибку, если этот клиент используется в других связанных таблицах (например, в заказах)
                ModernMessageBox.Show("Ошибка при удалении. Возможно, у клиента есть связанные заказы: ");
            }

            if (textBox2.Text == "" && textBox6.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                ModernMessageBox.Show("Сначала кликните по клиенту в таблице!");
                return;
            }

            // Записываем данные в наши публичные свойства перед закрытием
            SelectedClientIdOut = selectedClientId;
            SelectedClientFIO = textBox2.Text.Trim();   // Твои текстбоксы с ФИО
            SelectedClientPhone = textBox6.Text.Trim(); // и телефоном из кода на скрине

            // Говорим форме заказа, что выбор прошел успешно, и закрываем окно
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool isUpdatingSearchPhone = false;
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingSearchPhone) return;
            isUpdatingSearchPhone = true;

            try
            {
                if (textBox4.MaxLength != 18)
                    textBox4.MaxLength = 18;

                string digits = System.Text.RegularExpressions.Regex.Replace(textBox4.Text, @"\D", "");

                if (digits.Length == 0 || digits == "7" || digits == "8")
                {
                    textBox4.Text = "";
                }
                else
                {
                    if (digits.StartsWith("7") || digits.StartsWith("8"))
                        digits = digits.Substring(1);

                    if (digits.Length > 10)
                        digits = digits.Substring(0, 10);

                    string formatted = "+7";
                    if (digits.Length > 0)
                        formatted += " (" + digits.Substring(0, Math.Min(3, digits.Length));
                    if (digits.Length > 3)
                        formatted += ") " + digits.Substring(3, Math.Min(3, digits.Length - 3));
                    if (digits.Length > 6)
                        formatted += "-" + digits.Substring(6, Math.Min(2, digits.Length - 6));
                    if (digits.Length > 8)
                        formatted += "-" + digits.Substring(8, Math.Min(2, digits.Length - 8));

                    textBox4.Text = formatted;
                    textBox4.SelectionStart = textBox4.Text.Length;
                }
            }
            finally
            {
                isUpdatingSearchPhone = false;
            }

            // Сбрасываем на 1-ю страницу и выполняем живой поиск
            off = 0;
            strCmd = GetClientQuery(off);
            FillDataGrid(strCmd);

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private string GetRawPhoneForSearch()
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text))
                return "";

            string digits = System.Text.RegularExpressions.Regex.Replace(textBox4.Text, @"\D", "");
            return digits.Length > 0 ? "+" + digits : "";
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

        private bool isUpdatingPhone = false;
        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingPhone) return;
            isUpdatingPhone = true;

            try
            {
                if (textBox6.MaxLength != 18)
                    textBox6.MaxLength = 18;

                string digits = System.Text.RegularExpressions.Regex.Replace(textBox6.Text, @"\D", "");

                // Если стерли всё до последней цифры или осталось только "7" — очищаем поле или оставляем "+7 ("
                if (digits.Length == 0 || digits == "7" || digits == "8")
                {
                    textBox6.Text = "";
                    return;
                }

                if (digits.StartsWith("7") || digits.StartsWith("8"))
                {
                    digits = digits.Substring(1);
                }

                if (digits.Length > 10)
                {
                    digits = digits.Substring(0, 10);
                }

                // Скобки и дефисы ставятся ТОЛЬКО когда появляется следующая цифра — поэтому Backspace ничего не блокирует!
                string formatted = "+7";
                if (digits.Length > 0)
                    formatted += " (" + digits.Substring(0, Math.Min(3, digits.Length));
                if (digits.Length > 3)
                    formatted += ") " + digits.Substring(3, Math.Min(3, digits.Length - 3));
                if (digits.Length > 6)
                    formatted += "-" + digits.Substring(6, Math.Min(2, digits.Length - 6));
                if (digits.Length > 8)
                    formatted += "-" + digits.Substring(8, Math.Min(2, digits.Length - 8));

                textBox6.Text = formatted;
                textBox6.SelectionStart = textBox6.Text.Length;
            }
            finally
            {
                isUpdatingPhone = false;
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "ClentFIO" && e.Value != null)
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
            if (dataGridView1.Columns[e.ColumnIndex].Name == "ClientNumberPhone" && e.Value != null)
            {
                string userPhone = e.Value.ToString().Trim();
                int visibleStart = 4; // Сколько символов оставить в начале (например, +799)
                int visibleEnd = 2;   // Сколько символов оставить в конце (например, 67)
                int starsCount = userPhone.Length - visibleStart - visibleEnd;

                if (userPhone.Length > 7)
                {
                    // Подставляем вашу логику маскирования
                    e.Value = userPhone.Substring(0, visibleStart) + new string('*', starsCount) + userPhone.Substring(userPhone.Length - visibleEnd);
                    e.FormattingApplied = true; // Говорим гриду отобразить это значение
                }
            }
        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = workArea.Location;
            this.Size = workArea.Size;

            textBox6.Enter += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(textBox6.Text))
                {
                    textBox6.Text = "+7 (";
                    textBox6.SelectionStart = textBox6.Text.Length;
                }
            };

            if (workArea.Width <= 1150)
            {
                panelSearchBar.Left = 12;
                panelSearchBar.Width = this.ClientSize.Width - 24;

                dataGridView1.Left = 12;
                dataGridView1.Width = this.ClientSize.Width - 24;

                panelFormCard.Left = 12;
                panelFormCard.Width = this.ClientSize.Width - 24;

                tableButtons.Left = 12;
                tableButtons.Width = this.ClientSize.Width - 24;

                label8.Left = 12;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
