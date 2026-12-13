using DocumentFormat.OpenXml.Office.Word;
using KP.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;


namespace KP
{
    public partial class Form1 : Form
    {

        private int failedAttempts = 0;
        private string currentCaptchaText = "";
        private int blockTimeRemaining = 0;


        private string GetConnectionString()
        {
            string server = Settings.Default.host;
            string user = Settings.Default.user;
            string pwd = Settings.Default.pass; ;
            string db = Settings.Default.db;

            return $"server={server};user={user};password={pwd};database={db}";
        }
        
        private void DS()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;

            // На узком проекторе (1024x768) делаем поля компактнее, а на большом экране оставляем воздух
            if (workArea.Width <= 1100 || workArea.Height <= 768)
                pnlRightWrapper.Padding = new Padding(38, 22, 38, 22);
            else
                pnlRightWrapper.Padding = new Padding(76, 44, 72, 44);

            this.Width = Math.Min(1200, workArea.Width - 20);
            this.Height = Math.Min(690, workArea.Height - 20);

            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );
        }

        public Form1()
        {
            InitializeComponent();
            InactivityManager.OnUserInactive += HandleSystemLockByInactivity;

            dis();





            pictureBoxCaptcha.Visible = false;
            this.pictureBoxCaptcha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBoxCaptcha.Click += new System.EventHandler(this.pictureBoxCaptcha_Click);
            this.label4.Text = "Введите код с картинки (нажмите на картинку для смены):";
            textBoxCaptcha.Visible = false;
            label4.Visible = false;


            loginBlockTimer.Interval = 1000;
            loginBlockTimer.Tick += LoginBlockTimer_Tick;
        }

        private void pictureBoxCaptcha_Click(object sender, EventArgs e)
        {
            if (blockTimeRemaining > 0) return;
            SwitchCaptchaVariant();
        }

        private class UserAccountItem
        {
            public string FullName { get; set; }
            public string Login { get; set; }
            public override string ToString() => FullName;
        }

        private void LoadUsersIntoComboBox()
        {
            

            var items = new System.Collections.Generic.List<UserAccountItem>();

            string defLogin = ConfigurationManager.AppSettings["DefaultAdminLogin"] ?? "admin";
            string defFio = ConfigurationManager.AppSettings["DefaultAdminFIO"] ?? "Администратор системы (по умолчанию)";

            items.Add(new UserAccountItem
            {
                FullName = defFio,
                Login = defLogin
            });

            try
            {
                using (MySqlConnection conn = new MySqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "SELECT EmployeeFIO, EmployeeLogin FROM employee ORDER BY EmployeeFIO ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new UserAccountItem
                            {
                                FullName = reader["EmployeeFIO"]?.ToString() ?? "",
                                Login = reader["EmployeeLogin"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }
            catch
            {
                // Если БД недоступна или пуста — список не падает
            }

            comboBoxLogin.DataSource = null;
            comboBoxLogin.DisplayMember = "FullName";
            comboBoxLogin.ValueMember = "Login";
            comboBoxLogin.DataSource = items;

            if (comboBoxLogin.Items.Count > 0)
                comboBoxLogin.SelectedIndex = 0;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (blockTimeRemaining > 0) return;

            string login = comboBoxLogin.SelectedValue?.ToString() ?? string.Empty;
            string password = textBoxPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ModernMessageBox.Show("Выберите учётную запись и введите пароль! ", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (failedAttempts > 0)
            {
                if (textBoxCaptcha.Text != currentCaptchaText)
                {
                    ModernMessageBox.Show("Неверный код CAPTCHA!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    BlockFormAfterFailedAttempt();
                    return;
                }
            }

            if (TryAuthenticate(login, password))
            {
                if(SessionManager.Urole == "1")
                {
                    failedAttempts = 0;
                    InactivityManager.Instance.Start();
                    this.Hide();

                    using (AdminForm mainForm = new AdminForm())
                    {
                        mainForm.ShowDialog();
                    }

                    InactivityManager.Instance.Stop();
                    ResetForm();
                    this.Show();
                }

                if(SessionManager.Urole == "2")
                {
                    failedAttempts = 0;
                    InactivityManager.Instance.Start();
                    this.Hide();

                    using (AdminForm mainForm = new AdminForm())
                    {
                        mainForm.ShowDialog();
                    }

                    InactivityManager.Instance.Stop();
                    ResetForm();
                    this.Show();
                }

                if (SessionManager.Urole == "3")
                {
                    failedAttempts = 0;
                    InactivityManager.Instance.Start();
                    this.Hide();

                    using (AdminForm mainForm = new AdminForm())
                    {
                        mainForm.ShowDialog();
                    }

                    InactivityManager.Instance.Stop();
                    ResetForm();
                    this.Show();
                }


            }
            else
            {
                failedAttempts++;
                ModernMessageBox.Show(
                    "Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные",
                    "Ошибка авторизации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ShowCaptcha();

                if (failedAttempts > 1)
                {
                    BlockFormAfterFailedAttempt();
                }
            }

        }

        private bool EnsureServerConnection()
        {
            while (!BackupHelper.CanConnectToServer(out string serverError))
            {
                DialogResult res = ModernMessageBox.Show(
                    $"Сбой подключения к серверу СУБД ({Settings.Default.host}):\n{serverError}\n\nОткрыть форму настройки строки подключения?",
                    "Ошибка подключения к СУБД",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error
                );

                if (res == DialogResult.Yes)
                {
                    using (var settingsForm = new DbSettingsForm())
                    {
                        settingsForm.ShowDialog(this);
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            LoadUsersIntoComboBox();


            DS();

            if (!EnsureServerConnection())
            {
                Application.Exit();
                return;
            }

            await EnsureDatabaseExistsAsync();




        }

        private async System.Threading.Tasks.Task EnsureDatabaseExistsAsync()
        {
            if (BackupHelper.DatabaseExists()) return;

            DialogResult ask = ModernMessageBox.Show(
                $"База данных «{Settings.Default.db}» отсутствует на сервере.\nСоздать и заполнить базу данных из резервного SQL-скрипта?",
                "База данных не найдена",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (ask != DialogResult.Yes) return;

            string dumpToImport = BackupHelper.GetDefaultDumpPath();

            // Если эталонный дамп не найден автоматически — предлагаем выбрать файл через OpenFileDialog
            if (string.IsNullOrEmpty(dumpToImport))
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Title = "Выберите SQL-скрипт для создания базы данных";
                    ofd.Filter = "SQL скрипты (*.sql)|*.sql";
                    ofd.InitialDirectory = BackupHelper.GetBackupFolder();
                    ofd.CheckFileExists = true;
                    if (ofd.ShowDialog(this) != DialogResult.OK) return;
                    dumpToImport = ofd.FileName;
                }
            }

            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    BackupHelper.ImportDatabaseFromFile(dumpToImport);
                });

                this.Cursor = Cursors.Default;
                this.Enabled = true;

                ModernMessageBox.ShowSuccess("База данных успешно создана и заполнена!", "Готово");
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                this.Enabled = true;
                ModernMessageBox.Show($"Ошибка при создании базы данных:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }






        private bool TryAuthenticate(string login, string password)
        {
            string defLogin = ConfigurationManager.AppSettings["DefaultAdminLogin"] ?? "admin";
            string defPass = ConfigurationManager.AppSettings["DefaultAdminPassword"] ?? "admin";
            string defFio = ConfigurationManager.AppSettings["DefaultAdminFIO"] ?? "Администратор системы";

            if (string.Equals(login, defLogin, StringComparison.OrdinalIgnoreCase) && password == defPass)
            {
                while (!BackupHelper.CanConnectToServer(out string err) || !BackupHelper.DatabaseExists())
                {
                    ModernMessageBox.Show(
                        $"Ошибка подключения к СУБД или база данных не найдена!\n{err}\n\nНажмите ОК, чтобы перейти к настройке строки подключения.",
                        "Требуется настройка БД",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    using (var settingsForm = new DbSettingsForm())
                    {
                        // Если пользователь закрыл окно настроек крестиком или нажал «Отмена» — отменяем вход
                        if (settingsForm.ShowDialog(this) != DialogResult.OK)
                        {
                            return false;
                        }
                    }
                }

                SessionManager.CurrentUserFullName = defFio;
                SessionManager.Urole = "1"; // Права администратора (открывает AdminForm)
                SessionManager.CurrentUserId = 0; // Не хранится в БД
                SessionManager.IsGuest = false;
                return true;
            }


            using (MySqlConnection conn = new MySqlConnection(GetConnectionString()))
            {
                try
                {
                    conn.Open();
                    int empId = 0;
                    string fullName = string.Empty;
                    string dbPass = string.Empty;
                    string role = string.Empty;

                    string query = "SELECT EmployeeID, EmployeeFIO AS FullName, EmployeePassword, EmployeeRoleID AS rolee " +
                                   "FROM employee WHERE EmployeeLogin = @login LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                empId = Convert.ToInt32(reader["EmployeeID"]);
                                fullName = reader["FullName"]?.ToString() ?? "";
                                dbPass = reader["EmployeePassword"]?.ToString() ?? "";
                                role = reader["rolee"]?.ToString() ?? "";
                            }
                        }
                    }

                    if (PasswordHasher.VerifyPassword(password, dbPass, out bool needsRehash))
                    {
                        // Если пароль лежал в базе в открытом виде — сразу переводим его в SHA-256
                        if (needsRehash)
                        {
                            string newHash = PasswordHasher.HashPassword(password);
                            string updateQuery = "UPDATE employee SET EmployeePassword = @newHash WHERE EmployeeID = @id;";

                            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@newHash", newHash);
                                updateCmd.Parameters.AddWithValue("@id", empId);
                                updateCmd.ExecuteNonQuery();
                            }
                        }

                        SessionManager.CurrentUserFullName = fullName;
                        SessionManager.Urole = role;
                        SessionManager.CurrentUserId = empId;
                        SessionManager.IsGuest = false;

                        return true;
                    }
                }
                catch (Exception ex)
                {
                    ModernMessageBox.Show($"Ошибка соединения с базой данных: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return false;
        }


        private int currentCaptchaVariantIndex = 0;
        private void ShowCaptcha()
        {
            currentCaptchaText = CaptchaHelper.GenerateText();
            CaptchaVariant variant = (CaptchaVariant)(currentCaptchaVariantIndex % CaptchaHelper.VariantsCount);

            if (pictureBoxCaptcha.Image != null)
            {
                pictureBoxCaptcha.Image.Dispose();
            }

            pictureBoxCaptcha.Image = CaptchaHelper.GenerateImage(
                currentCaptchaText,
                pictureBoxCaptcha.Width,
                pictureBoxCaptcha.Height,
                variant
            );

            pictureBoxCaptcha.Visible = true;
            textBoxCaptcha.Visible = true;
            textBoxCaptcha.Text = "";
            label4.Visible = true;
        }
        private void SwitchCaptchaVariant()
        {
            currentCaptchaVariantIndex = (currentCaptchaVariantIndex + 1) % CaptchaHelper.VariantsCount;
            ShowCaptcha();
        }


        private void BlockFormAfterFailedAttempt()
        {
            blockTimeRemaining = 10;
            btnLogin.Enabled = false;
            comboBoxLogin.Enabled = false;
            textBoxPassword.Enabled = false;
            textBoxCaptcha.Enabled = false;
            btnLogin.Text = $"Подождите ({blockTimeRemaining} сек.)";
            loginBlockTimer.Start();
            ModernMessageBox.Show("Система временно заблокирована на 10 секунд из-за неверной попытки входа с CAPTCHA.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void LoginBlockTimer_Tick(object sender, EventArgs e)
        {
            blockTimeRemaining--;
            if (blockTimeRemaining > 0)
            {
                btnLogin.Text = $"Подождите ({blockTimeRemaining} сек.)";
            }
            else
            {
                loginBlockTimer.Stop();
                btnLogin.Text = "Войти в систему";
                btnLogin.Enabled = true;
                comboBoxLogin.Enabled = true;
                textBoxPassword.Enabled = true;
                textBoxCaptcha.Enabled = true;
                SwitchCaptchaVariant();
            }
        }


        private void ResetForm()
        {
            failedAttempts = 0;
            blockTimeRemaining = 0;
            loginBlockTimer.Stop();
            btnLogin.Text = "Войти в систему";
            btnLogin.Enabled = true;
            textBoxPassword.Clear();
            textBoxCaptcha.Clear();
            pictureBoxCaptcha.Visible = false;
            textBoxCaptcha.Visible = false;
            label4.Visible = false;
            LoadUsersIntoComboBox();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var askReceipt = ModernMessageBox.Show(
                                $"Вы действительно хотите выйти?",
                                "Уведомления",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);
            if (askReceipt == DialogResult.Yes)
            {
                Environment.Exit(0);
            }


                
        }

        private bool _isPasswordVisible = false;

        private void label5_Click(object sender, EventArgs e)
        {

            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                textBoxPassword.UseSystemPasswordChar = false;
                textBoxPassword.PasswordChar = '\0';
                label5.Text = "Скрыть пароль";

            }
            else
            {
                textBoxPassword.UseSystemPasswordChar = true;
                label5.Text = "Показать пароль";
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlRightWrapper_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlRightWrapper_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pnlRightWrapper_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            new DbSettingsForm().ShowDialog(this);
        }

        public void dis()
        {
            // 1. Возвращаем button2 родной светлый стиль (как было изначально)
            this.button2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.FlatAppearance.BorderSize = 1;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.button2.Font = this.btnLogin.Font;

            // 2. Фиксируем строго одинаковую высоту 52 px для обеих кнопок, чтобы последняя строка таблицы не растягивала button2
            this.tlpForm.RowStyles[11] = new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F);
            this.tlpForm.RowStyles[12] = new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F);

            this.btnLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogin.Height = 52;
            this.btnLogin.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);

            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.Height = 52;
            this.button2.Margin = new System.Windows.Forms.Padding(6, 14, 0, 0);



            // 1. Крупный заголовок (18pt) остаётся на 0, так как у него самый широкий встроенный отступ шрифта
            this.label1.Margin = new System.Windows.Forms.Padding(0);

            // 2. Подзаголовок и все подписи (9.5–9.75pt) сдвигаем на 2 px вправо под букву «В» заголовка
            this.labelSubtitle.Margin = new System.Windows.Forms.Padding(2, 3, 0, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 4, 0, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);

            // 3. Поля ввода, капчу и кнопки сдвигаем на 6 px вправо, чтобы левая рамка совпала с текстом
            this.comboBoxLogin.Margin = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.tlpCaptcha.Margin = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.button2.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
        }

        private void HandleSystemLockByInactivity()
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.Invoke(new Action(HandleSystemLockByInactivity));
                return;
            }

            // Закрываем все дочерние формы и диалоги, кроме самой Form1
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form frm = Application.OpenForms[i];
                if (frm != null && frm != this && !frm.IsDisposed)
                {
                    frm.Close();
                }
            }

            if (this.IsDisposed) return;

            SessionManager.CurrentUserId = 0;
            SessionManager.CurrentUserFullName = string.Empty;
            SessionManager.Urole = string.Empty;

            ResetForm();
            this.Show();
            this.Activate();

            ModernMessageBox.Show(
                $"Сеанс работы заблокирован из-за отсутствия активности более {InactivityManager.Instance.TimeoutSeconds} сек.\nДля продолжения работы выполните повторную авторизацию.",
                "Блокировка системы",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }


    }
}
