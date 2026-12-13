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
    public partial class Kassir : Form
    {
        public Kassir()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChekAllOrder mainForm = new ChekAllOrder();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ClientForm mainForm = new ClientForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductForm mainForm = new ProductForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            NewOrder mainForm = new NewOrder();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //this.Hide();

            //Form1 mainForm = new Form1();
            //mainForm.ShowDialog();

            var askReceipt = ModernMessageBox.Show(
                                $"Сессия текщего пользователя будет закрыта, выйти?",
                                "Уведомления",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);
            if (askReceipt == DialogResult.Yes)
            {
                BackupHelper.CreateAutoBackup("Kassir"); // или "Manager" / "Seller"
                this.Close();
            }
                
        }

        private void Kassir_Load(object sender, EventArgs e)
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            if (workArea.Width <= 1100 || workArea.Height <= 768)
                pnlRightWrapper.Padding = new Padding(20, 20, 24, 20);

            this.Width = Math.Min(1200, workArea.Width - 20);
            this.Height = Math.Min(687, workArea.Height - 20);
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );


            labelRoleInfo.Text = SessionManager.GetTruncatedFullName(SessionManager.CurrentUserFullName);
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(labelRoleInfo, SessionManager.CurrentUserFullName);
            int num = Convert.ToInt32(SessionManager.Urole);
        }

        private void Kassir_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();

            Form1 mainForm = new Form1();
            mainForm.ShowDialog();

            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
