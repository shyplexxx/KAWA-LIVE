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
    public partial class NewOrder : Form
    {
        public NewOrder()
        {
            InitializeComponent();
        }
        private BindingList<BasketItem> basketList = new BindingList<BasketItem>();
        private int selectedClientId = -1;
        private int currentEmployeeId = SessionManager.CurrentUserId;

        private void NewOrder_Load(object sender, EventArgs e)
        {
            dis();

            

            labelSeller.Text = $"Продавец: {SessionManager.GetShortFullName(SessionManager.CurrentUserFullName)}";
            labelSeller.Left = button8.Left - labelSeller.Width - 16;
            ToolTip tip = new ToolTip();
            tip.SetToolTip(labelSeller, SessionManager.CurrentUserFullName);
            cmbDiscount.SelectedIndex = (DateTime.Now.DayOfWeek == DayOfWeek.Friday) ? 2 : 0;

            dataGridView1.DataSource = basketList;

            // Красиво переименовываем шапки колонок, которые C# сгенерирует сам из класса
            dataGridView1.Columns["Article"].HeaderText = "Артикул";
            dataGridView1.Columns["Brand"].HeaderText = "Марка";
            dataGridView1.Columns["Model"].HeaderText = "Наименование товара";
            dataGridView1.Columns["Price"].HeaderText = "Цена за шт.";
            dataGridView1.Columns["Count"].HeaderText = "Количество";
            dataGridView1.Columns["TotalItemPrice"].HeaderText = "Всего";

            LoadAssortment();
            UpdateTotalPrice();// Твой метод загрузки правой таблицы
        }

        private void LoadAssortment()
        {
            string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";

            // Запрос с правильным именем промежуточной таблицы mark_category
            string query = @"
        SELECT 
            p.ProductArticle AS `Артикул`, 
            m.MarkName AS `Марка`, 
            md.ModelName AS `Модель`, 
            p.ProductCost AS `Цена`,
            p.ProductSQ AS `Количество на складе`
        FROM product p
        JOIN model md ON p.ProductModelID = md.ModelID
        JOIN mark_category mc ON md.MarkCategoryID = mc.MarkCategoryID
        JOIN mark m ON mc.MarkID = m.MarkID;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView2.DataSource = dt;
                    dataGridView2.CellPainting -= dataGridView2_CellPainting;
                    dataGridView2.CellPainting += dataGridView2_CellPainting;

                }
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show("Ошибка загрузки ассортимента: " + ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                ModernMessageBox.Show("Сначала выберите клиента через кнопку 'Выбрать клиента'!");
                return;
            }

            if (basketList == null || basketList.Count == 0)
            {
                ModernMessageBox.Show("Корзина пуста!");
                return;
            }

            string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};database={Settings.Default.db}";
            int discountPercent = GetCurrentDiscountPercent();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Вставляем заказ в таблицу 'order' вместе с процентом скидки OrderDiscount
                            string orderQuery = "INSERT INTO `order` (OrderCleintID, OrderEmployeeID, OrderDate, OrderStatusID, OrderDiscount) " +
                                                "VALUES (@clientId, @employeeId, @date, @statusId, @discount); SELECT LAST_INSERT_ID();";

                            int newOrderId = 0;

                            using (MySqlCommand cmd = new MySqlCommand(orderQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@clientId", selectedClientId);
                                cmd.Parameters.AddWithValue("@employeeId", currentEmployeeId);
                                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                                cmd.Parameters.AddWithValue("@statusId", 1);
                                cmd.Parameters.AddWithValue("@discount", discountPercent);

                                newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Добавляем все позиции из Корзины с учетом примененной скидки
                            string productQuery = "INSERT INTO orderproduct (OrderProductArticle, OrderID, OrderProductCount, OrderProductFullPrice) " +
                                                  "VALUES (@article, @orderId, @count, @fullPrice);";

                            string updateStockQuery = "UPDATE product SET ProductSQ = ProductSQ - @count WHERE ProductArticle = @article;";

                            foreach (var item in basketList)
                            {
                                // Считаем итоговую стоимость позиции с учетом скидки
                                decimal discountedItemTotal = Math.Round(item.TotalItemPrice * (100m - discountPercent) / 100m, 2);

                                using (MySqlCommand pCmd = new MySqlCommand(productQuery, conn, transaction))
                                {
                                    pCmd.Parameters.AddWithValue("@article", item.Article);
                                    pCmd.Parameters.AddWithValue("@orderId", newOrderId);
                                    pCmd.Parameters.AddWithValue("@count", item.Count);
                                    pCmd.Parameters.AddWithValue("@fullPrice", discountedItemTotal);

                                    pCmd.ExecuteNonQuery();
                                }

                                using (MySqlCommand uCmd = new MySqlCommand(updateStockQuery, conn, transaction))
                                {
                                    uCmd.Parameters.AddWithValue("@count", item.Count);
                                    uCmd.Parameters.AddWithValue("@article", item.Article);

                                    uCmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            // 3. Предлагаем сформировать документы
                            var askReceipt = ModernMessageBox.Show(
                                $"Заказ №{newOrderId} успешно оформлен! Сформировать товарный чек в Word?",
                                "Оформление заказа",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            var askContract = ModernMessageBox.Show(
                                $"Сформировать договор купли-продажи по заказу №{newOrderId}?",
                                "Договор купли-продажи",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (askReceipt == DialogResult.Yes)
                            {
                                using (var sfd = new SaveFileDialog())
                                {
                                    sfd.Filter = "Документ Word (*.docx)|*.docx";
                                    sfd.FileName = $"Чек_Заказ_{newOrderId}_{DateTime.Now:yyyy-MM-dd}.docx";

                                    if (sfd.ShowDialog() == DialogResult.OK)
                                    {
                                        var receiptGen = new OrderReceiptGenerator(connStr);
                                        receiptGen.GenerateAndOpenReceipt(newOrderId, sfd.FileName);
                                    }
                                }
                            }

                            if (askContract == DialogResult.Yes)
                            {
                                using (var sfd = new SaveFileDialog())
                                {
                                    sfd.Filter = "Документ Word (*.docx)|*.docx";
                                    sfd.FileName = $"Договор_КП_Заказ_{newOrderId}_{DateTime.Now:yyyy-MM-dd}.docx";

                                    if (sfd.ShowDialog() == DialogResult.OK)
                                    {
                                        var contractGen = new SalesContractGenerator(connStr);
                                        contractGen.GenerateAndOpenContract(newOrderId, sfd.FileName);
                                    }
                                }
                            }

                            // 4. Сбрасываем форму под следующий заказ
                            basketList.Clear();
                            numericUpDown1.Value = 0;
                            cmbDiscount.SelectedIndex = (DateTime.Now.DayOfWeek == DayOfWeek.Friday) ? 2 : 0;
                            UpdateTotalPrice();
                            LoadAssortment();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show("Ошибка при формировании заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmbDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }


        private void UpdateTotalPrice()
        {
            decimal rawTotal = basketList.Sum(item => item.TotalItemPrice);
            int discountPercent = GetCurrentDiscountPercent();

            decimal discountAmount = Math.Round(rawTotal * discountPercent / 100m, 2);
            decimal finalTotal = rawTotal - discountAmount;

            if (discountPercent > 0 && rawTotal > 0)
            {
                labelTotalPrice.Text = $"{finalTotal:N2} руб. (-{discountPercent}%)";
                labelTotalPrice.ForeColor = Color.FromArgb(4, 120, 87); // Изумрудный акцент при активной скидке
            }
            else
            {
                labelTotalPrice.Text = $"{finalTotal:N2} руб.";
                labelTotalPrice.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow != null)
            {
                // Извлекаем объект C#, который привязан к этой строке таблицы
                BasketItem itemToRemove = (BasketItem)dataGridView1.CurrentRow.DataBoundItem;

                if (itemToRemove != null)
                {
                    basketList.Remove(itemToRemove);
                    UpdateTotalPrice();
                }
            }
        }

        private int GetCurrentDiscountPercent()
        {
            switch (cmbDiscount.SelectedIndex)
            {
                case 1: return 5;
                case 2: return 10;
                case 3: return 15;
                default: return 0;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                ModernMessageBox.Show("Выберите товар в ассортименте!");
                return;
            }

            if (numericUpDown1.Value <= 0)
            {
                ModernMessageBox.Show("Укажите количество товара!");
                return;
            }

            // 1. Берем данные из правой таблицы (Ассортимент) по точным именам колонок SQL-запроса
            string article = dataGridView2.CurrentRow.Cells["Артикул"].Value.ToString();
            string brand = dataGridView2.CurrentRow.Cells["Марка"].Value.ToString();
            string model = dataGridView2.CurrentRow.Cells["Модель"].Value.ToString();
            decimal price = Convert.ToDecimal(dataGridView2.CurrentRow.Cells["Цена"].Value);
            int stockCount = Convert.ToInt32(dataGridView2.CurrentRow.Cells["Количество на складе"].Value);
            int inputCount = (int)numericUpDown1.Value;

            // 2. Ищем товар в нашей корзине в памяти
            BasketItem existingItem = basketList.FirstOrDefault(item => item.Article == article);

            int totalBasketCount = inputCount;
            if (existingItem != null)
            {
                totalBasketCount += existingItem.Count;
            }

            // 3. Жесткая проверка складского остатка
            if (totalBasketCount > stockCount)
            {
                ModernMessageBox.Show($"Недостаточно товара на складе!\nДоступно: {stockCount} шт.\nВ корзине уже: {(existingItem != null ? existingItem.Count : 0)} шт.\nВы пытаетесь добавить еще: {inputCount} шт.",
                    "Ошибка остатка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Добавляем или обновляем объект в списке
            if (existingItem != null)
            {
                existingItem.Count = totalBasketCount;
                basketList.ResetBindings(); // Заставляем таблицу обновить отображение измененной строки
            }
            else
            {
                // Создаем новый чистый объект и кидаем в список
                basketList.Add(new BasketItem
                {
                    Article = article,
                    Brand = brand,
                    Model = model,
                    Price = price,
                    Count = inputCount
                });
            }

            // 5. Считаем общую сумму по списку
            UpdateTotalPrice();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            ClientForm clientsForm = new ClientForm(true);

            // 2. Открываем её как модальное окно и ждем, пока пользователь нажмет кнопку «Выбрать»
            if (clientsForm.ShowDialog() == DialogResult.OK)
            {
                // 3. Вытаскиваем данные из свойств, которые мы только что создали в Шаге 1
                this.selectedClientId = clientsForm.SelectedClientIdOut;

                // Отображаем данные на форме заказа (замени label на имена своих компонентов)
               // labelClientIdValue.Text = clientsForm.SelectedClientIdOut.ToString();
                labelClientFIOValue.Text = clientsForm.SelectedClientFIO;
                labelClientPhoneValue.Text = clientsForm.SelectedClientPhone;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
              

        }

        private void dataGridView2_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Укажи здесь точное имя столбца с количеством товара из твоего запроса
            if (dataGridView2.Columns[e.ColumnIndex].Name == "Количество на складе" && e.Value != null)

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

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int article = Convert.ToInt32(dataGridView2.Rows[e.RowIndex].Cells["Артикул"].Value);
            int discountPercent = GetCurrentDiscountPercent();


            // Создаем полупрозрачную вуаль поверх текущего окна оформления заказа
            using (Form backdrop = new Form())
            {
                backdrop.StartPosition = FormStartPosition.Manual;
                backdrop.FormBorderStyle = FormBorderStyle.None;
                backdrop.Opacity = 0.52; // Степень затемнения (52%)
                backdrop.BackColor = Color.FromArgb(15, 23, 42); // Наш фирменный #0F172A
                backdrop.Size = this.Size;
                backdrop.Location = this.Location;
                backdrop.ShowInTaskbar = false;
                backdrop.Show(this);

                using (Form3 detailsForm = new Form3(article, discountPercent))
                {
                    if (detailsForm.ShowDialog(backdrop) == DialogResult.OK && detailsForm.SelectedCount > 0)
                    {
                        numericUpDown1.Value = detailsForm.SelectedCount; // Твой NumericUpDown
                        button2.PerformClick(); // Твоя кнопка "+ Добавить в корзину"
                    }
                }
            }
        }
        

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = workArea.Location;
            this.Size = workArea.Size;

            // Если экран узкий (проектор 1024x768) — компактно подстраиваем отступы в нижней панели
            if (workArea.Width <= 1150)
            {
                panelOrderInfo.Left = 12;
                panelOrderInfo.Width = this.ClientSize.Width - 24;

                tableMainArea.Left = 12;
                tableMainArea.Width = this.ClientSize.Width - 24;

                panelBottomBar.Left = 12;
                panelBottomBar.Width = this.ClientSize.Width - 24;

                // Компактная расстановка в нижней панели для ширины 1000 px
                labelDiscount.Left = 10;
                cmbDiscount.Left = 68;
                cmbDiscount.Width = 155;

                label7.Left = 232;
                labelTotalPrice.Left = 368;

                button3.Width = 185;
                button3.Left = panelBottomBar.Width - button3.Width - 10;

                button7.Width = 135;
                button7.Left = button3.Left - button7.Width - 8;
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

public class BasketItem
{
    public string Article { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public decimal Price { get; set; }
    public int Count { get; set; }
    public decimal TotalItemPrice => Price * Count; // Авто-расчет стоимости позиции
}
