using KP.Properties;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SafeInfoOrder sf = new SafeInfoOrder();
        private void Form2_Load(object sender, EventArgs e)
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.Width = Math.Min(1120, workArea.Width - 60);
            this.Height = Math.Min(620, workArea.Height - 60);
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );

            label5.Text = SafeInfoOrder.Number?.ToString() ?? "-";
            string fullClientName = SafeInfoOrder.ClientName?.ToString() ?? "Не указан";
            label6.Text = SessionManager.GetTruncatedFullName(fullClientName, 40);

            // Добавляем всплывающую подсказку с полным ФИО при наведении мыши
            ToolTip clientTip = new ToolTip();
            clientTip.SetToolTip(label6, fullClientName);

            label7.Text = SafeInfoOrder.OrderDate?.ToString() ?? "-";

            // 1. Настраиваем структуру колонок таблицы
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Article", "Артикул");
            dataGridView1.Columns.Add("Name", "Наименование");
            dataGridView1.Columns.Add("Quantity", "Кол-во");
            dataGridView1.Columns.Add("PricePerItem", "Стоимость позиции");

            string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
            int discountPercent = 0;

            if (SafeInfoOrder.Number != null)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();

                        // 2. Загружаем все товары этого заказа напрямую из orderproduct + product + mark + model
                        string itemsQuery = @"
                    SELECT 
                        op.OrderProductArticle AS Article,
                        CONCAT(m.MarkName, ' ', md.ModelName) AS FullName,
                        op.OrderProductCount AS Quantity,
                        op.OrderProductFullPrice AS FullPrice
                    FROM orderproduct op
                    JOIN product p ON op.OrderProductArticle = p.ProductArticle
                    JOIN model md ON p.ProductModelID = md.ModelID
                    JOIN mark_category mc ON md.MarkCategoryID = mc.MarkCategoryID
                    JOIN mark m ON mc.MarkID = m.MarkID
                    WHERE op.OrderID = @orderId;";

                        using (MySqlCommand cmd = new MySqlCommand(itemsQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@orderId", SafeInfoOrder.Number);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    dataGridView1.Rows.Add(
                                        reader["Article"].ToString(),
                                        reader["FullName"].ToString(),
                                        reader["Quantity"].ToString(),
                                        $"{Convert.ToDecimal(reader["FullPrice"]):N2} руб."
                                    );
                                }
                            }
                        }

                        // 3. Получаем процент скидки заказа
                        string discountQuery = "SELECT OrderDiscount FROM `order` WHERE OrderID = @orderId LIMIT 1;";
                        using (MySqlCommand discCmd = new MySqlCommand(discountQuery, conn))
                        {
                            discCmd.Parameters.AddWithValue("@orderId", SafeInfoOrder.Number);
                            var discResult = discCmd.ExecuteScalar();
                            if (discResult != null && discResult != DBNull.Value)
                            {
                                discountPercent = Convert.ToInt32(discResult);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show("Ошибка загрузки состава заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // 4. Выводим общую сумму и скидку
            string rawTotal = SafeInfoOrder.TotalPrice?.ToString() ?? "0";
            label8.Text = $"{rawTotal} руб.";

            if (discountPercent > 0)
            {
                labelDiscountValue.Text = $"{discountPercent}%";
                labelDiscountValue.ForeColor = Color.FromArgb(4, 120, 87);
            }
            else
            {
                labelDiscountValue.Text = "0%";
                labelDiscountValue.ForeColor = Color.FromArgb(15, 23, 42);
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
