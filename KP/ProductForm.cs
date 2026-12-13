using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KP
{
    public partial class ProductForm : Form
    {
        private const string ImageBasePath = @"photo";
        private int currentEmployeeId = SessionManager.CurrentUserId;
        public ProductForm()
        {
            InitializeComponent();
        }
        string category = "ATV";
        string price = "ASC";
        string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";

        private void ProductForm_Load(object sender, EventArgs e)
        {
            dis();

            label6.Text = $"Продавец: {SessionManager.GetShortFullName(SessionManager.CurrentUserFullName)}";
            label6.Left = button4.Left - label6.Width - 16;
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(label6, SessionManager.CurrentUserFullName);

            FillDataGrid(strCmd);
            FillCategoryComboBox();
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void FillCategoryComboBox()
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();

                // Выбираем только уникальные категории, которые реально используются в таблице-мосте, 
                // и сортируем их по алфавиту (от А до Я)
                string query = @"SELECT DISTINCT 
                            categorycar.CategoryCarID, 
                            categorycar.CategoryCarName 
                         FROM mark_category 
                         JOIN categorycar ON mark_category.CategoryID = categorycar.CategoryCarID 
                         ORDER BY categorycar.CategoryCarName ASC;";

                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow allRow = dt.NewRow();
                    allRow["CategoryCarID"] = 0;
                    allRow["CategoryCarName"] = "Все категории";

                    // Вставляем её в самое начало таблицы (индекс 0)
                    dt.Rows.InsertAt(allRow, 0);

                    // Привязываем полученные данные к вашему комбобоксу
                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "CategoryCarName"; // Пользователь видит название
                    comboBox1.ValueMember = "CategoryCarID";     // В коде вытаскиваем числовой ID

                    // Сбрасываем выделение, чтобы изначально комбобокс был пустым
                    comboBox1.SelectedIndex = -1;
                }
            }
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
                dataGridView1.Columns["Количество на складе"].MinimumWidth = 145;

                dataGridView1.CellPainting -= dataGridView1_CellPainting;
                dataGridView1.CellPainting += dataGridView1_CellPainting;






            }
        }
        int off = 0;
        int click = 1;
        string strCmd = $@"SELECT 
  product.ProductArticle AS 'Артикул',
  mark.MarkName AS 'Марка',
  model.ModelName AS 'Модель',
  categorycar.CategoryCarName AS 'Категория ТС',
  countrycar.CountryCarName AS 'Страна производства',
  product.ProductCost AS 'Цена',
  supplier.SupplierName AS 'Поставщик',
  product.ProductSQ AS 'Количество на складе',
  product.ProductDescription AS 'Описание',
  product.ProductImage AS 'Имя_файла'
