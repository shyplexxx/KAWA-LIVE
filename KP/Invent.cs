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
    public partial class Invent : Form
    {
        public Invent()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();

            AdminForm mainForm = new AdminForm();
            mainForm.ShowDialog();

            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            StatusForm mainForm = new StatusForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Hide();
            CountryForm mainForm = new CountryForm();
            mainForm.ShowDialog();
            this.Show();
            

            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            MarkForm mainForm = new MarkForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CategoryForm mainForm = new CategoryForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            SupllierForm mainForm = new SupllierForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            ModelForm mainForm = new ModelForm();
            mainForm.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            MarkCategoryForm mainForm = new MarkCategoryForm();
            mainForm.ShowDialog();
            this.Show();
        }
    }
}
