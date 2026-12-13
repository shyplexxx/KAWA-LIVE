namespace KP
{
    partial class ManagerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManagerForm));
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.tlpLeft = new System.Windows.Forms.TableLayoutPanel();
            this.labelBrandTitle = new System.Windows.Forms.Label();
            this.labelBrandSub = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.button5 = new System.Windows.Forms.Button();
            this.pnlRightWrapper = new System.Windows.Forms.Panel();
            this.tlpRight = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.panelRoleBadge = new System.Windows.Forms.Panel();
            this.labelRoleInfo = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.tlpMain.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.tlpLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.pnlRightWrapper.SuspendLayout();
            this.tlpRight.SuspendLayout();
            this.panelRoleBadge.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.25F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.75F));
            this.tlpMain.Controls.Add(this.panelSidebar, 0, 0);
            this.tlpMain.Controls.Add(this.pnlRightWrapper, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1200, 611);
            this.tlpMain.TabIndex = 0;
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelSidebar.Controls.Add(this.tlpLeft);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Padding = new System.Windows.Forms.Padding(28, 30, 28, 42);
            this.panelSidebar.Size = new System.Drawing.Size(387, 611);
            this.panelSidebar.TabIndex = 51;
            // 
            // tlpLeft
            // 
            this.tlpLeft.ColumnCount = 1;
            this.tlpLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.Controls.Add(this.labelBrandTitle, 0, 0);
            this.tlpLeft.Controls.Add(this.labelBrandSub, 0, 1);
            this.tlpLeft.Controls.Add(this.pictureBoxLogo, 0, 2);
            this.tlpLeft.Controls.Add(this.button5, 0, 3);
            this.tlpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeft.Location = new System.Drawing.Point(28, 30);
            this.tlpLeft.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLeft.Name = "tlpLeft";
            this.tlpLeft.RowCount = 4;
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpLeft.Size = new System.Drawing.Size(331, 539);
            this.tlpLeft.TabIndex = 0;
            // 
            // labelBrandTitle
            // 
            this.labelBrandTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBrandTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBrandTitle.ForeColor = System.Drawing.Color.White;
            this.labelBrandTitle.Location = new System.Drawing.Point(4, 0);
            this.labelBrandTitle.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.labelBrandTitle.Name = "labelBrandTitle";
            this.labelBrandTitle.Size = new System.Drawing.Size(327, 34);
            this.labelBrandTitle.TabIndex = 0;
            this.labelBrandTitle.Text = "KAWA-LIVE";
            this.labelBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelBrandSub
            // 
            this.labelBrandSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.labelBrandSub.Location = new System.Drawing.Point(5, 34);
            this.labelBrandSub.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.labelBrandSub.Name = "labelBrandSub";
            this.labelBrandSub.Size = new System.Drawing.Size(326, 26);
            this.labelBrandSub.TabIndex = 1;
            this.labelBrandSub.Text = "Панель управления менеджера • v2026";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxLogo.Image = global::KP.Properties.Resources._1000mv_verynew_blue_2seat;
            this.pictureBoxLogo.Location = new System.Drawing.Point(0, 80);
            this.pictureBoxLogo.Margin = new System.Windows.Forms.Padding(0, 20, 0, 20);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(331, 385);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 2;
            this.pictureBoxLogo.TabStop = false;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.button5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button5.ForeColor = System.Drawing.Color.White;
            this.button5.Location = new System.Drawing.Point(8, 485);
            this.button5.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(315, 54);
            this.button5.TabIndex = 48;
            this.button5.Text = "Выйти из учетной записи";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // pnlRightWrapper
            // 
            this.pnlRightWrapper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlRightWrapper.Controls.Add(this.tlpRight);
            this.pnlRightWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightWrapper.Location = new System.Drawing.Point(387, 0);
            this.pnlRightWrapper.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRightWrapper.Name = "pnlRightWrapper";
            this.pnlRightWrapper.Padding = new System.Windows.Forms.Padding(32, 38, 52, 42);
            this.pnlRightWrapper.Size = new System.Drawing.Size(813, 611);
            this.pnlRightWrapper.TabIndex = 1;
            this.pnlRightWrapper.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRightWrapper_Paint);
            // 
            // tlpRight
            // 
            this.tlpRight.ColumnCount = 1;
            this.tlpRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRight.Controls.Add(this.label1, 0, 0);
            this.tlpRight.Controls.Add(this.labelSubtitle, 0, 1);
            this.tlpRight.Controls.Add(this.panelRoleBadge, 0, 2);
            this.tlpRight.Controls.Add(this.button1, 0, 4);
            this.tlpRight.Controls.Add(this.button6, 0, 5);
            this.tlpRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRight.Location = new System.Drawing.Point(32, 38);
            this.tlpRight.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRight.Name = "tlpRight";
            this.tlpRight.RowCount = 7;
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 91F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tlpRight.Size = new System.Drawing.Size(729, 531);
            this.tlpRight.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(729, 42);
            this.label1.TabIndex = 46;
            this.label1.Text = "Меню Менеджера";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelSubtitle.Location = new System.Drawing.Point(4, 42);
            this.labelSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(725, 36);
            this.labelSubtitle.TabIndex = 52;
            this.labelSubtitle.Text = "Выберите раздел для работы с каталогом";
            // 
            // panelRoleBadge
            // 
            this.panelRoleBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelRoleBadge.Controls.Add(this.labelRoleInfo);
            this.panelRoleBadge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRoleBadge.Location = new System.Drawing.Point(4, 78);
            this.panelRoleBadge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.panelRoleBadge.Name = "panelRoleBadge";
            this.panelRoleBadge.Size = new System.Drawing.Size(721, 42);
            this.panelRoleBadge.TabIndex = 53;
            // 
            // labelRoleInfo
            // 
            this.labelRoleInfo.AutoSize = true;
            this.labelRoleInfo.BackColor = System.Drawing.Color.Transparent;
            this.labelRoleInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRoleInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelRoleInfo.Location = new System.Drawing.Point(16, 10);
            this.labelRoleInfo.Name = "labelRoleInfo";
            this.labelRoleInfo.Size = new System.Drawing.Size(276, 21);
            this.labelRoleInfo.TabIndex = 0;
            this.labelRoleInfo.Text = "Активная роль: Менеджер продаж";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.button1.Location = new System.Drawing.Point(4, 161);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 21);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.button1.Size = new System.Drawing.Size(721, 91);
            this.button1.TabIndex = 47;
            this.button1.Text = "Товары   →";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.White;
            this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.button6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.button6.Location = new System.Drawing.Point(4, 273);
            this.button6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.button6.Name = "button6";
            this.button6.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.button6.Size = new System.Drawing.Size(721, 91);
            this.button6.TabIndex = 50;
            this.button6.Text = "Учет заказов   →";
            this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // ManagerForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1200, 611);
            this.ControlBox = false;
            this.Controls.Add(this.tlpMain);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню менеджера";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ManagerForm_FormClosing);
            this.Load += new System.EventHandler(this.ManagerForm_Load);
            this.tlpMain.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.tlpLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.pnlRightWrapper.ResumeLayout(false);
            this.tlpRight.ResumeLayout(false);
            this.panelRoleBadge.ResumeLayout(false);
            this.panelRoleBadge.PerformLayout();
            this.ResumeLayout(false);

        }




        #endregion
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpLeft;
        private System.Windows.Forms.Panel pnlRightWrapper;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label labelBrandTitle;
        private System.Windows.Forms.Label labelBrandSub;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Panel panelRoleBadge;
        private System.Windows.Forms.Label labelRoleInfo;
    }
}