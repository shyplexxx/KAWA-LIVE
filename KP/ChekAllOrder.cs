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
    public partial class ChekAllOrder : Form
    {
        public ChekAllOrder()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
        }

        private void ChekAllOrder_Load(object sender, EventArgs e)
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = workArea.Location;
            this.Size = workArea.Size;

            if (workArea.Width <= 1150)
            {
                dataGridView1.Left = 12;
                dataGridView1.Width = this.ClientSize.Width - 24;

                tableBottomCards.Left = 12;
                tableBottomCards.Width = this.ClientSize.Width - 24;
                label8.Left = 12;

                // Компактная ширина кнопок внутри левой карточки фильтров (для проектора 1024x768)
                int btnWidth = 215;
                button5.Width = btnWidth;
                button5.Left = panelFilterCard.ClientSize.Width - btnWidth - 14;

                button1.Width = btnWidth;
                button1.Left = panelFilterCard.ClientSize.Width - btnWidth - 14;

                textBox4.Width = button5.Left - textBox4.Left - 14;
            }

            label4.Text = $"Продавец: {SessionManager.GetShortFullName(SessionManager.CurrentUserFullName)}";
            label4.Left = button4.Left - label4.Width - 16;
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(label4, SessionManager.CurrentUserFullName);

            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            button2.Enabled = false;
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

                dataGridView1.Columns["OrderID"].HeaderText = "Номер заказа";
                dataGridView1.Columns["OrderDate"].HeaderText = "Дата заказа";
                dataGridView1.Columns["ClentFIO"].HeaderText = "ФИО клиента";
                dataGridView1.Columns["EmployeeFIO"].HeaderText = "ФИО работника";
                dataGridView1.Columns["ProductArticle"].HeaderText = "Артикул";
                dataGridView1.Columns["OrderProductCount"].HeaderText = "Кол-во";
                dataGridView1.Columns["(orderproduct.OrderProductFullPrice / NULLIF(orderproduct.OrderProductCount, 0))"].HeaderText = "Стоимость одного товара";
                dataGridView1.Columns["OrderProductFullPrice"].HeaderText = "Полная стоимость";
                dataGridView1.Columns["OrderStatusName"].HeaderText = "Статус";

                dataGridView1.CellPainting -= dataGridView1_CellPainting;
                dataGridView1.CellPainting += dataGridView1_CellPainting;




            }
        }
        int off = 0;
        int click = 1;
        string strCmd = $@"SELECT 
  `order`.OrderID,
  `order`.OrderDate,
  client.ClentFIO,
  employee.EmployeeFIO,
  product.ProductArticle,
  orderproduct.OrderProductCount,
  (orderproduct.OrderProductFullPrice / NULLIF(orderproduct.OrderProductCount, 0)),
  orderproduct.OrderProductFullPrice,
  orderstatus.OrderStatusName
