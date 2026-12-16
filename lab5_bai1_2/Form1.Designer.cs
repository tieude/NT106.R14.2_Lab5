namespace lab5_bai1_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblInstruction = new Label();
            btnBai1 = new Button();
            btnBai2 = new Button();
            btnBai3 = new Button();
            btnBai4 = new Button();
            btnBai5 = new Button();
            btnBai6 = new Button();
            btnExit = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 64, 175);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(560, 84);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 32);
            lblTitle.Text = "LAB 05 - GỬI & NHẬN MAIL TRONG C#";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = false;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblSubtitle.Location = new Point(20, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(520, 24);
            lblSubtitle.Text = "Form điều hướng chung (Bài 1 - Bài 6)";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = false;
            lblInstruction.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblInstruction.ForeColor = Color.FromArgb(71, 85, 105);
            lblInstruction.Location = new Point(28, 98);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(504, 24);
            lblInstruction.Text = "Chọn bài thực hành để mở:";
            lblInstruction.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBai1
            // 
            btnBai1.BackColor = Color.White;
            btnBai1.Cursor = Cursors.Hand;
            btnBai1.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai1.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBai1.FlatStyle = FlatStyle.Flat;
            btnBai1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBai1.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai1.Location = new Point(28, 130);
            btnBai1.Name = "btnBai1";
            btnBai1.Padding = new Padding(12, 0, 12, 0);
            btnBai1.Size = new Size(242, 60);
            btnBai1.TabIndex = 1;
            btnBai1.Text = "Bài 1: Gửi Mail (SMTP)\r\nGửi email qua SMTP";
            btnBai1.TextAlign = ContentAlignment.MiddleLeft;
            btnBai1.Click += btnBai1_Click;
            // 
            // btnBai2
            // 
            btnBai2.BackColor = Color.White;
            btnBai2.Cursor = Cursors.Hand;
            btnBai2.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai2.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBai2.FlatStyle = FlatStyle.Flat;
            btnBai2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBai2.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai2.Location = new Point(290, 130);
            btnBai2.Name = "btnBai2";
            btnBai2.Padding = new Padding(12, 0, 12, 0);
            btnBai2.Size = new Size(242, 60);
            btnBai2.TabIndex = 2;
            btnBai2.Text = "Bài 2: Đọc Mail (IMAP)\r\nĐọc hộp thư qua IMAP";
            btnBai2.TextAlign = ContentAlignment.MiddleLeft;
            btnBai2.Click += btnBai2_Click;
            // 
            // btnBai3
            // 
            btnBai3.BackColor = Color.White;
            btnBai3.Cursor = Cursors.Hand;
            btnBai3.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai3.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBai3.FlatStyle = FlatStyle.Flat;
            btnBai3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBai3.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai3.Location = new Point(28, 202);
            btnBai3.Name = "btnBai3";
            btnBai3.Padding = new Padding(12, 0, 12, 0);
            btnBai3.Size = new Size(242, 60);
            btnBai3.TabIndex = 3;
            btnBai3.Text = "Bài 3: Đọc Mail (POP3)\r\nĐọc hộp thư qua POP3";
            btnBai3.TextAlign = ContentAlignment.MiddleLeft;
            btnBai3.Click += btnBai3_Click;
            // 
            // btnBai4
            // 
            btnBai4.BackColor = Color.White;
            btnBai4.Cursor = Cursors.Hand;
            btnBai4.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai4.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBai4.FlatStyle = FlatStyle.Flat;
            btnBai4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBai4.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai4.Location = new Point(290, 202);
            btnBai4.Name = "btnBai4";
            btnBai4.Padding = new Padding(12, 0, 12, 0);
            btnBai4.Size = new Size(242, 60);
            btnBai4.TabIndex = 4;
            btnBai4.Text = "Bài 4: Quản lý phòng vé\r\nXác nhận đặt vé qua email";
            btnBai4.TextAlign = ContentAlignment.MiddleLeft;
            btnBai4.Click += btnBai4_Click;
            // 
            // btnBai5
            // 
            btnBai5.BackColor = Color.White;
            btnBai5.Cursor = Cursors.Hand;
            btnBai5.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai5.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBai5.FlatStyle = FlatStyle.Flat;
            btnBai5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBai5.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai5.Location = new Point(28, 274);
            btnBai5.Name = "btnBai5";
            btnBai5.Padding = new Padding(12, 0, 12, 0);
            btnBai5.Size = new Size(242, 60);
            btnBai5.TabIndex = 5;
            btnBai5.Text = "Bài 5: Hôm nay ăn gì?\r\nĐóng góp món ăn qua email";
            btnBai5.TextAlign = ContentAlignment.MiddleLeft;
            btnBai5.Click += btnBai5_Click;
            // 
            // btnBai6
            // 
            btnBai6.BackColor = Color.White;
            btnBai6.Cursor = Cursors.Hand;
            btnBai6.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai6.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnBai6.FlatStyle = FlatStyle.Flat;
            btnBai6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBai6.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai6.Location = new Point(290, 274);
            btnBai6.Name = "btnBai6";
            btnBai6.Padding = new Padding(12, 0, 12, 0);
            btnBai6.Size = new Size(242, 60);
            btnBai6.TabIndex = 6;
            btnBai6.Text = "Bài 6: Email Client\r\nGửi, nhận, reply & đính kèm";
            btnBai6.TextAlign = ContentAlignment.MiddleLeft;
            btnBai6.Click += btnBai6_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(241, 245, 249);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnExit.ForeColor = Color.FromArgb(71, 85, 105);
            btnExit.Location = new Point(422, 350);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(110, 34);
            btnExit.TabIndex = 7;
            btnExit.Text = "Thoát";
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnExit;
            ClientSize = new Size(560, 400);
            Controls.Add(btnExit);
            Controls.Add(btnBai6);
            Controls.Add(btnBai5);
            Controls.Add(btnBai4);
            Controls.Add(btnBai3);
            Controls.Add(btnBai2);
            Controls.Add(btnBai1);
            Controls.Add(lblInstruction);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab 05 - Form Điều Hướng";
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblInstruction;
        private Button btnBai1;
        private Button btnBai2;
        private Button btnBai3;
        private Button btnBai4;
        private Button btnBai5;
        private Button btnBai6;
        private Button btnExit;
    }
}
