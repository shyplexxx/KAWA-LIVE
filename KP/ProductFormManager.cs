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
    public partial class ProductFormManager : Form
    {
        private const string ImageBasePath = @"photo";
        private string selectedImagePath = "";
        public ProductFormManager()
        {
            InitializeComponent();
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                ResetToNewProductMode();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        string category = "ATV";
        string price = "ASC";
        string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";

        private void ProductForm_Load(object sender, EventArgs e)
        {
            dis();



            label6.Text = $"Менеджер: {SessionManager.GetShortFullName(SessionManager.CurrentUserFullName)}";
            label6.Left = button4.Left - label6.Width - 16;
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(label6, SessionManager.CurrentUserFullName);
            GenerateNextArticle();
            LoadCategories();   
            FillDataGrid(strCmd);
            LoadSuppliers();
            FillCategoryComboBox();
            label8.Text = $"Количество записей на форме - {dataGridView1.RowCount}";
            
            button2.Enabled = false;
            button3.Enabled = false;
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

        private string GetFullPath(string fileName)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo", fileName);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            


            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["Артикул"].Value?.ToString();
                comboBox2.Text = row.Cells["Категория ТС"].Value.ToString();
                LoadMarksByCategory();
                comboBox3.Text = row.Cells["Марка"].Value.ToString();
                LoadModelsByMarkAndCategory();
                comboBox4.Text = row.Cells["Модель"].Value.ToString();
                comboBox5.Text = row.Cells["Поставщик"].Value?.ToString();
                textBox7.Text =  row.Cells["Количество на складе"].Value?.ToString();
                textBox8.Text = row.Cells["Цена"].Value?.ToString();
                textBox10.Text =  row.Cells["Описание"].Value?.ToString();

                var imageFile = row.Cells["Имя_файла"].Value?
                   .ToString()?
                   .Trim(' ', '\r', '\n', '\t');

                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                pictureBox1.Image = PhotoStorage.LoadImageSafe(imageFile);

            }

            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private bool IsProductDuplicate(string mark, string model, string supplier, string currentArticle = "")
        {
            // Проверяем существование связки по текстовым названиям
            string query = @"
        SELECT COUNT(*) FROM kp.product p
        JOIN kp.model m ON p.ProductModelID = m.ModelID
        JOIN kp.mark_category mc ON m.MarkCategoryID = mc.MarkCategoryID
        JOIN kp.mark mk ON mc.MarkID = mk.MarkID
        JOIN kp.supplier s ON p.ProductSupplierID = s.SupplierID
        WHERE mk.MarkName = @Mark 
          AND m.ModelName = @Model 
          AND s.SupplierName = @Supplier
          AND p.ProductArticle != @CurrentArticle"; // Исключаем проверяемый артикул

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Mark", mark);
                cmd.Parameters.AddWithValue("@Model", model);
                cmd.Parameters.AddWithValue("@Supplier", supplier);
                cmd.Parameters.AddWithValue("@CurrentArticle", currentArticle);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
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
            }// При новом поиске всегда сбрасываем на 1-ю страницу // При новом поиске всегда сбрасываем на 1-ю страницу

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

        private void button1_Click(object sender, EventArgs e)
        {
            string article = textBox1.Text.Trim();
            string mark = comboBox3.Text;
            string model = comboBox4.Text;
            string supplier = comboBox5.Text;

            // Валидация заполнения полей
            if (string.IsNullOrEmpty(article) || string.IsNullOrEmpty(mark) || string.IsNullOrEmpty(model) || string.IsNullOrEmpty(supplier))
            {
                ModernMessageBox.Show("Заполните Артикул, Марку, Модель и Поставщика!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Проверка на дубликат (Марка + Модель + Поставщик)
            if (IsProductDuplicate(mark, model, supplier))
            {
                ModernMessageBox.Show("Товар с такой Маркой, Моделью и Поставщиком уже существует в базе!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Обработка картинки
            // Если пользователь загрузил новую картинку — берем её, иначе оставляем ту, что была в строке таблицы
            string fileNameInDb = dataGridView1.CurrentRow?.Cells["Имя_файла"].Value?.ToString() ?? "default.jpg";

            if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
            {
                try
                {
                    // Проверяем, что выбранный файл действительно является картинкой (защита от подмены на .txt)
                    using (var checkImg = Image.FromFile(selectedImagePath)) { }

                    // Приклеиваем артикул из textBox1 к имени файла: получится "100001_photo.jpg"
                    fileNameInDb = $"{article}_{Path.GetFileName(selectedImagePath)}";

                    // Получаем путь в общей папке C:\ProgramData\MotoSalon\photo
                    string destPath = PhotoStorage.GetFullPath(fileNameInDb);

                    // Освобождаем старую картинку из памяти
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                        pictureBox1.Image = null;
                    }

                    // Копируем только если исходный и целевой пути не совпадают один в один
                    if (!string.Equals(Path.GetFullPath(selectedImagePath), Path.GetFullPath(destPath), StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(selectedImagePath, destPath, true);
                    }

                    // Безопасно загружаем новую картинку на экран (или default.jpg при сбое)
                    pictureBox1.Image = PhotoStorage.LoadImageSafe(fileNameInDb);
                }
                catch (OutOfMemoryException)
                {
                    ModernMessageBox.Show("Выбранный файл повреждён или не является изображением!", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Не удалось обновить картинку на диске: {ex.Message}", "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ResetToNewProductMode();
            }


            // 3. Запрос на добавление в БД
            string query = @"INSERT INTO kp.product (ProductArticle, ProductModelID, ProductSupplierID, ProductCost, ProductSQ, ProductDescription, ProductImage, ProductVP) 
                     VALUES (@Article, 
                             (SELECT ModelID FROM kp.model WHERE ModelName = @Model LIMIT 1), 
                             (SELECT SupplierID FROM kp.supplier WHERE SupplierName = @Supplier LIMIT 1), 
                             @Price, @Count, @Desc, @Img, 0)";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Article", article);
                    cmd.Parameters.AddWithValue("@Model", model);
                    cmd.Parameters.AddWithValue("@Supplier", supplier);
                    cmd.Parameters.AddWithValue("@Price", decimal.TryParse(textBox8.Text, out decimal p) ? p : 0);
                    cmd.Parameters.AddWithValue("@Count", int.TryParse(textBox7.Text, out int c) ? c : 0);
                    cmd.Parameters.AddWithValue("@Desc", textBox10.Text);
                    cmd.Parameters.AddWithValue("@Img", fileNameInDb);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        ModernMessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        selectedImagePath = ""; // Очищаем временный путь
                        FillDataGrid(GetProductByCategoryQuery(off)); // Обновляем таблицу на форме
                    }
                    catch (Exception ex)
                    {
                        ModernMessageBox.Show($"Ошибка БД: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ResetToNewProductMode()
        {
            dataGridView1.ClearSelection();
            selectedImagePath = string.Empty;

            // 1. Сначала очищаем самый нижний зависимый список (Модели) и отключаем его
            comboBox4.DataSource = null;
            comboBox4.Items.Clear();
            comboBox4.SelectedIndex = -1;

            // 2. Затем очищаем средний список (Марки)
            comboBox3.DataSource = null;
            comboBox3.Items.Clear();
            comboBox3.SelectedIndex = -1;

            // 3. В конце сбрасываем верхние независимые списки (Категория и Поставщик)
            comboBox2.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;

            // 4. Очищаем числовые и текстовые поля
            textBox7.Clear();
            textBox8.Clear();
            textBox10.Clear();

            // 5. Возвращаем картинку по умолчанию (default.jpg)
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
            pictureBox1.Image = PhotoStorage.LoadImageSafe("default.jpg");

            // 6. Генерируем следующий свободный артикул
            GenerateNextArticle();

            button1.Enabled = true;  // "Добавить" активна
            button2.Enabled = false; // "Изменить" выключена
            button3.Enabled = false; // "Удалить" выключена
        }


        private void GenerateNextArticle()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr)) // Твоя строка подключения
                {
                    conn.Open();
                    string query = "SELECT COALESCE(MAX(ProductArticle), 100000) + 1 FROM product;";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        textBox1.Text = result?.ToString() ?? "100001";
                        textBox1.ReadOnly = true; // Защищаем от случайного ручного изменения
                    }
                }
            }
            catch
            {
                textBox1.ReadOnly = false;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                ModernMessageBox.Show("Выберите строку в таблице для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Получаем Артикул из выбранной строки таблицы
            string currentArticle = dataGridView1.CurrentRow.Cells["Артикул"].Value.ToString();

            string category = comboBox2.Text;
            string mark = comboBox3.Text;
            string model = comboBox4.Text;
            string supplier = comboBox5.Text;
            string count = textBox7.Text.Trim();
            string price = textBox8.Text.Trim();
            string d = textBox10.Text.Trim();
            string article = textBox1.Text.Trim();

            // 1. Проверяем, что ни одно текстовое поле или выпадающий список не пустые и не состоят из одних пробелов
            if (string.IsNullOrWhiteSpace(article) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(mark) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(supplier) ||
                string.IsNullOrWhiteSpace(count) ||
                string.IsNullOrWhiteSpace(price) ||
                string.IsNullOrWhiteSpace(d))
            {
                ModernMessageBox.Show("Заполните все поля перед сохранением!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Дополнительная защита: проверяем, что количество и цена — это корректные числа (а не буквы)
            if (!int.TryParse(count, out int parsedCount) || parsedCount < 0)
            {
                ModernMessageBox.Show("Укажите корректное целое количество товара (0 или больше)!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Проверяем дубликаты (исключая текущий редактируемый артикул)
            if (IsProductDuplicate(mark, model, supplier, currentArticle))
            {
                ModernMessageBox.Show("Невозможно сохранить изменения! Другой товар уже имеет такую комбинацию Марки, Модели и Поставщика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Определяем имя файла картинки
            // Если пользователь загрузил новую картинку — берем её, иначе оставляем ту, что была в строке таблицы
            string fileNameInDb = dataGridView1.CurrentRow.Cells["Имя_файла"].Value?.ToString() ?? "default.jpg";

            if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
            {
                try
                {
                    // Проверяем, что выбранный файл действительно является картинкой (защита от подмены на .txt)
                    using (var checkImg = Image.FromFile(selectedImagePath)) { }

                    // Приклеиваем артикул товара к имени файла: получится "100001_photo.jpg"
                    
                    fileNameInDb = $"{article}_{Path.GetFileName(selectedImagePath)}";

                    // Берем путь в общей системной папке C:\ProgramData\MotoSalon\photo
                    string destPath = PhotoStorage.GetFullPath(fileNameInDb);

                    // Освобождаем старую картинку из памяти
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                        pictureBox1.Image = null;
                    }

                    // Копируем только если исходный и целевой пути не совпадают один в один
                    if (!string.Equals(Path.GetFullPath(selectedImagePath), Path.GetFullPath(destPath), StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(selectedImagePath, destPath, true);
                    }

                    // Безопасно отображаем новую картинку на экране через PhotoStorage
                    pictureBox1.Image = PhotoStorage.LoadImageSafe(fileNameInDb);
                }
                catch (OutOfMemoryException)
                {
                    ModernMessageBox.Show("Выбранный файл повреждён или не является изображением!", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Не удалось сохранить картинку: {ex.Message}", "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            // 3. Запрос UPDATE по Артикулу
            string query = @"UPDATE kp.product SET 
                     ProductCost = @Price, 
                     ProductSQ = @Count, 
                     ProductDescription = @Desc, 
                     ProductImage = @Img 
                     WHERE ProductArticle = @Article";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Price", decimal.TryParse(textBox8.Text, out decimal p) ? p : 0);
                    cmd.Parameters.AddWithValue("@Count", int.TryParse(textBox7.Text, out int c) ? c : 0);
                    cmd.Parameters.AddWithValue("@Desc", textBox10.Text);
                    cmd.Parameters.AddWithValue("@Img", fileNameInDb);
                    cmd.Parameters.AddWithValue("@Article", currentArticle);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        ModernMessageBox.Show("Данные товара успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        selectedImagePath = "";
                        FillDataGrid(GetProductByCategoryQuery(off)); // Перерисовываем таблицу
                    }
                    catch (Exception ex)
                    {
                        ModernMessageBox.Show($"Ошибка обновления в БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            ResetToNewProductMode();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                ModernMessageBox.Show("Выберите строку для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = ModernMessageBox.Show("Вы уверены, что хотите окончательно удалить этот товар?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Достаем артикул из выбранной строки
                string currentArticle = dataGridView1.CurrentRow.Cells["Артикул"].Value.ToString();

                string query = "DELETE FROM kp.product WHERE ProductArticle = @Article";

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Article", currentArticle);

                        try
                        {
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            ModernMessageBox.Show("Товар успешно удален из базы данных.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            FillDataGrid(GetProductByCategoryQuery(off)); // Обновляем грид
                        }
                        catch (Exception ex)
                        {
                            ModernMessageBox.Show($"Ошибка при удалении, товар связан с заказами", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }

            ResetToNewProductMode();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMarksByCategory();
            
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadModelsByMarkAndCategory();

        }

        private void LoadCategories()
        {
            comboBox2.Items.Clear();
            string query = "SELECT CategoryCarName FROM kp.categorycar ORDER BY CategoryCarName ASC;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                try
                {
                    conn.Open();
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            comboBox2.Items.Add(rdr["CategoryCarName"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadMarksByCategory()
        {
            comboBox3.Items.Clear();
            comboBox3.Text = "";
            comboBox4.Items.Clear();
            comboBox4.Text = "";

            if (string.IsNullOrWhiteSpace(comboBox2.Text)) return;

            string query = @"
        SELECT DISTINCT mk.MarkName 
        FROM kp.mark mk
        JOIN kp.mark_category mc ON mk.MarkID = mc.MarkID
        JOIN kp.categorycar c ON mc.CategoryID = c.CategoryCarID
        WHERE c.CategoryCarName = @CatName
        ORDER BY mk.MarkName ASC;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CatName", comboBox2.Text);
                try
                {
                    conn.Open();
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            comboBox3.Items.Add(rdr["MarkName"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка загрузки марок: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadModelsByMarkAndCategory()
        {
            comboBox4.Items.Clear();
            comboBox4.Text = "";

            if (string.IsNullOrWhiteSpace(comboBox2.Text) || string.IsNullOrWhiteSpace(comboBox3.Text)) return;

            string query = @"
        SELECT m.ModelName 
        FROM kp.model m
        JOIN kp.mark_category mc ON m.MarkCategoryID = mc.MarkCategoryID
        JOIN kp.mark mk ON mc.MarkID = mk.MarkID
        JOIN kp.categorycar c ON mc.CategoryID = c.CategoryCarID
        WHERE c.CategoryCarName = @CatName AND mk.MarkName = @MarkName
        ORDER BY m.ModelName ASC;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CatName", comboBox2.Text);
                cmd.Parameters.AddWithValue("@MarkName", comboBox3.Text);
                try
                {
                    conn.Open();
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            comboBox4.Items.Add(rdr["ModelName"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка загрузки моделей: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadSuppliers()
        {
            comboBox5.Items.Clear();
            string query = "SELECT SupplierName FROM kp.supplier ORDER BY SupplierName ASC;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                try
                {
                    conn.Open();
                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            comboBox5.Items.Add(rdr["SupplierName"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Задаем фильтр только для графических форматов
                ofd.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                ofd.Title = "Выберите изображение товара";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    FileInfo fileInfo = new FileInfo(ofd.FileName);
                    long maxSizeBytes = 5 * 1024 * 1024; // 5 МБ

                    if (fileInfo.Length > maxSizeBytes)
                    {
                        ModernMessageBox.Show(
                            "Размер изображения не должен превышать 5 МБ!",
                            "Слишком большой файл",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    // Сохраняем полный путь к выбранному файлу в глобальную переменную
                    selectedImagePath = ofd.FileName;

                    // Освобождаем старую память из pictureBox, если там уже что-то было
                    pictureBox1.Image?.Dispose();

                    try
                    {
                        // Безопасно загружаем картинку в pictureBox через поток (без блокировки файла!)
                        using (var stream = new FileStream(selectedImagePath, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox1.Image = Image.FromStream(stream);
                        }
                    }
                    catch (Exception ex)
                    {
                        ModernMessageBox.Show($"Не удалось отобразить картинку: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox1.SelectionStart;
            string originalText = textBox1.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^0-9]", "");
            if (originalText != cleanedText)
            {
                textBox1.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox1.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox8.SelectionStart;
            string originalText = textBox8.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^0-9]", "");
            if (originalText != cleanedText)
            {
                textBox8.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox8.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            int currentPosition = textBox7.SelectionStart;
            string originalText = textBox7.Text;
            string cleanedText = System.Text.RegularExpressions.Regex.Replace(originalText, @"[^0-9]", "");
            if (originalText != cleanedText)
            {
                textBox7.Text = cleanedText;
                int diff = originalText.Length - cleanedText.Length;
                textBox7.SelectionStart = Math.Max(0, currentPosition - diff);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_Enter(object sender, EventArgs e)
        {
            
        }

        private void comboBox3_DropDown(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null || string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                // 1. Показываем предупреждение пользователю
                ModernMessageBox.Show("Пожалуйста, сначала выберите категорию!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // 2. Сбрасываем фокус с комбобокса марок, чтобы пустой список автоматически закрылся (спрятался)
                this.BeginInvoke(new Action(() => {
                    comboBox2.Focus(); // Переводим фокус обратно на выбор категории
                }));
            }
        }

        private void comboBox4_DropDown(object sender, EventArgs e)
        {
            if (comboBox3.SelectedItem == null || string.IsNullOrWhiteSpace(comboBox3.Text))
            {
                // 1. Показываем предупреждение пользователю
                ModernMessageBox.Show("Пожалуйста, сначала выберите марку!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // 2. Сбрасываем фокус с комбобокса марок, чтобы пустой список автоматически закрылся (спрятался)
                this.BeginInvoke(new Action(() => {
                    comboBox3.Focus(); // Переводим фокус обратно на выбор категории
                }));
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                ModernMessageBox.Show("Выберите строку в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentArticle = dataGridView1.CurrentRow.Cells["Артикул"].Value.ToString();
            string defaultFileName = "default.jpg";
            string defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo", defaultFileName);

            // 1. Очищаем текущий PictureBox и отображаем default.jpg на форме
            try
            {
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                if (File.Exists(defaultPath))
                {
                    using (var stream = new FileStream(defaultPath, FileMode.Open, FileAccess.Read))
                    {
                        pictureBox1.Image = Image.FromStream(stream);
                    }
                }
                else
                {
                    ModernMessageBox.Show($"Файл {defaultFileName} не найден в папке photo!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Сбрасываем выбранный ранее файл, чтобы кнопка "Редактировать" потом не перезаписала дефолтный
                selectedImagePath = "";
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show($"Ошибка при загрузке картинки на экран: {ex.Message}");
            }

            // 2. Сразу обновляем имя картинки в базе данных для текущего артикула
            string query = "UPDATE kp.product SET ProductImage = @Img WHERE ProductArticle = @Article";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Img", defaultFileName);
                cmd.Parameters.AddWithValue("@Article", currentArticle);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Обновляем таблицу, чтобы в колонке "Имя_файла" сразу отобразилось default.jpg
                    FillDataGrid(GetProductByCategoryQuery(off));
                    ModernMessageBox.Show("Установлено изображение по умолчанию!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка обновления в БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void ProductFormManager_KeyPress(object sender, KeyPressEventArgs e)
        {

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

                // 1. Компактная расстановка верхних фильтров
                button6.Width = 195;
                button6.Left = panelToolbar.Width - button6.Width - 12;

                comboBox1.Width = 260;
                comboBox1.Left = button6.Left - comboBox1.Width - 12;
                label4.Left = comboBox1.Left - 2;

                textBox6.Left = 12;
                textBox6.Width = comboBox1.Left - textBox6.Left - 14;

                // 2. Компактные поля "Кол-во" и "Цена" в средней карточке
                textBox7.Width = 82;
                label7.Left = 104;
                textBox8.Left = 104;
                textBox8.Width = panelDescCard.ClientSize.Width - textBox8.Left - 12;

                // 3. Делим правую карточку "Изображение и действия" ровно пополам
                int halfW = (panelMediaActionCard.ClientSize.Width - 36) / 2;
                pictureBox1.Left = 12;
                pictureBox1.Width = halfW;
                button5.Left = 12;
                button5.Width = halfW;
                button9.Left = 12;
                button9.Width = halfW;

                int rightColX = 12 + halfW + 12;
                button1.Left = rightColX;
                button1.Width = halfW;
                button2.Left = rightColX;
                button2.Width = halfW;
                button3.Left = rightColX;
                button3.Width = halfW;
            }


            this.StartPosition = FormStartPosition.Manual;
            this.Location = workArea.Location;
            this.Size = workArea.Size;

            // Если экран по высоте небольшой (например, проектор 1024x768) — включаем полосу прокрутки формы
            if (workArea.Height <= 820)
            {
                this.AutoScroll = true;

                // 1. Фиксируем комфортную высоту таблицы, чтобы она не сплющивалась
                dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                dataGridView1.Height = 300;

                // 2. Выстраиваем счётчик записей, пагинацию и нижние карточки строго под таблицей
                int nextY = dataGridView1.Bottom + 10;

                label8.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                label8.Top = nextY + 6;

                button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                button7.Top = nextY;

                button8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                button8.Top = nextY;

                tableBottomCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                tableBottomCards.Top = button7.Bottom + 12;

                // 3. Задаём область прокрутки с небольшим отступом снизу
                this.AutoScrollMinSize = new Size(0, tableBottomCards.Bottom + 16);
            }

            // Адаптация ширины блоков под узкий экран 1024 px
            if (workArea.Width <= 1150)
            {
                int scrollbarOffset = this.AutoScroll ? 24 : 0; // Учитываем ширину вертикального скроллбара
                int contentWidth = this.ClientSize.Width - 24 - scrollbarOffset;

                panelToolbar.Left = 12;
                panelToolbar.Width = contentWidth;

                dataGridView1.Left = 12;
                dataGridView1.Width = contentWidth;

                tableBottomCards.Left = 12;
                tableBottomCards.Width = contentWidth;
                label8.Left = 12;

                button8.Left = 12 + contentWidth - button8.Width;
                button7.Left = button8.Left - button7.Width - 8;

                // Верхние фильтры
                button6.Width = 190;
                button6.Left = panelToolbar.Width - button6.Width - 12;

                comboBox1.Width = 240;
                comboBox1.Left = button6.Left - comboBox1.Width - 10;
                label4.Left = comboBox1.Left - 2;

                textBox6.Left = 12;
                textBox6.Width = comboBox1.Left - textBox6.Left - 12;

                // Поля "Кол-во" и "Цена" в средней карточке
                textBox7.Width = 80;
                label7.Left = 102;
                textBox8.Left = 102;
                textBox8.Width = panelDescCard.ClientSize.Width - textBox8.Left - 12;

                // Делим правую карточку "Изображение и действия" пополам
                int halfW = (panelMediaActionCard.ClientSize.Width - 36) / 2;
                pictureBox1.Left = 12;
                pictureBox1.Width = halfW;
                button5.Left = 12;
                button5.Width = halfW;
                button9.Left = 12;
                button9.Width = halfW;

                int rightColX = 12 + halfW + 12;
                button1.Left = rightColX;
                button1.Width = halfW;
                button2.Left = rightColX;
                button2.Width = halfW;
                button3.Left = rightColX;
                button3.Width = halfW;
            }
        }
    }
}
