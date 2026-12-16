namespace lab5_bai1_2
{
    partial class Bai2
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
            lblEmail = new Label();
            lblPassword = new Label();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblTotalTitle = new Label();
            lblTotalCount = new Label();
            lblRecentTitle = new Label();
            lblRecentCount = new Label();
            lvEmails = new ListView();
            colSubject = new ColumnHeader();
            colFrom = new ColumnHeader();
            colDate = new ColumnHeader();
            SuspendLayout();
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblEmail.Location = new Point(37, 37);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(60, 19);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblPassword.Location = new Point(37, 84);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 19);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(151, 29);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@gmail.com";
            txtEmail.Size = new Size(377, 27);
            txtEmail.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(151, 80);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Gmail App Password (16 ký tự)";
            txtPassword.Size = new Size(377, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogin.BackColor = Color.FromArgb(192, 255, 255);
            btnLogin.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(692, 37);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(166, 48);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblTotalTitle.Location = new Point(37, 133);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(52, 19);
            lblTotalTitle.TabIndex = 3;
            lblTotalTitle.Text = "Total:";
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            lblTotalCount.Location = new Point(108, 135);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(16, 17);
            lblTotalCount.TabIndex = 4;
            lblTotalCount.Text = "0";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblRecentTitle.Location = new Point(219, 133);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(66, 19);
            lblRecentTitle.TabIndex = 5;
            lblRecentTitle.Text = "Recent:";
            // 
            // lblRecentCount
            // 
            lblRecentCount.AutoSize = true;
            lblRecentCount.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            lblRecentCount.Location = new Point(302, 135);
            lblRecentCount.Name = "lblRecentCount";
            lblRecentCount.Size = new Size(16, 17);
            lblRecentCount.TabIndex = 6;
            lblRecentCount.Text = "0";
            // 
            // lvEmails
            // 
            lvEmails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvEmails.Columns.AddRange(new ColumnHeader[] { colSubject, colFrom, colDate });
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.Location = new Point(46, 180);
            lvEmails.Margin = new Padding(3, 4, 3, 4);
            lvEmails.Name = "lvEmails";
            lvEmails.Size = new Size(812, 394);
            lvEmails.TabIndex = 3;
            lvEmails.UseCompatibleStateImageBehavior = false;
            lvEmails.View = View.Details;
            lvEmails.DoubleClick += lvEmails_DoubleClick;
            // 
            // colSubject
            // 
            colSubject.Text = "Email";
            colSubject.Width = 310;
            // 
            // colFrom
            // 
            colFrom.Text = "From";
            colFrom.Width = 230;
            // 
            // colDate
            // 
            colDate.Text = "Thời gian";
            colDate.Width = 160;
            // 
            // Bai2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(909, 620);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblTotalTitle);
            Controls.Add(lblTotalCount);
            Controls.Add(lblRecentTitle);
            Controls.Add(lblRecentCount);
            Controls.Add(lvEmails);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(740, 491);
            Name = "Bai2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 2 - Đọc Mail (IMAP)";
            Load += Bai2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTotalTitle;
        private Label lblTotalCount;
        private Label lblRecentTitle;
        private Label lblRecentCount;
        private ListView lvEmails;
        private ColumnHeader colSubject;
        private ColumnHeader colFrom;
        private ColumnHeader colDate;
    }
}

