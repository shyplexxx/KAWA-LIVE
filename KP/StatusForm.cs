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

namespace KP
{
    public partial class StatusForm : Form
    {
        public StatusForm()
        {
            InitializeComponent();
        }

        private int selectedStatusId = -1;


        string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
        string strCmd = $"SELECT * FROM orderstatus ORDER BY(OrderStatusName) asc";
        private void StatusForm_Load(object sender, EventArgs e)
        {
            FillDataGrid(strCmd);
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

                dataGridView1.Columns["OrderStatusID"].Visible = false;
                dataGridView1.Columns["OrderStatusName"].HeaderText = "Наименование статусы";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["OrderStatusID"].Value != null)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Запоминаем ID записи
                selectedStatusId = Convert.ToInt32(row.Cells["OrderStatusID"].Value);

                // Выводим название в textBox1
                textBox1.Text = row.Cells["OrderStatusName"].Value?.ToString() ?? "";
            }
        }

        private bool IsExists(string markName, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM orderstatus WHERE OrderStatusName = @sup";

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
                ModernMessageBox.Show("Введите наименование статуса.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsExists(textBox1.Text.Trim(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO orderstatus (OrderStatusName) VALUES (@name)";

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

                    ModernMessageBox.Show("Статус успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу и сбрасываем ввод
                    RefreshData();
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
                ModernMessageBox.Show("Выберите статус в таблице для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string statusName = textBox1.Text.Trim();

            if (IsExists(textBox1.Text.Trim(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(statusName))
            {
                ModernMessageBox.Show("Наименование статуса не может быть пустым.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE orderstatus SET OrderStatusName = @name WHERE OrderStatusID = @id";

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

                    ModernMessageBox.Show("Статус успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу и сбрасываем ввод
                    RefreshData();
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при редактировании: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedStatusId == -1)
            {
                ModernMessageBox.Show("Выберите статус в таблице для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = ModernMessageBox.Show(
                "Вы действительно хотите удалить выбранный статус?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialogResult != DialogResult.Yes)
                return;

            string query = "DELETE FROM orderstatus WHERE OrderStatusID = @id";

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

                    ModernMessageBox.Show("Статус успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу и сбрасываем ввод
                    RefreshData();
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
