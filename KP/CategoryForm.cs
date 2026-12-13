using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KP
{
    public partial class CategoryForm : Form
    {
        public CategoryForm()
        {
            InitializeComponent();
        }

        private int selectedStatusId = -1;
        string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
        string strCmd = $"SELECT * FROM categorycar ORDER BY(CategoryCarName) asc";

        private void CategoryFormcs_Load(object sender, EventArgs e)
        {
            dis();

            FillDataGrid(strCmd);
            button2.Enabled = false;
            button3.Enabled = false;
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }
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

                dataGridView1.Columns["CategoryCarID"].Visible = false;
                dataGridView1.Columns["CategoryCarName"].HeaderText = "Наименование категории";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["CategoryCarID"].Value != null)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Запоминаем ID записи
                selectedStatusId = Convert.ToInt32(row.Cells["CategoryCarID"].Value);

                // Выводим название в textBox1
                textBox1.Text = row.Cells["CategoryCarName"].Value?.ToString() ?? "";
            }
            button2.Enabled = true;
            button3.Enabled = true;
        }

        private bool IsExists(string markName, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM categorycar WHERE CategoryCarName = @sup";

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
            string statusName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(statusName))
            {
                ModernMessageBox.Show("Введите наименование категории.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsExists(textBox1.Text.Trim(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO categorycar (CategoryCarName) VALUES (@name);";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", statusName);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("категория успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу и сбрасываем ввод
                    RefreshData();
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
        private void RefreshData()
        {
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            textBox1.Clear();
            selectedStatusId = -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedStatusId == -1)
            {
                ModernMessageBox.Show("Выберите катеорию в таблице для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            string statusName = textBox1.Text.Trim();

            

            string query = "UPDATE categorycar SET CategoryCarName = @name WHERE CategoryCarID = @id";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", statusName);
                        cmd.Parameters.AddWithValue("@id", selectedStatusId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Категория успешно обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу и сбрасываем ввод
                    RefreshData();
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

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.Width = Math.Min(1160, workArea.Width - 40);
            this.Height = Math.Min(646, workArea.Height - 40);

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
            }

            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (selectedStatusId == -1)
            {
                ModernMessageBox.Show("Выберите категорию в таблице для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = ModernMessageBox.Show(
                "Вы действительно хотите удалить выбранную категорию?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialogResult != DialogResult.Yes)
                return;

            string query = "DELETE FROM categorycar WHERE CategoryCarID = @id";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedStatusId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Категория успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу и сбрасываем ввод
                    RefreshData();
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при удалении, категория связана с другими таблицами", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^a-zA-Zа-яА-Я- ]", "");
            if (originalText != cleanedText)
            {
                textBox1.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox1.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