FROM `order`
JOIN client ON `order`.OrderCleintID = client.CleintID
JOIN employee ON `order`.OrderEmployeeID = employee.EmployeeID
JOIN orderproduct ON `order`.OrderID = orderproduct.OrderID
JOIN product ON orderproduct.OrderProductArticle = product.ProductArticle
JOIN orderstatus ON `order`.OrderStatusID = orderstatus.OrderStatusID
ORDER BY `order`.OrderID DESC
LIMIT 0, 15;";


        private void button3_Click(object sender, EventArgs e)
        {
            if (off > 0)
            {
                off = off - 15;
                strCmd = GetProductByCategoryQuery(off);
                FillDataGrid(strCmd);
            }
            else
            {
                return;
            }
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            off = off + 15;
            strCmd = GetProductByCategoryQuery(off);
            FillDataGrid(strCmd);
            click++;

            if (dataGridView1.RowCount == 0)
            {
                off = off - 15;
                strCmd = GetProductByCategoryQuery(off);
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
                SafeInfoOrder.Number = row.Cells["OrderID"].Value?.ToString();
                SafeInfoOrder.OrderDate = row.Cells["OrderDate"].Value?.ToString();
                SafeInfoOrder.ClientName = row.Cells["ClentFIO"].Value?.ToString();
                SafeInfoOrder.EmployeeName = row.Cells["EmployeeFIO"].Value?.ToString();
                SafeInfoOrder.Article = row.Cells["ProductArticle"].Value?.ToString();
                SafeInfoOrder.Quantity = row.Cells["OrderProductCount"].Value?.ToString();
                SafeInfoOrder.PricePerItem = row.Cells["(orderproduct.OrderProductFullPrice / NULLIF(orderproduct.OrderProductCount, 0))"].Value?.ToString();
                SafeInfoOrder.TotalPrice = row.Cells["OrderProductFullPrice"].Value?.ToString();
                SafeInfoOrder.Status = row.Cells["OrderStatusName"].Value?.ToString();


            }
            button2.Enabled = true;
            label3.Text = $"Сумма дохода: {SafeInfoOrder.TotalPrice}";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (Form backdrop = new Form())
            {
                backdrop.StartPosition = FormStartPosition.Manual;
                backdrop.FormBorderStyle = FormBorderStyle.None;
                backdrop.Opacity = 0.55;
                backdrop.BackColor = Color.Black;
                backdrop.Location = this.Location;
                backdrop.Size = this.Size;
                backdrop.ShowInTaskbar = false;
                backdrop.Owner = this;
                backdrop.Show();

                using (Form2 mainForm = new Form2())
                {
                    mainForm.Owner = backdrop;
                    mainForm.StartPosition = FormStartPosition.CenterParent;
                    mainForm.ShowDialog();
                }
            }

            button2.Enabled = false;

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            off = 0; // При новом поиске всегда сбрасываем на 1-ю страницу
            int currentPosition = textBox4.SelectionStart;
            string originalText = textBox4.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^0-9]", "");
            if (originalText != cleanedText)
            {
                textBox4.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox4.SelectionStart = Math.Max(0, currentPosition - diff);
            }

            strCmd = GetProductByCategoryQuery(off); // Генерируем запрос с учетом введенного текста
            FillDataGrid(strCmd);

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private string GetProductByCategoryQuery(int currentOffset)
        {
            string searchText = textBox4.Text.Trim();

            // Базовый SQL-запрос со всеми твоими JOIN
            string baseQuery = @"SELECT 
                            `order`.OrderID,
                            `order`.OrderDate,
                            client.ClentFIO,
                            employee.EmployeeFIO,
                            product.ProductArticle,
                            orderproduct.OrderProductCount,
                            (orderproduct.OrderProductFullPrice / NULLIF(orderproduct.OrderProductCount, 0)),
                            orderproduct.OrderProductFullPrice,
                            orderstatus.OrderStatusName
                        FROM `order`
                            JOIN client ON `order`.OrderCleintID = client.CleintID
                            JOIN employee ON `order`.OrderEmployeeID = employee.EmployeeID
                            JOIN orderproduct ON order.OrderID = orderproduct.OrderID
                            JOIN product ON orderproduct.OrderProductArticle = product.ProductArticle
                            JOIN orderstatus ON `order`.OrderStatusID = orderstatus.OrderStatusID";

            List<string> conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                conditions.Add($"`order`.OrderID LIKE '%{searchText}%'");
            }
            if (checkBox1.Checked)
            {
                conditions.Add("orderstatus.OrderStatusName = 'Выполнен'");
            }
            else if (checkBox3.Checked)
            {
                conditions.Add("orderstatus.OrderStatusName = 'Отменен'");
            }
            string whereClause = "";
            if (conditions.Count > 0)
            {
                whereClause = " WHERE " + string.Join(" AND ", conditions);
            }

            if (string.IsNullOrEmpty(price)) price = "ASC";

            string orderAndLimit = $" ORDER BY orderproduct.OrderProductFullPrice {price} LIMIT {currentOffset}, 15;";

            return baseQuery + whereClause + orderAndLimit;
        }
        string price = "ASC";
        private void button5_Click(object sender, EventArgs e)
        {
            off = 0;

            if (price == "ASC")
            {
                price = "DESC";
            }
            else if (price == "DESC")
            {
                price = "ASC";
            }

            strCmd = GetProductByCategoryQuery(off); // Получаем строку с нужным ORDER BY ролей
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox3.Checked = false;
            strCmd = $@"SELECT 
  `order`.OrderID,
  `order`.OrderDate,
  client.ClentFIO,
  employee.EmployeeFIO,
  product.ProductArticle,
  orderproduct.OrderProductCount,
  (orderproduct.OrderProductFullPrice / NULLIF(orderproduct.OrderProductCount, 0)),
  orderproduct.OrderProductFullPrice,
  orderstatus.OrderStatusName
FROM `order`
JOIN client ON `order`.OrderCleintID = client.CleintID
JOIN employee ON `order`.OrderEmployeeID = employee.EmployeeID
JOIN orderproduct ON order.OrderID = orderproduct.OrderID
JOIN product ON orderproduct.OrderProductArticle = product.ProductArticle
JOIN orderstatus ON `order`.OrderStatusID = orderstatus.OrderStatusID ORDER BY(ClentFIO) asc LIMIT 0, 15;";

            textBox4.Clear();
            price = "ASC";
            FillDataGrid(strCmd);
           
                
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            off = 0;
            if (checkBox1.Checked)
            {
                checkBox3.Checked = false; // Выключаем "Отменен", если включили "Выполнен"
            }

            // Просто пересобираем запрос и обновляем грид
            strCmd = GetProductByCategoryQuery(off);
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";

        }

        string q = "";
        string q2 = "";

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            off = 0;
            if (checkBox3.Checked)
            {
                checkBox1.Checked = false; // Выключаем "Выполнен", если включили "Отменен"
            }

            // Просто пересобираем запрос и обновляем грид
            strCmd = GetProductByCategoryQuery(off);
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "ClentFIO" && e.Value != null)
            {
                string fullFio = e.Value.ToString().Trim();
                string[] parts = fullFio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 3)
                {
                    // ИСПРАВЛЕНО: Добавлены квадратные скобки, [1], [2] для получения конкретных слов
                    string lastName = parts[0];   // Кучин
                    string firstName = parts[1];  // Иван
                    string middleName = parts[2]; // Ковригин

                    // Берем только ПЕРВУЮ букву фамилии и отчества
                    string lastInitial = lastName.Substring(0, 1).ToUpper();   // К
                    string middleInitial = middleName.Substring(0, 1).ToUpper(); // К

                    // Формируем строгую маску: Иван К.К
                    e.Value = $"{firstName} {lastInitial}.{middleInitial}";

                    e.FormattingApplied = true;
                }
            }

            if (dataGridView1.Columns[e.ColumnIndex].Name == "EmployeeFIO" && e.Value != null)
            {
                string fullFio = e.Value.ToString().Trim();
                string[] parts = fullFio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 3)
                {
                    // ИСПРАВЛЕНО: Добавлены квадратные скобки, [1], [2] для получения конкретных слов
                    string lastName = parts[0];   // Кучин
                    string firstName = parts[1];  // Иван
                    string middleName = parts[2]; // Ковригин

                    // Берем только ПЕРВУЮ букву фамилии и отчества
                    string lastInitial = lastName.Substring(0, 1).ToUpper();   // К
                    string middleInitial = middleName.Substring(0, 1).ToUpper(); // К

                    // Формируем строгую маску: Иван К.К
                    e.Value = $"{firstName} {lastInitial}.{middleInitial}";

                    e.FormattingApplied = true;
                }
            }

            //if (e.RowIndex < 0 || !dataGridView1.Columns.Contains("OrderStatusName"))
            //    return;

            //var statusValue = dataGridView1.Rows[e.RowIndex].Cells["OrderStatusName"].Value;
            //if (statusValue == null)
            //    return;

            //string status = statusValue.ToString().Trim();

            //if (status.Equals("Выполнен", StringComparison.OrdinalIgnoreCase))
            //{
            //    e.CellStyle.BackColor = Color.FromArgb(236, 253, 245);          // Нежно-зеленый фон всей строки
            //    e.CellStyle.ForeColor = Color.FromArgb(6, 78, 59);
            //    e.CellStyle.SelectionBackColor = Color.FromArgb(167, 243, 208);
            //    e.CellStyle.SelectionForeColor = Color.FromArgb(6, 78, 59);
            //}
            //else if (status.Equals("Отменен", StringComparison.OrdinalIgnoreCase))
            //{
            //    e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);          // Нежно-красный фон всей строки
            //    e.CellStyle.ForeColor = Color.FromArgb(127, 29, 29);
            //    e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202);
            //    e.CellStyle.SelectionForeColor = Color.FromArgb(127, 29, 29);
            //}

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == "OrderStatusName" && e.Value != null)
            {
                // Рисуем стандартный фон и нижнюю границу ячейки
                e.PaintBackground(e.CellBounds, true);

                string status = e.Value.ToString().Trim();

                // Палитра по умолчанию (янтарный — для промежуточных статусов)
                Color pillBg = Color.FromArgb(255, 251, 235);
                Color dotColor = Color.FromArgb(245, 158, 11);
                Color textColor = Color.FromArgb(180, 83, 9);

                if (status.Equals("Выполнен", StringComparison.OrdinalIgnoreCase))
                {
                    pillBg = Color.FromArgb(209, 250, 229);
                    dotColor = Color.FromArgb(16, 185, 129);
                    textColor = Color.FromArgb(4, 120, 87);
                }
                else if (status.Equals("Отменен", StringComparison.OrdinalIgnoreCase))
                {
                    pillBg = Color.FromArgb(254, 226, 226);
                    dotColor = Color.FromArgb(239, 68, 68);
                    textColor = Color.FromArgb(185, 28, 28);
                }

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using (Font badgeFont = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold))
                {
                    SizeF textSize = e.Graphics.MeasureString(status, badgeFont);
                    int pillHeight = 24;
                    int pillWidth = (int)textSize.Width + 28; // место под точку и отступы
                    int pillX = e.CellBounds.X + 8;
                    int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;

                    Rectangle pillRect = new Rectangle(pillX, pillY, pillWidth, pillHeight);

                    // Рисуем скругленную капсулу
                    using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        int d = pillHeight;
                        path.AddArc(pillRect.X, pillRect.Y, d, d, 180, 90);
                        path.AddArc(pillRect.Right - d, pillRect.Y, d, d, 270, 90);
                        path.AddArc(pillRect.Right - d, pillRect.Bottom - d, d, d, 0, 90);
                        path.AddArc(pillRect.X, pillRect.Bottom - d, d, d, 90, 90);
                        path.CloseFigure();

                        using (SolidBrush bgBrush = new SolidBrush(pillBg))
                            e.Graphics.FillPath(bgBrush, path);
                    }

                    // Рисуем цветную точку-индикатор слева внутри капсулы
                    int dotSize = 7;
                    int dotX = pillX + 10;
                    int dotY = pillY + (pillHeight - dotSize) / 2;
                    using (SolidBrush dotBrush = new SolidBrush(dotColor))
                        e.Graphics.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);

                    // Рисуем текст статуса
                    Rectangle textRect = new Rectangle(dotX + dotSize + 4, pillY, pillWidth - 20, pillHeight);
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    using (SolidBrush textBrush = new SolidBrush(textColor))
                        e.Graphics.DrawString(status, badgeFont, textBrush, textRect, sf);
                }

                e.Handled = true;
            }
        }
    }
}