FROM kp.product
JOIN kp.supplier ON product.ProductSupplierID = supplier.SupplierID
JOIN kp.model ON product.ProductModelID = model.ModelID
-- ИСПРАВЛЕНИЕ 1: Модель связывается с Mark_Category по ключу MarkCategoryID
JOIN kp.mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
-- ИСПРАВЛЕНИЕ 2: Марка берется из Mark_Category по её MarkID
JOIN kp.mark ON mark_category.MarkID = mark.MarkID
-- ИСПРАВЛЕНИЕ 3: Категория берется из Mark_Category по её CategoryID
JOIN kp.categorycar ON mark_category.CategoryID = categorycar.CategoryCarID
-- Страна подтягивается от марки
JOIN kp.countrycar ON mark.CountryCarID = countrycar.CountryCarID
ORDER BY categorycar.CategoryCarName = 'ATV' ASC
LIMIT 0, 15;";
        private void button7_Click(object sender, EventArgs e)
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

        private void button8_Click(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {

        }

        //private string GetFullPath(string fileName)
        //{
        //    return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo", fileName);
        //}

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // 1. Сначала заполняем все поля карточки товара
            textBox1.Text = row.Cells["Артикул"].Value?.ToString();
            textBox2.Text = row.Cells["Категория ТС"].Value?.ToString();
            textBox3.Text = row.Cells["Марка"].Value?.ToString();
            textBox4.Text = row.Cells["Модель"].Value?.ToString();
            textBox5.Text = row.Cells["Поставщик"].Value?.ToString();
            textBox7.Text = row.Cells["Количество на складе"].Value?.ToString();
            textBox8.Text = row.Cells["Цена"].Value?.ToString();
            textBox10.Text = row.Cells["Описание"].Value?.ToString();

            // 2. Очищаем имя файла от случайных пробелов и переносов строк
            var imageFile = row.Cells["Имя_файла"].Value?
                            .ToString()?
                            .Trim(' ', '\r', '\n', '\t');

            // Освобождаем память от старого фото
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            if (string.IsNullOrEmpty(imageFile))
                return;

            // 3. Безопасно загружаем картинку из C:\ProgramData\MotoSalon\photo через PhotoStorage
            pictureBox1.Image = PhotoStorage.LoadImageSafe(imageFile);
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox1.SelectedIndex == -1) return;

            off = 0; // Сбрасываем страницу на первую при смене категории

            strCmd = GetProductByCategoryQuery(off); // Генерируем правильный SQL
            FillDataGrid(strCmd);

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private string GetProductByCategoryQuery(int currentOffset)
        {
            string baseQuery = @"SELECT 
        product.ProductArticle AS 'Артикул',
        mark.MarkName AS 'Марка',
        model.ModelName AS 'Модель',
        categorycar.CategoryCarName AS 'Категория ТС',
        countrycar.CountryCarName AS 'Страна производства',
        product.ProductCost AS 'Цена',
        supplier.SupplierName AS 'Поставщик',
        product.ProductSQ AS 'Количество на складе',
        product.ProductDescription AS 'Описание',
        product.ProductImage AS 'Имя_файла'
    FROM kp.product
    JOIN kp.supplier ON product.ProductSupplierID = supplier.SupplierID
    JOIN kp.model ON product.ProductModelID = model.ModelID
    JOIN kp.mark_category ON model.MarkCategoryID = mark_category.MarkCategoryID
    JOIN kp.mark ON mark_category.MarkID = mark.MarkID
    JOIN kp.categorycar ON mark_category.CategoryID = categorycar.CategoryCarID
    JOIN kp.countrycar ON mark.CountryCarID = countrycar.CountryCarID";

            // Начинаем сборку условий. 1=1 — это стандартный трюк, чтобы потом просто писать "AND ..."
            string filter = " WHERE 1=1";

            // 1. ФИЛЬТРАЦИЯ (Проверяем, выорана ли конкретная категория и не является ли она сбросом фильтра)
            if (comboBox1.SelectedIndex != -1 &&
                !string.IsNullOrWhiteSpace(comboBox1.Text) &&
                comboBox1.Text != "Все категории" &&
                comboBox1.Text != "Все")
            {
                filter += $" AND categorycar.CategoryCarName = '{comboBox1.Text}'";
            }

            // 2. ПОИСК ПО НАЗВАНИЮ МАРКИ (textBox6)
            string searchText = textBox6.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                filter += $" AND mark.MarkName LIKE '%{searchText}%'";
            }

            // 3. СОРТИРОВКА И СМЕЩЕНИЕ СТРАНИЦ
            if (string.IsNullOrEmpty(price)) price = "DEF";

            string orderAndLimit = "";

            if (price == "DEF")
            {
                // Заглушка: возвращаем исходный порядок по артикулу (или категориям)
                orderAndLimit = $" ORDER BY product.ProductArticle ASC LIMIT {currentOffset}, 15;";
            }
            else
            {
                orderAndLimit = $" ORDER BY product.ProductCost {price}, product.ProductArticle ASC LIMIT {currentOffset}, 15;";
            }


            // Соединяем всё в один монолитный запрос
            return baseQuery + filter + orderAndLimit;
        }






        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            off = 0;
            int currentPosition = textBox6.SelectionStart;
            string originalText = textBox6.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^a-zA-Zа-яА-Я ]", "");
            if (originalText != cleanedText)
            {
                textBox6.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox6.SelectionStart = Math.Max(0, currentPosition - diff);
            }// При новом поиске всегда сбрасываем на 1-ю страницу

            strCmd = GetProductByCategoryQuery(off); // Генерируем запрос с учетом введенного текста
            FillDataGrid(strCmd);

            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            off = 0;

            if (price == "ASC")
            {
                price = "DESC";
            }
            else if (price == "DESC")
            {
                price = "DEF";
            }
            else if (price == "DEF")
            {
                price = "ASC";
            }

            strCmd = GetProductByCategoryQuery(off); // Получаем строку с нужным ORDER BY ролей
            FillDataGrid(strCmd);
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = workArea.Location;
            this.Size = workArea.Size;

            if (workArea.Width <= 1150)
            {
                panelToolbar.Left = 12;
                panelToolbar.Width = this.ClientSize.Width - 24;

                dataGridView1.Left = 12;
                dataGridView1.Width = this.ClientSize.Width - 24;

                tableBottomCards.Left = 12;
                tableBottomCards.Width = this.ClientSize.Width - 24;
                label8.Left = 12;

                // Компактная расстановка фильтров в panelToolbar для ширины 1000 px
                button6.Width = 200;
                button6.Left = panelToolbar.Width - button6.Width - 12;

                comboBox1.Width = 280;
                comboBox1.Left = button6.Left - comboBox1.Width - 12;
                label4.Left = comboBox1.Left - 2;

                textBox6.Left = 12;
                textBox6.Width = comboBox1.Left - textBox6.Left - 14;

                // Компактные поля "Кол-во" и "Цена" в средней карточке
                textBox7.Width = 95;
                label7.Left = 120;
                textBox8.Left = 120;
                textBox8.Width = panelDescCard.ClientSize.Width - textBox8.Left - 14;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Укажи здесь точное имя столбца с количеством товара из твоего запроса
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Количество на складе" && e.Value != null)

            {
                if (!int.TryParse(e.Value.ToString(), out int count))
                    return;

                e.PaintBackground(e.CellBounds, true);

                Color pillBg;
                Color dotColor;
                Color textColor;
                string displayText;

                if (count == 0)
                {
                    // Критично: товара нет
                    pillBg = Color.FromArgb(254, 226, 226);
                    dotColor = Color.FromArgb(239, 68, 68);
                    textColor = Color.FromArgb(185, 28, 28);
                    displayText = "Нет в наличии";
                }
                else if (count < 3)
                {
                    // Предупреждение: меньше 3 шт.
                    pillBg = Color.FromArgb(254, 243, 199);
                    dotColor = Color.FromArgb(245, 158, 11);
                    textColor = Color.FromArgb(180, 83, 9);
                    displayText = $"{count} шт. (мало)";
                }
                else
                {
                    // Нормальный остаток: спокойный нейтральный стиль без визуального шума
                    pillBg = Color.FromArgb(241, 245, 249);
                    dotColor = Color.FromArgb(16, 185, 129);
                    textColor = Color.FromArgb(51, 65, 85);
                    displayText = $"{count} шт.";
                }

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using (Font badgeFont = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold))
                {
                    SizeF textSize = e.Graphics.MeasureString(displayText, badgeFont);
                    int pillHeight = 24;
                    int pillWidth = (int)textSize.Width + 28;
                    int pillX = e.CellBounds.X + 8;
                    int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;

                    Rectangle pillRect = new Rectangle(pillX, pillY, pillWidth, pillHeight);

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

                    int dotSize = 7;
                    int dotX = pillX + 10;
                    int dotY = pillY + (pillHeight - dotSize) / 2;
                    using (SolidBrush dotBrush = new SolidBrush(dotColor))
                        e.Graphics.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);

                    Rectangle textRect = new Rectangle(dotX + dotSize + 4, pillY, pillWidth - 20, pillHeight);
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    using (SolidBrush textBrush = new SolidBrush(textColor))
                        e.Graphics.DrawString(displayText, badgeFont, textBrush, textRect, sf);
                }

                e.Handled = true;
            }
        }
    }
}
