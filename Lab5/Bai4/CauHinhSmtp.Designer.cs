#nullable disable
namespace Lab5;

partial class CauHinhSmtp
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpServer = new GroupBox();
        chkSsl = new CheckBox();
        numPort = new NumericUpDown();
        lblPort = new Label();
        txtHost = new TextBox();
        lblHost = new Label();
        grpAccount = new GroupBox();
        lnkAppPasswordGuide = new LinkLabel();
        txtDefaultSlogan = new TextBox();
        lblDefaultSlogan = new Label();
        chkShowPassword = new CheckBox();
        txtAppPassword = new TextBox();
        lblAppPassword = new Label();
        txtSenderEmail = new TextBox();
        lblSenderEmail = new Label();
        txtSenderName = new TextBox();
        lblSenderName = new Label();
        btnTestConnection = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        grpServer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        grpAccount.SuspendLayout();
        SuspendLayout();

        // grpServer
        grpServer.Controls.Add(chkSsl);
        grpServer.Controls.Add(numPort);
        grpServer.Controls.Add(lblPort);
        grpServer.Controls.Add(txtHost);
        grpServer.Controls.Add(lblHost);
        grpServer.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        grpServer.Location = new Point(16, 14);
        grpServer.Name = "grpServer";
        grpServer.Size = new Size(528, 108);
        grpServer.TabIndex = 0;
        grpServer.TabStop = false;
        grpServer.Text = "Máy chủ SMTP";

        lblHost.AutoSize = true;
        lblHost.Font = new Font("Segoe UI", 10F);
        lblHost.Location = new Point(16, 32);
        lblHost.Name = "lblHost";
        lblHost.Size = new Size(84, 19);
        lblHost.TabIndex = 0;
        lblHost.Text = "SMTP Host:";

        txtHost.Font = new Font("Segoe UI", 10F);
        txtHost.Location = new Point(16, 56);
        txtHost.Name = "txtHost";
        txtHost.Size = new Size(250, 25);
        txtHost.TabIndex = 1;
        txtHost.Text = "smtp.gmail.com";

        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 10F);
        lblPort.Location = new Point(284, 32);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(40, 19);
        lblPort.TabIndex = 2;
        lblPort.Text = "Port:";

        numPort.Font = new Font("Segoe UI", 10F);
        numPort.Location = new Point(284, 56);
        numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numPort.Name = "numPort";
        numPort.Size = new Size(105, 25);
        numPort.TabIndex = 3;
        numPort.Value = new decimal(new int[] { 465, 0, 0, 0 });

        chkSsl.AutoSize = true;
        chkSsl.Checked = true;
        chkSsl.CheckState = CheckState.Checked;
        chkSsl.Font = new Font("Segoe UI", 10F);
        chkSsl.Location = new Point(408, 58);
        chkSsl.Name = "chkSsl";
        chkSsl.Size = new Size(96, 23);
        chkSsl.TabIndex = 4;
        chkSsl.Text = "Dùng SSL";
        chkSsl.UseVisualStyleBackColor = true;

        // grpAccount
        grpAccount.Controls.Add(lnkAppPasswordGuide);
        grpAccount.Controls.Add(txtDefaultSlogan);
        grpAccount.Controls.Add(lblDefaultSlogan);
        grpAccount.Controls.Add(chkShowPassword);
        grpAccount.Controls.Add(txtAppPassword);
        grpAccount.Controls.Add(lblAppPassword);
        grpAccount.Controls.Add(txtSenderEmail);
        grpAccount.Controls.Add(lblSenderEmail);
        grpAccount.Controls.Add(txtSenderName);
        grpAccount.Controls.Add(lblSenderName);
        grpAccount.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        grpAccount.Location = new Point(16, 132);
        grpAccount.Name = "grpAccount";
        grpAccount.Size = new Size(528, 302);
        grpAccount.TabIndex = 1;
        grpAccount.TabStop = false;
        grpAccount.Text = "Tài khoản gửi & Thông điệp rạp";

        lblSenderName.AutoSize = true;
        lblSenderName.Font = new Font("Segoe UI", 10F);
        lblSenderName.Location = new Point(16, 30);
        lblSenderName.Name = "lblSenderName";
        lblSenderName.Size = new Size(118, 19);
        lblSenderName.TabIndex = 0;
        lblSenderName.Text = "Tên hiển thị rạp:";

        txtSenderName.Font = new Font("Segoe UI", 10F);
        txtSenderName.Location = new Point(16, 54);
        txtSenderName.Name = "txtSenderName";
        txtSenderName.Size = new Size(494, 25);
        txtSenderName.TabIndex = 1;

        lblSenderEmail.AutoSize = true;
        lblSenderEmail.Font = new Font("Segoe UI", 10F);
        lblSenderEmail.Location = new Point(16, 88);
        lblSenderEmail.Name = "lblSenderEmail";
        lblSenderEmail.Size = new Size(106, 19);
        lblSenderEmail.TabIndex = 2;
        lblSenderEmail.Text = "Gmail gửi thư:";

        txtSenderEmail.Font = new Font("Segoe UI", 10F);
        txtSenderEmail.Location = new Point(16, 112);
        txtSenderEmail.Name = "txtSenderEmail";
        txtSenderEmail.PlaceholderText = "vd: phongve.uit@gmail.com";
        txtSenderEmail.Size = new Size(494, 25);
        txtSenderEmail.TabIndex = 3;

        lblAppPassword.AutoSize = true;
        lblAppPassword.Font = new Font("Segoe UI", 10F);
        lblAppPassword.Location = new Point(16, 146);
        lblAppPassword.Name = "lblAppPassword";
        lblAppPassword.Size = new Size(176, 19);
        lblAppPassword.TabIndex = 4;
        lblAppPassword.Text = "App Password (16 ký tự):";

        txtAppPassword.Font = new Font("Segoe UI", 10F);
        txtAppPassword.Location = new Point(16, 170);
        txtAppPassword.Name = "txtAppPassword";
        txtAppPassword.PlaceholderText = "Nhập mật khẩu ứng dụng Google...";
        txtAppPassword.Size = new Size(376, 25);
        txtAppPassword.TabIndex = 5;
        txtAppPassword.UseSystemPasswordChar = true;

        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = new Font("Segoe UI", 9.5F);
        chkShowPassword.Location = new Point(402, 173);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(108, 21);
        chkShowPassword.TabIndex = 6;
        chkShowPassword.Text = "Hiện mật khẩu";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        lnkAppPasswordGuide.AutoSize = true;
        lnkAppPasswordGuide.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lnkAppPasswordGuide.Location = new Point(16, 199);
        lnkAppPasswordGuide.Name = "lnkAppPasswordGuide";
        lnkAppPasswordGuide.Size = new Size(258, 15);
        lnkAppPasswordGuide.TabIndex = 7;
        lnkAppPasswordGuide.TabStop = true;
        lnkAppPasswordGuide.Text = "Lấy Gmail App Password tại myaccount.google.com";
        lnkAppPasswordGuide.LinkClicked += lnkAppPasswordGuide_LinkClicked;

        lblDefaultSlogan.AutoSize = true;
        lblDefaultSlogan.Font = new Font("Segoe UI", 10F);
        lblDefaultSlogan.Location = new Point(16, 224);
        lblDefaultSlogan.Name = "lblDefaultSlogan";
        lblDefaultSlogan.Size = new Size(165, 19);
        lblDefaultSlogan.TabIndex = 8;
        lblDefaultSlogan.Text = "Slogan / Lời chúc mặc định:";

        txtDefaultSlogan.Font = new Font("Segoe UI", 9.5F);
        txtDefaultSlogan.Location = new Point(16, 246);
        txtDefaultSlogan.Multiline = true;
        txtDefaultSlogan.Name = "txtDefaultSlogan";
        txtDefaultSlogan.Size = new Size(494, 44);
        txtDefaultSlogan.TabIndex = 9;

        // Buttons
        btnTestConnection.BackColor = SystemColors.ScrollBar;
        btnTestConnection.Cursor = Cursors.Hand;
        btnTestConnection.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnTestConnection.ForeColor = SystemColors.ControlText;
        btnTestConnection.Location = new Point(16, 446);
        btnTestConnection.Name = "btnTestConnection";
        btnTestConnection.Size = new Size(176, 38);
        btnTestConnection.TabIndex = 2;
        btnTestConnection.Text = "Kiểm tra kết nối";
        btnTestConnection.UseVisualStyleBackColor = false;
        btnTestConnection.Click += btnTestConnection_Click;

        btnSave.BackColor = SystemColors.ScrollBar;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnSave.ForeColor = SystemColors.ControlText;
        btnSave.Location = new Point(316, 446);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(122, 38);
        btnSave.TabIndex = 3;
        btnSave.Text = "Lưu cấu hình";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;

        btnCancel.BackColor = SystemColors.ScrollBar;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnCancel.ForeColor = SystemColors.ControlText;
        btnCancel.Location = new Point(448, 446);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(96, 38);
        btnCancel.TabIndex = 4;
        btnCancel.Text = "Đóng";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        ClientSize = new Size(560, 498);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(btnTestConnection);
        Controls.Add(grpAccount);
        Controls.Add(grpServer);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CauHinhSmtp";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cấu hình SMTP gửi Email xác nhận";
        grpServer.ResumeLayout(false);
        grpServer.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        grpAccount.ResumeLayout(false);
        grpAccount.PerformLayout();
        ResumeLayout(false);
    }

    private GroupBox grpServer;
    private CheckBox chkSsl;
    private NumericUpDown numPort;
    private Label lblPort;
    private TextBox txtHost;
    private Label lblHost;
    private GroupBox grpAccount;
    private LinkLabel lnkAppPasswordGuide;
    private TextBox txtDefaultSlogan;
    private Label lblDefaultSlogan;
    private CheckBox chkShowPassword;
    private TextBox txtAppPassword;
    private Label lblAppPassword;
    private TextBox txtSenderEmail;
    private Label lblSenderEmail;
    private TextBox txtSenderName;
    private Label lblSenderName;
    private Button btnTestConnection;
    private Button btnSave;
    private Button btnCancel;
}
