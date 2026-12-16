namespace lab5_bai1_2
{
    partial class Bai1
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
            btnSend = new Button();
            lblFrom = new Label();
            lblPassword = new Label();
            lblTo = new Label();
            lblSubject = new Label();
            lblBody = new Label();
            txtFrom = new TextBox();
            txtPassword = new TextBox();
            txtTo = new TextBox();
            txtSubject = new TextBox();
            txtBody = new RichTextBox();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(192, 255, 255);
            btnSend.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.Location = new Point(25, 27);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(111, 37);
            btnSend.TabIndex = 5;
            btnSend.Text = "SEND";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblFrom.Location = new Point(160, 31);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(57, 19);
            lblFrom.TabIndex = 6;
            lblFrom.Text = "From:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblPassword.Location = new Point(529, 31);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 19);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Password:";
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblTo.Location = new Point(160, 70);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(32, 19);
            lblTo.TabIndex = 8;
            lblTo.Text = "To:";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblSubject.Location = new Point(65, 133);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(69, 19);
            lblSubject.TabIndex = 9;
            lblSubject.Text = "Subject:";
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            lblBody.Location = new Point(65, 173);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(53, 19);
            lblBody.TabIndex = 10;
            lblBody.Text = "Body:";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(223, 27);
            txtFrom.Name = "txtFrom";
            txtFrom.PlaceholderText = "example@gmail.com";
            txtFrom.Size = new Size(265, 25);
            txtFrom.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(622, 27);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Gmail App Password (16 ký tự)";
            txtPassword.Size = new Size(262, 25);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(223, 64);
            txtTo.Name = "txtTo";
            txtTo.PlaceholderText = "recipient@gmail.com";
            txtTo.Size = new Size(265, 25);
            txtTo.TabIndex = 2;
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Location = new Point(175, 127);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(708, 25);
            txtSubject.TabIndex = 3;
            // 
            // txtBody
            // 
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.Location = new Point(175, 173);
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(708, 278);
            txtBody.TabIndex = 4;
            txtBody.Text = "";
            // 
            // Bai1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(943, 499);
            Controls.Add(btnSend);
            Controls.Add(lblFrom);
            Controls.Add(txtFrom);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblTo);
            Controls.Add(txtTo);
            Controls.Add(lblSubject);
            Controls.Add(txtSubject);
            Controls.Add(lblBody);
            Controls.Add(txtBody);
            Font = new Font("Times New Roman", 9F);
            MinimumSize = new Size(683, 424);
            Name = "Bai1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 1 - Gửi Mail (SMTP)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private Label lblFrom;
        private Label lblPassword;
        private Label lblTo;
        private Label lblSubject;
        private Label lblBody;
        private TextBox txtFrom;
        private TextBox txtPassword;
        private TextBox txtTo;
        private TextBox txtSubject;
        private RichTextBox txtBody;
    }
}

