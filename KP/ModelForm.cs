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
    public partial class ModelForm : Form
    {
        public ModelForm()
        {
            InitializeComponent();

        }

        int selectedModelId = -1;

        private void button4_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 20;
                strCmd = $@"SELECT 
model.ModelID,
                            mark.MarkName,
                            model.ModelName,
                            categorycar.CategoryCarName,
                            countrycar.CountryCarName
                           FROM 
                            model
                           INNER JOIN mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
                           INNER JOIN mark ON mark_category.MarkID = mark.MarkID
                           INNER JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID
                           INNER JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID

                           ORDER BY(MarkName) asc
                           LIMIT {off}, 20;
        ";
                FillDataGrid(strCmd);
            }
            else
            {
                return;
            }
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            off = off + 20;
            strCmd = $@"SELECT 
model.ModelID,
                            mark.MarkName,
                            model.ModelName,
                            categorycar.CategoryCarName,
                            countrycar.CountryCarName
                           FROM 
                            model
                           INNER JOIN mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
                           INNER JOIN mark ON mark_category.MarkID = mark.MarkID
                           INNER JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID
                           INNER JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID

                           ORDER BY(MarkName) asc
                           LIMIT {off}, 20;
        ";
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 20;
                strCmd = $@"SELECT
model.ModelID,
                            mark.MarkName,
                            model.ModelName,
                            categorycar.CategoryCarName,
                            countrycar.CountryCarName
                           FROM 
                            model
                           INNER JOIN mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
                           INNER JOIN mark ON mark_category.MarkID = mark.MarkID
                           INNER JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID
                           INNER JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID

                           ORDER BY(MarkName) asc
                           LIMIT {off}, 20;
        ";
                FillDataGrid(strCmd);
                click--;
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }
        private bool IsModelExists(string modelName, int markCategoryId, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                // Ищем в таблице model запись, где совпадает и название, и привязанный ID категории/марки
                string checkQuery = "SELECT COUNT(*) FROM model WHERE ModelName = @name AND MarkCategoryID = @mcID";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@name", modelName.Trim());
                    checkCmd.Parameters.AddWithValue("@mcID", markCategoryId);

                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    return count > 0; // Возвращает true, если точно такая же модель у этой марки уже есть
                }
            }
        }


        private void ModelForm_Load(object sender, EventArgs e)
        {
            dis();


            FillDataGrid(strCmd);
            FillMarkCategoryComboBox();
            button2.Enabled = false;
            button3.Enabled = false;
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }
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
                dataGridView1.DataSource = dt;

                dataGridView1.Columns["ModelID"].Visible = false;
                dataGridView1.Columns["MarkName"].HeaderText = "Наименование марки";
                dataGridView1.Columns["ModelName"].HeaderText = "Наименование модели";
                dataGridView1.Columns["CategoryCarName"].HeaderText = "Наименование категории";
                dataGridView1.Columns["CountryCarName"].HeaderText = "Наименование страны";
            }
        }
        int off = 0;
        int click = 1;
        string strCmd = $@"SELECT 
                            model.ModelID,
                            mark.MarkName,
                            model.ModelName,
                            categorycar.CategoryCarName,
                            countrycar.CountryCarName
                           FROM 
                            model
                           INNER JOIN mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
                           INNER JOIN mark ON mark_category.MarkID = mark.MarkID
                           INNER JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID
                           INNER JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID

                           ORDER BY(MarkName) asc
                           LIMIT 0, 20;
        ";

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox2.SelectionStart;
            string originalText = textBox2.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^0-9a-zA-Zа-яА-Я- ]", "");
            if (originalText != cleanedText)
            {
                textBox2.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox2.SelectionStart = Math.Max(0, currentPosition - diff);
            }// При новом поиске всегда сбрасываем на 1-ю страницу
        }


        private void FillMarkCategoryComboBox()
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                // Склеиваем Марку и Категорию в одну красивую строку для пользователя
                string query = @"SELECT 
                            mc.MarkCategoryID, 
                            CONCAT(m.MarkName, ' (', c.CategoryCarName, ')') AS DisplayText
                         FROM mark_category mc
                         JOIN mark m ON mc.MarkID = m.MarkID
                         JOIN categorycar c ON mc.CategoryID = c.CategoryCarID
                         ORDER BY m.MarkName ASC;";

                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "DisplayText";     // Что видит пользователь
                    comboBox1.ValueMember = "MarkCategoryID";   // Скрытый ID для базы данных
                    comboBox1.SelectedIndex = -1;
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells[0].Value != null)
                {
                    // 1. Запоминаем ID выбранной модели для Редактирования/Удаления
                    selectedModelId = Convert.ToInt32(row.Cells[0].Value);

                    // 2. Подставляем название модели в текстовое поле textBox2
                    textBox2.Text = row.Cells[2].Value.ToString();

                    // 3. Собираем проверочную строку вида "Марка (Категория)" из ячеек сетки
                    string markName = row.Cells[1].Value.ToString();
                    string categoryName = row.Cells[3].Value.ToString();
                    string combinedText = $"{markName} ({categoryName})";

                    // 4. Заставляем комбобокс автоматически выбрать эту строку
                    comboBox1.Text = combinedText;
                }
            }

            button2.Enabled = true;
            button3.Enabled = true;
        }

        private bool IsModelExistsForEdit(string modelName, int markCategoryId, int currentModelId, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                // Ищем совпадения по всей таблице, кроме текущей редактируемой записи
                string checkQuery = @"SELECT COUNT(*) FROM model 
                             WHERE ModelName = @name 
                               AND MarkCategoryID = @mcID 
                               AND ModelID != @currentID";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@name", modelName.Trim());
                    checkCmd.Parameters.AddWithValue("@mcID", markCategoryId);
                    checkCmd.Parameters.AddWithValue("@currentID", currentModelId); // ID текущей строки

                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    return count > 0; // Вернет true, если у ДРУГОЙ марки уже есть такое же имя модели
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || comboBox1.SelectedValue == null)
            {
                ModernMessageBox.Show("Заполните все поля перед добавлением!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string inputModelName = textBox2.Text.Trim();
            int selectedMarkCatID = Convert.ToInt32(comboBox1.SelectedValue);

            // Вызываем нашу новую точную проверку дубликатов
            if (IsModelExists(inputModelName, selectedMarkCatID, connStr))
            {
                ModernMessageBox.Show("Такая модель для выбранной марки и категории уже существует!", "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Блокируем вставку, код дальше не пойдет
            }

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();

                // Проверяем, существует ли уже ТОЧНО ТАКАЯ ЖЕ модель
                string checkQuery = "SELECT COUNT(*) FROM model WHERE ModelName = @name";
                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@name", inputModelName);
                    if (Convert.ToInt64(checkCmd.ExecuteScalar()) > 0)
                    {
                        ModernMessageBox.Show("Такая модель автомобиля уже зарегистрирована!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Вставка новой записи
                string insertQuery = "INSERT INTO model (ModelName, MarkCategoryID) VALUES (@name, @mcID);";
                using (MySqlCommand cmd = new MySqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@name", inputModelName);
                    cmd.Parameters.AddWithValue("@mcID", selectedMarkCatID);
                    cmd.ExecuteNonQuery();
                }
            }

            ModernMessageBox.Show("Модель успешно добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FillDataGrid(strCmd);

            comboBox1.SelectedIndex = -1;
            textBox2.Clear();

            if (comboBox1.SelectedIndex == -1 && textBox2.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedModelId == -1)
            {
                ModernMessageBox.Show("Сначала выберите модель в таблице для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text) || comboBox1.SelectedValue == null)
            {
                ModernMessageBox.Show("Поля не могут быть пустыми!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string inputModelName = textBox2.Text.Trim();
            int selectedMarkCatID = Convert.ToInt32(comboBox1.SelectedValue);

            // ВЫЗЫВАЕМ ПРОВЕРКУ: передаем имя, ID связки И ID текущей модели
            if (IsModelExistsForEdit(inputModelName, selectedMarkCatID, selectedModelId, connStr))
            {
                ModernMessageBox.Show("Такая модель для выбранной марки и категории уже существует у другой записи!", "Ошибка изменения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Блокируем обновление данных
            }

            // ЕСЛИ ВСЁ ОК — ДАЛЬШЕ ИДЕТ ВАШ ОБЫЧНЫЙ КОД ОБНОВЛЕНИЯ:
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string updateQuery = "UPDATE model SET ModelName = @name, MarkCategoryID = @mcID WHERE ModelID = @id;";
                using (MySqlCommand cmd = new MySqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@name", inputModelName);
                    cmd.Parameters.AddWithValue("@mcID", selectedMarkCatID);
                    cmd.Parameters.AddWithValue("@id", selectedModelId);
                    cmd.ExecuteNonQuery();
                }
            }

            ModernMessageBox.Show("Данные модели успешно изменены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FillDataGrid(strCmd);
            comboBox1.SelectedIndex = -1;
            textBox2.Clear();


            if (comboBox1.SelectedIndex == -1 && textBox2.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedModelId == -1)
            {
                ModernMessageBox.Show("Сначала выберите модель в таблице для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = ModernMessageBox.Show("Вы уверены, что хотите безвозвратно удалить эту модель автомобиля?",
                                                  "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = new MySqlConnection(connStr))
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM model WHERE ModelID = @id;";
                        using (MySqlCommand cmd = new MySqlCommand(deleteQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedModelId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    ModernMessageBox.Show("Модель успешно удалена из базы данных.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Очищаем форму после удаления
                    selectedModelId = -1;
                    textBox2.Clear();
                    comboBox1.SelectedIndex = -1;

                    FillDataGrid(strCmd);
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при удалении, марка связана с другими таблицами");
                }

            }
            comboBox1.SelectedIndex = -1;
            textBox2.Clear();


            if (comboBox1.SelectedIndex == -1 && textBox2.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;

            }
        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.Width = Math.Min(1180, workArea.Width - 40);
            this.Height = Math.Min(662, workArea.Height - 40);

            if (workArea.Width <= 1150)
            {
                int contentWidth = this.ClientSize.Width - 24;

                dataGridView1.Left = 12;
                dataGridView1.Width = contentWidth;

                panelFormCard.Left = 12;
                panelFormCard.Width = contentWidth;

                tableButtons.Left = 12;
                tableButtons.Width = contentWidth;

                label8.Left = 12;
                button5.Left = 12 + contentWidth - button5.Width;
                button4.Left = button5.Left - button4.Width - 8;
            }

            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
