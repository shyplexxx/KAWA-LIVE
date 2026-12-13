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
    public partial class ManagerForm : Form
    {
        public ManagerForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductFormManager mainForm = new ProductFormManager();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChekAllOrderM mainForm = new ChekAllOrderM();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var askReceipt = ModernMessageBox.Show(
                                $"Сессия текущего пользователя будет закрыта, выйти?",
                                "Уведомления",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);
            if (askReceipt == DialogResult.Yes)
            {
                BackupHelper.CreateAutoBackup("Manager"); // или "Manager" / "Seller"
                this.Close();
            }
                
        }

        private void ManagerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();

            Form1 mainForm = new Form1();
            mainForm.ShowDialog();

            this.Close();
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {

            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            if (workArea.Width <= 1100)
                pnlRightWrapper.Padding = new Padding(20, 24, 24, 24);

            this.Width = Math.Min(1200, workArea.Width - 20);
            this.Height = Math.Min(611, workArea.Height - 20);
            this.Location = new Point(
                workArea.Left + (workArea.Width - this.Width) / 2,
                workArea.Top + (workArea.Height - this.Height) / 2
            );

            labelRoleInfo.Text = SessionManager.GetTruncatedFullName(SessionManager.CurrentUserFullName);
            System.Windows.Forms.ToolTip tip = new System.Windows.Forms.ToolTip();
            tip.SetToolTip(labelRoleInfo, SessionManager.CurrentUserFullName);
            int num = Convert.ToInt32(SessionManager.Urole);
        }

        private void pnlRightWrapper_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
