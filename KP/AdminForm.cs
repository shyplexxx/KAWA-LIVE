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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            if (workArea.Width <= 1100)
                pnlRightWrapper.Padding = new Padding(20, 24, 24, 24);

            this.Width = Math.Min(1200, workArea.Width - 20);
            this.Height = Math.Min(622, workArea.Height - 20);
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );

            label1.Text = SessionManager.GetTruncatedFullName(SessionManager.CurrentUserFullName);
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(label1, SessionManager.CurrentUserFullName);
            int num = Convert.ToInt32(SessionManager.Urole);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();

            Invent mainForm = new Invent();
            mainForm.ShowDialog();

            this.Close();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();

            SpecialForm mainForm = new SpecialForm();
            mainForm.ShowDialog();

            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var askReceipt = ModernMessageBox.Show(
                                $"Сессия текщего пользователя будет закрыта, выйти?",
                                "Уведомления",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);
            if (askReceipt == DialogResult.Yes)
            {
                BackupHelper.CreateAutoBackup("Admin"); // или "Manager" / "Seller"


                this.Hide();

                Form1 mainForm = new Form1();
                mainForm.ShowDialog();

                this.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ClientForm mainForm = new ClientForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Worker mainForm = new Worker();
            mainForm.ShowDialog();
            this.Show();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            BackupHelper.CreateAutoBackup("Admin"); // или "Manager" / "Seller"

        }

        private void pnlRightWrapper_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
