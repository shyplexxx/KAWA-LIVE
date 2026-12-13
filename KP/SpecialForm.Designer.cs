namespace KP
{
    partial class SpecialForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SpecialForm));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.labelBreadcrumb = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tableTopCards = new System.Windows.Forms.TableLayoutPanel();
            this.panelImportCard = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.cmbImportTable = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.labelImportTitle = new System.Windows.Forms.Label();
            this.panelExportCard = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.cmbExportTable = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.labelExportTitle = new System.Windows.Forms.Label();
            this.panelBackupCard = new System.Windows.Forms.Panel();
            this.tableBackupButtons = new System.Windows.Forms.TableLayoutPanel();
            this.button3 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.labelBackupDesc = new System.Windows.Forms.Label();
            this.labelBackupTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.tableTopCards.SuspendLayout();
            this.panelImportCard.SuspendLayout();
            this.panelExportCard.SuspendLayout();
            this.panelBackupCard.SuspendLayout();
            this.tableBackupButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelHeader.Controls.Add(this.button4);
            this.panelHeader.Controls.Add(this.labelBreadcrumb);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1160, 88);
            this.panelHeader.TabIndex = 74;
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(973, 22);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(157, 44);
            this.button4.TabIndex = 68;
            this.button4.Text = "←  В меню";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // labelBreadcrumb
            // 
            this.labelBreadcrumb.AutoSize = true;
            this.labelBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.labelBreadcrumb.Location = new System.Drawing.Point(32, 54);
            this.labelBreadcrumb.Name = "labelBreadcrumb";
            this.labelBreadcrumb.Size = new System.Drawing.Size(305, 20);
            this.labelBreadcrumb.TabIndex = 75;
            this.labelBreadcrumb.Text = "Администрирование  /  Обслуживание БД";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(30, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 37);
            this.label1.TabIndex = 64;
            this.label1.Text = "Спецвозможности";
            // 
            // tableTopCards
            // 
            this.tableTopCards.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableTopCards.ColumnCount = 2;
            this.tableTopCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableTopCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableTopCards.Controls.Add(this.panelImportCard, 0, 0);
            this.tableTopCards.Controls.Add(this.panelExportCard, 1, 0);
            this.tableTopCards.Location = new System.Drawing.Point(30, 110);
            this.tableTopCards.Margin = new System.Windows.Forms.Padding(0);
            this.tableTopCards.Name = "tableTopCards";
            this.tableTopCards.RowCount = 1;
            this.tableTopCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableTopCards.Size = new System.Drawing.Size(1100, 260);
            this.tableTopCards.TabIndex = 76;
            // 
            // panelImportCard
            // 
            this.panelImportCard.BackColor = System.Drawing.Color.White;
            this.panelImportCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelImportCard.Controls.Add(this.button1);
            this.panelImportCard.Controls.Add(this.cmbImportTable);
            this.panelImportCard.Controls.Add(this.label2);
            this.panelImportCard.Controls.Add(this.labelImportTitle);
            this.panelImportCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImportCard.Location = new System.Drawing.Point(0, 0);
            this.panelImportCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelImportCard.Name = "panelImportCard";
            this.panelImportCard.Size = new System.Drawing.Size(538, 260);
            this.panelImportCard.TabIndex = 76;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(24, 176);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(488, 56);
            this.button1.TabIndex = 65;
            this.button1.Text = "Импорт";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbImportTable
            // 
            this.cmbImportTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbImportTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cmbImportTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImportTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbImportTable.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbImportTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cmbImportTable.FormattingEnabled = true;
            this.cmbImportTable.Location = new System.Drawing.Point(24, 98);
            this.cmbImportTable.Name = "cmbImportTable";
            this.cmbImportTable.Size = new System.Drawing.Size(488, 31);
            this.cmbImportTable.TabIndex = 71;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(22, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 20);
            this.label2.TabIndex = 70;
            this.label2.Text = "Выберите таблицу для импорта:";
            // 
            // labelImportTitle
            // 
            this.labelImportTitle.AutoSize = true;
            this.labelImportTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelImportTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.labelImportTitle.Location = new System.Drawing.Point(22, 22);
            this.labelImportTitle.Name = "labelImportTitle";
            this.labelImportTitle.Size = new System.Drawing.Size(205, 25);
            this.labelImportTitle.TabIndex = 0;
            this.labelImportTitle.Text = "Импорт данных (CSV)";
            // 
            // panelExportCard
            // 
            this.panelExportCard.BackColor = System.Drawing.Color.White;
            this.panelExportCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelExportCard.Controls.Add(this.button2);
            this.panelExportCard.Controls.Add(this.cmbExportTable);
            this.panelExportCard.Controls.Add(this.label3);
            this.panelExportCard.Controls.Add(this.labelExportTitle);
            this.panelExportCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExportCard.Location = new System.Drawing.Point(562, 0);
            this.panelExportCard.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelExportCard.Name = "panelExportCard";
            this.panelExportCard.Size = new System.Drawing.Size(538, 260);
            this.panelExportCard.TabIndex = 77;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.button2.Location = new System.Drawing.Point(24, 176);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(488, 56);
            this.button2.TabIndex = 66;
            this.button2.Text = "Экспорт";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // cmbExportTable
            // 
            this.cmbExportTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbExportTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cmbExportTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExportTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbExportTable.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbExportTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cmbExportTable.FormattingEnabled = true;
            this.cmbExportTable.Location = new System.Drawing.Point(24, 98);
            this.cmbExportTable.Name = "cmbExportTable";
            this.cmbExportTable.Size = new System.Drawing.Size(488, 31);
            this.cmbExportTable.TabIndex = 73;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(22, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(239, 20);
            this.label3.TabIndex = 72;
            this.label3.Text = "Выберите таблицу для экспорта:";
            // 
            // labelExportTitle
            // 
            this.labelExportTitle.AutoSize = true;
            this.labelExportTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelExportTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.labelExportTitle.Location = new System.Drawing.Point(22, 22);
            this.labelExportTitle.Name = "labelExportTitle";
            this.labelExportTitle.Size = new System.Drawing.Size(207, 25);
            this.labelExportTitle.TabIndex = 0;
            this.labelExportTitle.Text = "Экспорт данных (CSV)";
            // 
            // panelBackupCard
            // 
            this.panelBackupCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBackupCard.BackColor = System.Drawing.Color.White;
            this.panelBackupCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBackupCard.Controls.Add(this.tableBackupButtons);
            this.panelBackupCard.Controls.Add(this.labelBackupDesc);
            this.panelBackupCard.Controls.Add(this.labelBackupTitle);
            this.panelBackupCard.Location = new System.Drawing.Point(30, 390);
            this.panelBackupCard.Name = "panelBackupCard";
            this.panelBackupCard.Size = new System.Drawing.Size(1100, 190);
            this.panelBackupCard.TabIndex = 78;
            // 
            // tableBackupButtons
            // 
            this.tableBackupButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableBackupButtons.ColumnCount = 2;
            this.tableBackupButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBackupButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableBackupButtons.Controls.Add(this.button3, 0, 0);
            this.tableBackupButtons.Controls.Add(this.button5, 1, 0);
            this.tableBackupButtons.Location = new System.Drawing.Point(24, 102);
            this.tableBackupButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tableBackupButtons.Name = "tableBackupButtons";
            this.tableBackupButtons.RowCount = 1;
            this.tableBackupButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableBackupButtons.Size = new System.Drawing.Size(1050, 58);
            this.tableBackupButtons.TabIndex = 2;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(0, 0);
            this.button3.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(513, 58);
            this.button3.TabIndex = 67;
            this.button3.Text = "Резервная копия";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(235)))));
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(211)))), ((int)(((byte)(77)))));
            this.button5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.button5.Location = new System.Drawing.Point(537, 0);
            this.button5.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(513, 58);
            this.button5.TabIndex = 69;
            this.button5.Text = "Восстановление БД";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // labelBackupDesc
            // 
            this.labelBackupDesc.AutoSize = true;
            this.labelBackupDesc.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBackupDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelBackupDesc.Location = new System.Drawing.Point(22, 54);
            this.labelBackupDesc.Name = "labelBackupDesc";
            this.labelBackupDesc.Size = new System.Drawing.Size(578, 21);
            this.labelBackupDesc.TabIndex = 1;
            this.labelBackupDesc.Text = "Создание полной резервной копии базы данных или откат состояния из файла";
            // 
            // labelBackupTitle
            // 
            this.labelBackupTitle.AutoSize = true;
            this.labelBackupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBackupTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.labelBackupTitle.Location = new System.Drawing.Point(22, 20);
            this.labelBackupTitle.Name = "labelBackupTitle";
            this.labelBackupTitle.Size = new System.Drawing.Size(393, 25);
            this.labelBackupTitle.TabIndex = 0;
            this.labelBackupTitle.Text = "Резервное копирование и восстановление";
            // 
            // SpecialForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1160, 610);
            this.ControlBox = false;
            this.Controls.Add(this.panelBackupCard);
            this.Controls.Add(this.tableTopCards);
            this.Controls.Add(this.panelHeader);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SpecialForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спецвозможности";
            this.Load += new System.EventHandler(this.SpecialForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tableTopCards.ResumeLayout(false);
            this.panelImportCard.ResumeLayout(false);
            this.panelImportCard.PerformLayout();
            this.panelExportCard.ResumeLayout(false);
            this.panelExportCard.PerformLayout();
            this.panelBackupCard.ResumeLayout(false);
            this.panelBackupCard.PerformLayout();
            this.tableBackupButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }



        #endregion

        private System.Windows.Forms.TableLayoutPanel tableTopCards;
        private System.Windows.Forms.TableLayoutPanel tableBackupButtons;
        private System.Windows.Forms.ComboBox cmbExportTable;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbImportTable;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelBreadcrumb;
        private System.Windows.Forms.Panel panelImportCard;
        private System.Windows.Forms.Label labelImportTitle;
        private System.Windows.Forms.Panel panelExportCard;
        private System.Windows.Forms.Label labelExportTitle;
        private System.Windows.Forms.Panel panelBackupCard;
        private System.Windows.Forms.Label labelBackupTitle;
        private System.Windows.Forms.Label labelBackupDesc;
    }
}