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
    public partial class SupllierForm : Form
    {
        public SupllierForm()
        {
            InitializeComponent();
        }

        private int selectedSupplierId = -1;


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

                dataGridView1.Columns["SupplierID"].Visible = false;
                dataGridView1.Columns["SupplierName"].HeaderText = "Наименование поставщика";
            }
        }

        int off = 0;
        int click = 1;
        string strCmd = $"SELECT * FROM supplier order by SupplierName asc LIMIT 0, 20;";

        private void SupllierForm_Load(object sender, EventArgs e)
        {
            dis();


            FillDataGrid(strCmd);
            button2.Enabled = false;
            button3.Enabled = false;
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private bool IsExists(string markName, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM supplier WHERE SupplierName = @sup";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@sup", markName);

                    // ExecuteScalar возвращает object, приводим его к числу
                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());

                    return count > 0; // Возвращает true, если запись найдена
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 20;
                strCmd = $"SELECT * FROM supplier order by SupplierName asc LIMIT {off}, 20;";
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
            strCmd = $"SELECT * FROM supplier order by SupplierName asc LIMIT {off}, 20;";
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 20;
                strCmd = $"SELECT * FROM supplier order by SupplierName asc LIMIT {off}, 20;";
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

                if (row.Cells["SupplierID"].Value != null && row.Cells["SupplierName"].Value != null)
                {
                    selectedSupplierId = Convert.ToInt32(row.Cells["SupplierID"].Value);
                    textBox1.Text = row.Cells["SupplierName"].Value.ToString();
                }
            }
            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string supplierName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(supplierName))
            {
                ModernMessageBox.Show("Введите наименование поставщика.");
                return;
            }

            if (IsExists(supplierName, connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO supplier (SupplierName) VALUES (@name);";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", supplierName);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Поставщик успешно добавлен!", "Системные уведомления");
                    textBox1.Clear();
                    selectedSupplierId = -1;

                    // Обновляем таблицу
                    FillDataGrid(strCmd);
                    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при добавлении: " + ex.Message);
                }
            }

            if( textBox1.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == -1)
            {
                ModernMessageBox.Show("Выберите поставщика из таблицы для редактирования.");
                return;
            }


            string supplierName = textBox1.Text.Trim();

            if (IsExists(supplierName, connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(supplierName))
            {
                ModernMessageBox.Show("Поле не может быть пустым.");
                return;
            }

            string query = "UPDATE supplier SET SupplierName = @name WHERE SupplierID = @id;";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", supplierName);
                        cmd.Parameters.AddWithValue("@id", selectedSupplierId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Данные успешно обновлены.");
                    textBox1.Clear();
                    selectedSupplierId = -1;

                    // Обновляем таблицу
                    FillDataGrid(strCmd);
                    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при изменении: " + ex.Message);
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
            if (selectedSupplierId == -1)
            {
                ModernMessageBox.Show("Выберите поставщика из таблицы для удаления.");
                return;
            }

            DialogResult dialogResult = ModernMessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                string query = "DELETE FROM supplier WHERE SupplierID = @id;";

                using (MySqlConnection con = new MySqlConnection(connStr))
                {
                    try
                    {
                        con.Open();
                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedSupplierId);
                            cmd.ExecuteNonQuery();
                        }

                        ModernMessageBox.Show("Запись успешно удалена.");
                        textBox1.Clear();
                        selectedSupplierId = -1;

                        // Обновляем таблицу
                        FillDataGrid(strCmd);
                        label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                    }
                    catch (Exception ex)
                    {
                        ModernMessageBox.Show("Ошибка при удалении, возможно запись имеет связи с другими таблицами");
                    }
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
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^0-9a-zA-Zа-яА-Я- ]", "");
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
    }
}
