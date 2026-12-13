using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KP
{
    public class ModernMessageBox : Form
    {
        private readonly Color accentColor;
        private readonly Color accentSoftColor;
        private readonly string statusLabelText;
        private readonly string iconSymbol;

        private Label lblCategory;
        private Label lblTitle;
        private Label lblMessage;
        private Panel panelFooter;
        private FlowLayoutPanel flowButtons;
        private Button btnPrimary;
        private Button btnSecondary;

        private Timer animTimer;
        private int targetTop;
        private int currentStep;
        private const int TotalSteps = 10;

        private bool isDragging;
        private Point dragStartPoint;

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x00020000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        private ModernMessageBox(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, bool isSuccess = false)
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);
            this.DoubleBuffered = true;
            this.ShowInTaskbar = false;
            this.Opacity = 0;

            if (isSuccess)
            {
                accentColor = Color.FromArgb(16, 185, 129);
                accentSoftColor = Color.FromArgb(236, 253, 245);
                statusLabelText = "УСПЕШНО";
                iconSymbol = "✓";
            }
            else if (icon == MessageBoxIcon.Error || icon == MessageBoxIcon.Stop)
            {
                accentColor = Color.FromArgb(220, 38, 38);
                accentSoftColor = Color.FromArgb(254, 242, 242);
                statusLabelText = "ОШИБКА";
                iconSymbol = "✕";
            }
            else if (icon == MessageBoxIcon.Warning || icon == MessageBoxIcon.Exclamation)
            {
                accentColor = Color.FromArgb(217, 119, 6);
                accentSoftColor = Color.FromArgb(255, 251, 235);
                statusLabelText = "ВНИМАНИЕ";
                iconSymbol = "!";
            }
            else if (icon == MessageBoxIcon.Question)
            {
                accentColor = Color.FromArgb(37, 99, 235);
                accentSoftColor = Color.FromArgb(239, 246, 255);
                statusLabelText = "ПОДТВЕРЖДЕНИЕ";
                iconSymbol = "?";
            }
            else
            {
                accentColor = Color.FromArgb(37, 99, 235);
                accentSoftColor = Color.FromArgb(239, 246, 255);
                statusLabelText = "ИНФОРМАЦИЯ";
                iconSymbol = "i";
            }

            lblCategory = new Label
            {
                Text = statusLabelText,
                ForeColor = accentColor,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(78, 22)
            };

            lblTitle = new Label
            {
                Text = string.IsNullOrWhiteSpace(caption) ? "Уведомление" : caption,
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(76, 38)
            };

            lblMessage = new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                MaximumSize = new Size(326, 0),
                AutoSize = true,
                Location = new Point(78, 68)
            };

            // Нижняя панель кнопок (Dock.Bottom)
            panelFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(16, 12, 20, 12)
            };

            panelFooter.Paint += (s, e) =>
            {
                using (Pen dividerPen = new Pen(Color.FromArgb(226, 232, 240), 1))
                    e.Graphics.DrawLine(dividerPen, 0, 0, panelFooter.Width, 0);
                using (SolidBrush strip = new SolidBrush(accentColor))
                    e.Graphics.FillRectangle(strip, 0, 0, 4, panelFooter.Height);
                using (Pen borderPen = new Pen(Color.FromArgb(203, 213, 225), 1))
                {
                    e.Graphics.DrawLine(borderPen, 0, 0, 0, panelFooter.Height);
                    e.Graphics.DrawLine(borderPen, panelFooter.Width - 1, 0, panelFooter.Width - 1, panelFooter.Height);
                    e.Graphics.DrawLine(borderPen, 0, panelFooter.Height - 1, panelFooter.Width - 1, panelFooter.Height - 1);
                }
            };

            // Контейнер кнопок справа налево: первая добавленная встает правее всех, вторая — слева от неё
            flowButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            btnPrimary = new Button
            {
                Size = new Size(112, 36),
                Margin = new Padding(10, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = accentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrimary.FlatAppearance.BorderSize = 0;

            btnSecondary = new Button
            {
                Size = new Size(112, 36),
                Margin = new Padding(0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnSecondary.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSecondary.FlatAppearance.BorderSize = 1;
            btnSecondary.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);

            if (buttons == MessageBoxButtons.YesNo)
            {
                btnPrimary.Text = "Да";
                btnPrimary.DialogResult = DialogResult.Yes;

                btnSecondary.Text = "Нет";
                btnSecondary.DialogResult = DialogResult.No;
                btnSecondary.Visible = true;
            }
            else if (buttons == MessageBoxButtons.OKCancel)
            {
                btnPrimary.Text = "ОК";
                btnPrimary.DialogResult = DialogResult.OK;

                btnSecondary.Text = "Отмена";
                btnSecondary.DialogResult = DialogResult.Cancel;
                btnSecondary.Visible = true;
            }
            else
            {
                btnPrimary.Text = "ОК";
                btnPrimary.DialogResult = DialogResult.OK;
            }

            flowButtons.Controls.Add(btnPrimary);
            if (btnSecondary.Visible)
                flowButtons.Controls.Add(btnSecondary);

            panelFooter.Controls.Add(flowButtons);

            this.Controls.Add(lblCategory);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblMessage);
            this.Controls.Add(panelFooter);

            // Расчет итоговой высоты окна
            int contentBottom = Math.Max(lblMessage.Top + lblMessage.Height, 92);
            this.Size = new Size(430, contentBottom + 78);

            this.AcceptButton = btnPrimary;
            if (btnSecondary.Visible)
                this.CancelButton = btnSecondary;

            // Перетаскивание окна
            this.MouseDown += OnDragStart;
            this.MouseMove += OnDragMove;
            this.MouseUp += (s, e) => isDragging = false;
            lblTitle.MouseDown += OnDragStart;
            lblTitle.MouseMove += OnDragMove;
            lblTitle.MouseUp += (s, e) => isDragging = false;

            // Плавная анимация появления
            this.Load += (s, e) =>
            {
                targetTop = this.Top;
                this.Top = targetTop + 12;
                currentStep = 0;

                animTimer = new Timer { Interval = 15 };
                animTimer.Tick += OnAnimationTick;
                animTimer.Start();
            };
        }

        private void OnAnimationTick(object sender, EventArgs e)
        {
            currentStep++;
            double progress = (double)currentStep / TotalSteps;
            double ease = 1 - Math.Pow(1 - progress, 3);

            this.Opacity = Math.Min(1.0, ease);
            this.Top = targetTop + (int)Math.Round(12 * (1 - ease));

            if (currentStep >= TotalSteps)
            {
                this.Opacity = 1.0;
                this.Top = targetTop;
                animTimer.Stop();
                animTimer.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            int w = this.Width;
            int h = this.Height;
            // Вертикальная акцентная полоска слева (4px)
            using (SolidBrush accentStrip = new SolidBrush(accentColor))
            {
                g.FillRectangle(accentStrip, 0, 0, 4, h);
            }
            // Гладкая круглая иконка статуса
            Rectangle iconCircle = new Rectangle(24, 24, 40, 40);
            using (SolidBrush circleBrush = new SolidBrush(accentSoftColor))
            {
                g.FillEllipse(circleBrush, iconCircle);
            }
            using (Font iconFont = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (SolidBrush iconBrush = new SolidBrush(accentColor))
            {
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(iconSymbol, iconFont, iconBrush, iconCircle, sf);
            }
            // Тонкая рамка по периметру
            using (Pen borderPen = new Pen(Color.FromArgb(203, 213, 225), 1))
            {
                g.DrawRectangle(borderPen, 0, 0, w - 1, h - 1);
            }
        }
        private void OnDragStart(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = e.Location;
            }
        }
        private void OnDragMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point p = PointToScreen(e.Location);
                this.Location = new Point(p.X - dragStartPoint.X, p.Y - dragStartPoint.Y);
            }
        }
        public static DialogResult Show(string text)
        {
            return Show(text, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static DialogResult Show(string text, string caption)
        {
            return Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        {
            return Show(text, caption, buttons, MessageBoxIcon.Information);
        }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            Form owner = Form.ActiveForm;
            using (var msg = new ModernMessageBox(text, caption, buttons, icon, false))
            {
                if (owner != null && owner.Visible)
                {
                    msg.StartPosition = FormStartPosition.CenterParent;
                    return msg.ShowDialog(owner);
                }
                msg.StartPosition = FormStartPosition.CenterScreen;
                return msg.ShowDialog();
            }
        }

        public static DialogResult ShowSuccess(string text, string caption = "Готово")
        {
            Form owner = Form.ActiveForm;
            using (var msg = new ModernMessageBox(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information, true))
            {
                if (owner != null && owner.Visible)
                {
                    msg.StartPosition = FormStartPosition.CenterParent;
                    return msg.ShowDialog(owner);
                }
                msg.StartPosition = FormStartPosition.CenterScreen;
                return msg.ShowDialog();
            }
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModernMessageBox));
            this.SuspendLayout();
            // 
            // ModernMessageBox
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ModernMessageBox";
            this.ResumeLayout(false);

        }
    }
}

