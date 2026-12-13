using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KP
{
    public partial class CountryForm : Form
    {
        public CountryForm()
        {
            InitializeComponent();
        }

        // Хранит ID текущей выбранной записи (-1 означает, что запись не выбрана)
        private int selectedId = -1;


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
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

                dataGridView1.Columns["CountryCarID"].Visible = false;
                dataGridView1.Columns["CountryCarName"].HeaderText = "Наименование страны";
            }
        }

        int off = 0;
        int click = 1;
        string strCmd = $"SELECT * FROM countrycar order by CountryCarName asc LIMIT 0, 20;";

        private void CountryForm_Load(object sender, EventArgs e)
        {

            dis();

            FillDataGrid(strCmd);
            button2.Enabled = false;
            button3.Enabled = false;
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 20;
                strCmd = $"SELECT * FROM countrycar order by CountryCarName asc LIMIT {off}, 20; ";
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
            strCmd = $"SELECT * FROM countrycar order by CountryCarName asc LIMIT {off}, 20;";
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 20;
                strCmd = $"SELECT * FROM countrycar order by CountryCarName asc LIMIT {off}, 20;";
                FillDataGrid(strCmd);
                click--;
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Получаем ID записи (замените "CountryCarID" на имя вашего столбца с ID, например "StatusID")
                if (row.Cells["CountryCarID"].Value != null &&
                    int.TryParse(row.Cells["CountryCarID"].Value.ToString(), out int id))
                {
                    selectedId = id;
                }

                // Подставляем наименование в textBox1 (замените "CountryCarName" на имя вашего столбца статуса)
                if (row.Cells["CountryCarName"].Value != null)
                {
                    textBox1.Text = row.Cells["CountryCarName"].Value.ToString();
                }
            }

            button2.Enabled = true;
            button3.Enabled = true;
        }

        private bool IsExists(string markName, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM countrycar WHERE CountryCarName = @sup";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@sup", markName);

                    // ExecuteScalar возвращает object, приводим его к числу
                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());

                    return count > 0; // Возвращает true, если запись найдена
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                ModernMessageBox.Show("Введите наименование страны.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsExists(textBox1.Text.Trim(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Замените countrycar, CountryCarName на имена вашей таблицы и столбцов (например, statuses, StatusName)
            string query = "INSERT INTO countrycar (CountryCarName) VALUES (@name);";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Запись успешно добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Очищаем поле ввода и сбрасываем выбранный ID
                    textBox1.Clear();
                    selectedId = -1;

                    // Обновляем данные в таблице
                    FillDataGrid(strCmd);
                    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            if(textBox1.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                ModernMessageBox.Show("Выберите запись из таблицы для редактирования.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                ModernMessageBox.Show("Поле не может быть пустым.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsExists(textBox1.Text.Trim(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Замените countrycar, CountryCarName, CountryCarID под вашу структуру
            string query = "UPDATE countrycar SET CountryCarName = @name WHERE CountryCarID = @id;";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Запись успешно обновлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox1.Clear();
                    selectedId = -1;

                    FillDataGrid(strCmd);
                    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при редактировании: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            if (textBox1.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                ModernMessageBox.Show("Выберите запись из таблицы для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = ModernMessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialogResult != DialogResult.Yes)
                return;

            // Замените countrycar, CountryCarID под вашу структуру
            string query = "DELETE FROM countrycar WHERE CountryCarID = @id;";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Запись успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox1.Clear();
                    selectedId = -1;

                    FillDataGrid(strCmd);
                    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при удалении, страна связана с другими таблицами" , "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            if (textBox1.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox1.SelectionStart;
            string originalText = textBox1.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^а-яА-Я-]", "");
            if (originalText != cleanedText)
            {
                textBox1.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox1.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.Width = Math.Min(1160, workArea.Width - 40);
            this.Height = Math.Min(650, workArea.Height - 40);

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
