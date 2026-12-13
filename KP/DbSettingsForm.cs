using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using KP.Properties;
using System.Configuration;

namespace KP
{
    public partial class DbSettingsForm : Form
    {
        public DbSettingsForm()
        {
            InitializeComponent();
        }

        private void DbSettingsForm_Load(object sender, EventArgs e)
        {
            InactivityManager.Instance.LoadTimeoutFromConfig();
            numTimeout.Value = Math.Max(numTimeout.Minimum, Math.Min(numTimeout.Maximum, InactivityManager.Instance.TimeoutSeconds));

            txtHost.Text = Settings.Default.host;
            txtUser.Text = Settings.Default.user;
            txtPass.Text = Settings.Default.pass;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user))
            {
                ModernMessageBox.Show("Укажите адрес хоста и имя пользователя СУБД!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TryConnect(host, user, pass, out string err))
            {
                ModernMessageBox.ShowSuccess("Подключение к серверу СУБД успешно установлено!", "Проверка связи");
            }
            else
            {
                ModernMessageBox.Show($"Не удалось подключиться к серверу:\n{err}", "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private bool TryConnect(string host, string user, string pass, out string error)
        {
            try
            {
                string connStr = $"server={host};user={user};password={pass};charset=utf8mb4;";
                using (var con = new MySqlConnection(connStr))
                {
                    con.Open();
                    error = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user))
            {
                ModernMessageBox.Show("Заполните адрес хоста и логин учётной записи!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryConnect(host, user, pass, out string err))
            {
                DialogResult ask = ModernMessageBox.Show(
                    $"Подключение с указанными данными не удалось:\n{err}\n\nВсё равно сохранить эти настройки?",
                    "Предупреждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (ask != DialogResult.Yes) return;
            }

            Settings.Default.host = host;
            Settings.Default.user = user;
            Settings.Default.pass = pass;
            Settings.Default.Save();

            int newTimeout = (int)numTimeout.Value;
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (config.AppSettings.Settings["InactivityTimeoutSeconds"] != null)
                config.AppSettings.Settings["InactivityTimeoutSeconds"].Value = newTimeout.ToString();
            else
                config.AppSettings.Settings.Add("InactivityTimeoutSeconds", newTimeout.ToString());
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");

            InactivityManager.Instance.TimeoutSeconds = newTimeout;


            ModernMessageBox.ShowSuccess("Настройки подключения к СУБД успешно сохранены!", "Сохранено");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public static bool CanConnectToServer(out string errorMessage)
        {
            try
            {
                string connStr = $"server={Settings.Default.host};user={Settings.Default.user};password={Settings.Default.pass};charset=utf8mb4;";
                using (var con = new MySqlConnection(connStr))
                {
                    con.Open();
                    errorMessage = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

    }
}
