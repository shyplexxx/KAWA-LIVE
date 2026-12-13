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
    public partial class MarkCategoryForm : Form
    {
        public MarkCategoryForm()
        {
            InitializeComponent();
        }

        private int selectedMarkId = -1;

        private void MarkCategoryForm_Load(object sender, EventArgs e)
        {

            dis();

            FillDataGrid(strCmd);
            FillMark();
            FillCategory();
            
            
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

                dataGridView1.Columns["MarkCategoryID"].Visible = false;
                dataGridView1.Columns["MarkID"].Visible = false;
                dataGridView1.Columns["CategoryCarID"].Visible = false;
                dataGridView1.Columns["MarkName"].HeaderText = "Наименование марки";
                dataGridView1.Columns["CategoryCarName"].HeaderText = "Наименование категории";
            }
        }

        int off = 0;
        int click = 1;
        string strCmd = $"SELECT mark_category.MarkCategoryID, mark.MarkName, mark.MarkID, categorycar.CategoryCarID, categorycar.CategoryCarName FROM mark_category JOIN mark ON mark_category.MarkID = mark.MarkID JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID order by MarkName asc LIMIT 0, 15;";

        private void button4_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 15;
                strCmd = $"SELECT mark_category.MarkCategoryID, mark.MarkName, mark.MarkID, categorycar.CategoryCarID, categorycar.CategoryCarName FROM mark_category JOIN mark ON mark_category.MarkID = mark.MarkID JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID order by MarkName asc LIMIT {off}, 15;";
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
            strCmd = $"SELECT mark_category.MarkCategoryID, mark.MarkName, mark.MarkID, categorycar.CategoryCarID, categorycar.CategoryCarName FROM mark_category JOIN mark ON mark_category.MarkID = mark.MarkID JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID order by MarkName asc LIMIT {off}, 15;";
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 15;
                strCmd = $"SELECT mark_category.MarkCategoryID, mark.MarkName, mark.MarkID, categorycar.CategoryCarID, categorycar.CategoryCarName FROM mark_category JOIN mark ON mark_category.MarkID = mark.MarkID JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID order by MarkName asc LIMIT {off}, 15;";
                FillDataGrid(strCmd);
                click--;
            }

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }


        private void FillMark()
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = @"
                                SELECT 
                                    MarkID, 
                                    MarkName 
                                FROM kp.mark 
                                ORDER BY MarkName ASC";

                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "MarkName";
                comboBox1.ValueMember = "MarkID";
                comboBox1.SelectedIndex = -1;
            }
        }

        private void FillCategory()
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                // Убрали из выборки mark_category.MarkCategoryID, чтобы DISTINCT смог схлопнуть дубликаты
                string query = "SELECT DISTINCT categorycar.CategoryCarID, categorycar.CategoryCarName FROM mark_category JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID ORDER BY categorycar.CategoryCarName ASC;";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "CategoryCarName"; // то, что видит пользователь
                comboBox2.ValueMember = "CategoryCarID";     // ID роли для записи в БД
                comboBox2.SelectedIndex = -1;
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if ((comboBox2.SelectedValue == null || comboBox1.SelectedValue == null))
            {
                ModernMessageBox.Show("Заполните все поля перед добавлением!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsExistsM(comboBox1.SelectedValue.ToString(), connStr) || IsExistsC(comboBox2.SelectedValue.ToString(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                string query = @"INSERT INTO mark_category (MarkID, CategoryID)
                         VALUES (@mark, @CID)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@mark", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@CID", comboBox2.SelectedValue);



                    cmd.ExecuteNonQuery();
                }
            }

            ModernMessageBox.Show("Марка успешно добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            if (comboBox1.Text == "" && comboBox2.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedMarkId == -1)
            {
                ModernMessageBox.Show("Выберите данные из таблицы для редактирования.");
                return;
            }


            if ((comboBox2.SelectedValue == null || comboBox1.SelectedValue == null))
            {
                ModernMessageBox.Show("Заполните все поля перед добавлением!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsExistsM(comboBox1.SelectedValue.ToString(), connStr) && IsExistsC(comboBox2.SelectedValue.ToString(), connStr))
            {
                ModernMessageBox.Show("Такая запись уже есть!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           

            string query = "UPDATE mark_category SET MarkID = @name, CategoryID = @car WHERE MarkCategoryID = @id;";

            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", comboBox1.SelectedValue);
                        cmd.Parameters.AddWithValue("@car", comboBox2.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", selectedMarkId);
                        cmd.ExecuteNonQuery();
                    }

                    ModernMessageBox.Show("Данные успешно обновлены.");
                    comboBox1.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;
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

            if (comboBox1.Text == "" && comboBox2.Text == "")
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
                string query = "DELETE FROM mark_category WHERE MarkCategoryID = @id;";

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
                        comboBox1.SelectedIndex = -1;
                        comboBox2.SelectedIndex = -1;
                        selectedMarkId = -1;

                        // Обновляем таблицу
                        FillDataGrid(strCmd);
                        label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
                    }
                    catch (Exception ex)
                    {
                        ModernMessageBox.Show("Ошибка при удалении, позиция связаза с другими таблицами");
                    }
                }
            }

            if (comboBox1.Text == "" && comboBox2.Text == "")
            {
                button2.Enabled = false;
                button3.Enabled = false;
            }
        }

        private bool IsExistsM(string markID, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                // Передаем и проверяем ОБА комбобокса одновременно
                string checkQuery = "SELECT COUNT(*) FROM mark_category WHERE MarkID = @markID AND CategoryID = @categoryID";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    // Берем значение из первого комбобокса (markID) и из ВТОРОГО комбобокса напрямую
                    checkCmd.Parameters.AddWithValue("@markID", markID);
                    checkCmd.Parameters.AddWithValue("@categoryID", comboBox2.SelectedValue?.ToString());

                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private bool IsExistsC(string categoryID, string connectionString)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                // Делаем точно такой же совместный запрос
                string checkQuery = "SELECT COUNT(*) FROM mark_category WHERE MarkID = @markID AND CategoryID = @categoryID";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                {
                    // Берем значение из ПЕРВОГО комбобокса напрямую и из второго (categoryID)
                    checkCmd.Parameters.AddWithValue("@markID", comboBox1.SelectedValue?.ToString());
                    checkCmd.Parameters.AddWithValue("@categoryID", categoryID);

                    long count = Convert.ToInt64(checkCmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["MarkCategoryID"].Value != null && row.Cells["MarkName"].Value != null)
                {
                    selectedMarkId = Convert.ToInt32(row.Cells["MarkCategoryID"].Value);
                    comboBox1.SelectedValue = Convert.ToInt32(row.Cells[2].Value);

                    // [3] - это categorycar.CategoryCarID.
                    comboBox2.SelectedValue = Convert.ToInt32(row.Cells[3].Value);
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

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
