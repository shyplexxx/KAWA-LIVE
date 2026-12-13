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
    public partial class MarkForm : Form
    {
        public MarkForm()
        {
            InitializeComponent();
        }

        private int selectedMarkId = -1;

        private void MarkForm_Load(object sender, EventArgs e)
        {
            dis();

            FillDataGrid(strCmd);
            FillRoles();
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

                dataGridView1.Columns["MarkID"].Visible = false;
                dataGridView1.Columns["MarkName"].HeaderText = "Наименование марки";
            }
        }


        int off = 0;
        int click = 1;
        string strCmd = $"SELECT mark.MarkID, mark.MarkName, countrycar.CountryCarName FROM mark JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID order by MarkName asc LIMIT 0, 15;";

        private void button4_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 15;
                strCmd = $"SELECT mark.MarkID, mark.MarkName, countrycar.CountryCarName FROM mark JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID order by MarkName asc LIMIT {off}, 15;";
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
            off = off + 15;
            strCmd = $"SELECT mark.MarkID, mark.MarkName, countrycar.CountryCarName FROM mark JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID order by MarkName asc LIMIT {off}, 15;";
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 15;
                strCmd = $"SELECT mark.MarkID, mark.MarkName, countrycar.CountryCarName FROM mark JOIN countrycar ON mark.CountryCarID = countrycar.CountryCarID order by MarkName asc LIMIT {off}, 15;";
                FillDataGrid(strCmd);
                click--;
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }


        private void FillRoles()
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = "SELECT CountryCarID, CountryCarName FROM `countrycar` ORDER BY CountryCarName";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "CountryCarName"; // то, что видит пользователь
                comboBox1.ValueMember = "CountryCarID";     // ID роли для записи в БД
                comboBox1.SelectedIndex = -1;
            }
        }


        private bool IsExists(string markName, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM mark WHERE MarkName = @mark";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@mark", markName);

                    // ExecuteScalar возвращает object, приводим его к числу
                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());

                    return count > 0; // Возвращает true, если запись найдена
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
        comboBox1.SelectedValue == null)
            {
                ModernMessageBox.Show("Заполните все поля перед добавлением!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(IsExists(textBox1.Text.Trim(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = @"INSERT INTO mark (MarkName, CountryCarID)
                         VALUES (@mark, @CID)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@mark", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@CID", comboBox1.SelectedValue);



                    cmd.ExecuteNonQuery();
                }
            }

            ModernMessageBox.Show("Марка успешно добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;

            if(textBox1.Text == "" && comboBox1.SelectedIndex == -1)
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedMarkId == -1)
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

            string query = "UPDATE mark SET MarkName = @name, CountryCarID = @car WHERE MarkID = @id;";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", supplierName);
                        cmd.Parameters.AddWithValue("@car", comboBox1.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", selectedMarkId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Данные успешно обновлены.");
                    textBox1.Clear();
                    selectedMarkId = -1;

                    // Обновляем таблицу
                    FillDataGrid(strCmd);
                    label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка при изменении: " + ex.Message);
                }
            }

            textBox1.Clear();
            comboBox1.SelectedIndex = -1;

            if (textBox1.Text == "" && comboBox1.SelectedIndex == -1)
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (selectedMarkId == -1)
            {
                ModernMessageBox.Show("Выберите марку из таблицы для удаления.");
                return;
            }

            DialogResult dialogResult = ModernMessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                string query = "DELETE FROM mark WHERE MarkID = @id;";

                using (MySqlConnection con = new MySqlConnection(connStr))
                {
                    try
                    {
                        con.Open();
                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedMarkId);
                            cmd.ExecuteNonQuery();
                        }

                        ModernMessageBox.Show("Запись успешно удалена.");
                        textBox1.Clear();
                        selectedMarkId = -1;

                        // Обновляем таблицу
                        FillDataGrid(strCmd);
                        label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                    }
                    catch (Exception ex)
                    {
                        ModernMessageBox.Show("Ошибка при удалении, марка связана с другими таблицами");
                    }
                }
            }

            textBox1.Clear();
            comboBox1.SelectedIndex = -1;

            if (textBox1.Text == "" && comboBox1.SelectedIndex == -1)
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["MarkID"].Value != null && row.Cells["MarkName"].Value != null)
                {
                    selectedMarkId = Convert.ToInt32(row.Cells["MarkID"].Value);
                    textBox1.Text = row.Cells["MarkName"].Value.ToString();
                    comboBox1.Text = row.Cells["CountryCarName"].Value.ToString();
                }
            }

            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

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
            }// При новом поиске всегда сбрасываем на 1-ю страницу
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
