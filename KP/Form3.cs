using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace KP // Укажи пространство имён твоего проекта
{
    public partial class Form3 : Form
    {
        private readonly int _article;
        private readonly int _sale;
        string host = Properties.Settings.Default.host;
        string user = Properties.Settings.Default.user;
        string password = Properties.Settings.Default.pass;

        string db = Properties.Settings.Default.db;

        string ConnectionString = $"server={Properties.Settings.Default.host};user={Properties.Settings.Default.user};password={Properties.Settings.Default.pass};database={Properties.Settings.Default.db};";

        // Свойство, чтобы форма оформления заказа (NewOrder) могла забрать выбранное количество
        public int SelectedCount { get; private set; } = 0;

        public Form3(int article, int sale)
        {
            InitializeComponent();
            dis();


            _article = article;
            _sale = sale;

            // Привязываем кнопки закрытия и добавления
            btnCloseTop.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnAddToCart.Click += BtnAddToCart_Click;

            // Рисуем тонкую внешнюю рамку вокруг безрамочной формы
            this.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(203, 213, 225), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };

            LoadProductData();
        }

        private void LoadProductData()
        {
            string query = @"
                SELECT 
                    p.ProductArticle,
                    p.ProductCost,
                    p.ProductVP,
                    p.ProductSQ,
                    p.ProductImage,
                    p.ProductDescription,
                    md.ModelName,
                    m.MarkName,
                    s.SupplierName
                FROM product p
                JOIN model md ON p.ProductModelID = md.ModelID
                JOIN mark_category mc ON md.MarkCategoryID = mc.MarkCategoryID
                JOIN mark m ON mc.MarkID = m.MarkID
                LEFT JOIN supplier s ON p.ProductSupplierID = s.SupplierID
                WHERE p.ProductArticle = @art;";

            try
            {
                using (var conn = new MySqlConnection(ConnectionString)) // Замени на твой способ получения строки подключения
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@art", _article);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ModernMessageBox.Show("Товар не найден в базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.Close();
                                return;
                            }

                            string mark = reader["MarkName"]?.ToString() ?? "";
                            string model = reader["ModelName"]?.ToString() ?? "";
                            lblHeaderTitle.Text = $"{mark} {model}".Trim();
                            lblArticleBadge.Text = $"Артикул: {reader["ProductArticle"]}";

                            decimal cost = Convert.ToDecimal(reader["ProductCost"]);
                            lblPrice.Text = $"{cost:N2} руб.";

                            int stock = Convert.ToInt32(reader["ProductSQ"]);
                            UpdateStockBadge(stock);

                            string vp = reader["ProductVP"]?.ToString() ?? "Не указан";
                            string supplier = reader["SupplierName"]?.ToString() ?? "Не указан";
                            lblCategory.Text = $"Поставщик: {supplier}";

                            string desc = reader["ProductDescription"]?.ToString();
                            txtDescription.Text = string.IsNullOrWhiteSpace(desc) ? "Описание товара отсутствует." : desc;

                            string imageName = reader["ProductImage"]?.ToString();
                            LoadProductImage(imageName);
                        }
                    }
                }

                label1.Text = Convert.ToString(_sale) + " %";
                if (label1.Text == "0 %")
                {
                    label1.Text = Convert.ToString(_sale) + " %";
                }
                else if (label1.Text == "5 %")
                {
                    label1.Text = "-" + Convert.ToString(_sale) + " %";
                    label1.BackColor = Color.FromArgb(236, 253, 245); // Мягкий зеленый
                    label1.ForeColor = Color.FromArgb(4, 120, 87);
                }
                else if (label1.Text == "10 %")
                {
                    label1.Text = "-" + Convert.ToString(_sale) + " %";
                    label1.BackColor = Color.FromArgb(236, 253, 245); // Мягкий зеленый
                    label1.ForeColor = Color.FromArgb(4, 120, 87);
                }
                else if (label1.Text == "15 %")
                {
                    label1.Text = "-" + Convert.ToString(_sale) + " %";
                    label1.BackColor = Color.FromArgb(236, 253, 245); // Мягкий зеленый
                    label1.ForeColor = Color.FromArgb(4, 120, 87);
                }
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show($"Ошибка загрузки карточки товара:\n{ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UpdateStockBadge(int stock)
        {
            if (stock > 2)
            {
                lblStock.Text = $"● В наличии на складе: {stock} шт.";
                lblStock.BackColor = Color.FromArgb(236, 253, 245); // Мягкий зеленый
                lblStock.ForeColor = Color.FromArgb(4, 120, 87);
                numCount.Maximum = stock;
                numCount.Enabled = true;
                btnAddToCart.Enabled = true;
            }
            else if (stock > 0)
            {
                lblStock.Text = $"● Осталось мало: {stock} шт.";
                lblStock.BackColor = Color.FromArgb(254, 249, 195); // Мягкий желтый
                lblStock.ForeColor = Color.FromArgb(161, 98, 7);
                numCount.Maximum = stock;
                numCount.Enabled = true;
                btnAddToCart.Enabled = true;
            }
            else
            {
                lblStock.Text = "● Нет в наличии (0 шт.)";
                lblStock.BackColor = Color.FromArgb(254, 242, 242); // Мягкий красный
                lblStock.ForeColor = Color.FromArgb(185, 28, 28);
                numCount.Minimum = 0;
                numCount.Value = 0;
                numCount.Enabled = false;
                btnAddToCart.Enabled = false;
                btnAddToCart.BackColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void LoadProductImage(string fileName)
        {
            if (pbPhoto.Image != null)
            {
                pbPhoto.Image.Dispose();
                pbPhoto.Image = null;
            }

            Image img = PhotoStorage.LoadImageSafe(fileName);

            if (img != null)
            {
                pbPhoto.Image = img;
                pbPhoto.Visible = true;
                lblNoPhoto.Visible = false;
            }
            else
            {
                pbPhoto.Visible = false;
                lblNoPhoto.Visible = true;
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            SelectedCount = (int)numCount.Value;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void dis()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            if (workArea.Width <= 1150)
            {
                this.Width = Math.Min(960, workArea.Width - 40);
                this.Height = Math.Min(560, workArea.Height - 40);
                pnlMain.Padding = new Padding(16, 16, 16, 16);

                lblQtyCaption.Left = 16;
                numCount.Left = 246;
                numCount.Width = 74;

                btnAddToCart.Width = 225;
                btnAddToCart.Left = pnlFooter.ClientSize.Width - btnAddToCart.Width - 16;

                btnCancel.Width = 120;
                btnCancel.Left = btnAddToCart.Left - btnCancel.Width - 10;
            }

            if (this.Owner != null)
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(
                    this.Owner.Left + (this.Owner.Width - this.Width) / 2,
                    this.Owner.Top + (this.Owner.Height - this.Height) / 2
                );
            }
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlInfoCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlFooter_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
