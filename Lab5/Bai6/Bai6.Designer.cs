#nullable disable
namespace Lab5;

partial class Bai6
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        grpLogin = new GroupBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnSendMail = new Button();
        btnRefresh = new Button();
        btnLogout = new Button();
        grpSettings = new GroupBox();
        lblImap = new Label();
        txtImapHost = new TextBox();
        lblImapPort = new Label();
        nudImapPort = new NumericUpDown();
        lblSmtp = new Label();
        txtSmtpHost = new TextBox();
        lblSmtpPort = new Label();
        nudSmtpPort = new NumericUpDown();
        pnlToolbar = new Panel();
        lblFolder = new Label();
        cboFolder = new ComboBox();
        lblSearch = new Label();
        txtSearch = new TextBox();
        btnRead = new Button();
        btnReply = new Button();
        btnLoadMore = new Button();
        lvEmails = new ListView();
        colIndex = new ColumnHeader();
        colFrom = new ColumnHeader();
        colSubject = new ColumnHeader();
        colDatetime = new ColumnHeader();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        pnlTop.SuspendLayout();
        grpLogin.SuspendLayout();
        grpSettings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudImapPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSmtpPort).BeginInit();
        pnlToolbar.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.BackColor = Color.FromArgb(248, 250, 252);
        pnlTop.Controls.Add(grpSettings);
        pnlTop.Controls.Add(grpLogin);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(12, 10, 12, 6);
        pnlTop.Size = new Size(980, 150);
        pnlTop.TabIndex = 0;
        //
        // grpLogin
        //
        grpLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        grpLogin.BackColor = Color.White;
        grpLogin.Controls.Add(btnLogout);
        grpLogin.Controls.Add(btnRefresh);
        grpLogin.Controls.Add(btnSendMail);
        grpLogin.Controls.Add(btnLogin);
        grpLogin.Controls.Add(txtPassword);
        grpLogin.Controls.Add(lblPassword);
        grpLogin.Controls.Add(txtEmail);
        grpLogin.Controls.Add(lblEmail);
        grpLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpLogin.ForeColor = Color.FromArgb(30, 64, 175);
        grpLogin.Location = new Point(12, 10);
        grpLogin.Name = "grpLogin";
        grpLogin.Size = new Size(428, 130);
        grpLogin.TabIndex = 0;
        grpLogin.TabStop = false;
        grpLogin.Text = "Đăng nhập";
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblEmail.ForeColor = Color.FromArgb(30, 41, 59);
        lblEmail.Location = new Point(14, 29);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(63, 17);
        lblEmail.TabIndex = 0;
        lblEmail.Text = "Tài khoản";
        //
        // txtEmail
        //
        txtEmail.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtEmail.Location = new Point(92, 26);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "example@gmail.com";
        txtEmail.Size = new Size(320, 24);
        txtEmail.TabIndex = 1;
        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
        lblPassword.Location = new Point(14, 61);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(59, 17);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Mật khẩu";
        //
        // txtPassword
        //
        txtPassword.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtPassword.Location = new Point(92, 58);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "App Password (16 ký tự)";
        txtPassword.Size = new Size(320, 24);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        //
        // btnLogin
        //
        btnLogin.BackColor = Color.FromArgb(30, 64, 175);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(92, 90);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(320, 30);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        //
        // btnSendMail
        //
        btnSendMail.BackColor = Color.FromArgb(37, 99, 235);
        btnSendMail.Cursor = Cursors.Hand;
        btnSendMail.FlatAppearance.BorderSize = 0;
        btnSendMail.FlatStyle = FlatStyle.Flat;
        btnSendMail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSendMail.ForeColor = Color.White;
        btnSendMail.Location = new Point(92, 90);
        btnSendMail.Name = "btnSendMail";
        btnSendMail.Size = new Size(102, 30);
        btnSendMail.TabIndex = 5;
        btnSendMail.Text = "Gửi mail";
        btnSendMail.UseVisualStyleBackColor = false;
        btnSendMail.Visible = false;
        btnSendMail.Click += btnSendMail_Click;
        //
        // btnRefresh
        //
        btnRefresh.BackColor = Color.FromArgb(241, 245, 249);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnRefresh.ForeColor = Color.FromArgb(30, 41, 59);
        btnRefresh.Location = new Point(201, 90);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(102, 30);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Visible = false;
        btnRefresh.Click += btnRefresh_Click;
        //
        // btnLogout
        //
        btnLogout.BackColor = Color.FromArgb(254, 242, 242);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnLogout.ForeColor = Color.FromArgb(185, 28, 28);
        btnLogout.Location = new Point(310, 90);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(102, 30);
        btnLogout.TabIndex = 7;
        btnLogout.Text = "Đăng xuất";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Visible = false;
        btnLogout.Click += btnLogout_Click;
        //
        // grpSettings
        //
        grpSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSettings.BackColor = Color.White;
        grpSettings.Controls.Add(nudSmtpPort);
        grpSettings.Controls.Add(lblSmtpPort);
        grpSettings.Controls.Add(txtSmtpHost);
        grpSettings.Controls.Add(lblSmtp);
        grpSettings.Controls.Add(nudImapPort);
        grpSettings.Controls.Add(lblImapPort);
        grpSettings.Controls.Add(txtImapHost);
        grpSettings.Controls.Add(lblImap);
        grpSettings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpSettings.ForeColor = Color.FromArgb(30, 64, 175);
        grpSettings.Location = new Point(452, 10);
        grpSettings.Name = "grpSettings";
        grpSettings.Size = new Size(516, 130);
        grpSettings.TabIndex = 1;
        grpSettings.TabStop = false;
        grpSettings.Text = "Cài đặt";
        //
        // lblImap
        //
        lblImap.AutoSize = true;
        lblImap.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblImap.ForeColor = Color.FromArgb(30, 41, 59);
        lblImap.Location = new Point(16, 36);
        lblImap.Name = "lblImap";
        lblImap.Size = new Size(38, 17);
        lblImap.TabIndex = 0;
        lblImap.Text = "IMAP";
        //
        // txtImapHost
        //
        txtImapHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtImapHost.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtImapHost.Location = new Point(66, 33);
        txtImapHost.Name = "txtImapHost";
        txtImapHost.Size = new Size(298, 24);
        txtImapHost.TabIndex = 1;
        txtImapHost.Text = "imap.gmail.com";
        //
        // lblImapPort
        //
        lblImapPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblImapPort.AutoSize = true;
        lblImapPort.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblImapPort.ForeColor = Color.FromArgb(30, 41, 59);
        lblImapPort.Location = new Point(380, 36);
        lblImapPort.Name = "lblImapPort";
        lblImapPort.Size = new Size(31, 17);
        lblImapPort.TabIndex = 2;
        lblImapPort.Text = "Port";
        //
        // nudImapPort
        //
        nudImapPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        nudImapPort.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        nudImapPort.Location = new Point(418, 33);
        nudImapPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudImapPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudImapPort.Name = "nudImapPort";
        nudImapPort.Size = new Size(80, 24);
        nudImapPort.TabIndex = 3;
        nudImapPort.Value = new decimal(new int[] { 993, 0, 0, 0 });
        //
        // lblSmtp
        //
        lblSmtp.AutoSize = true;
        lblSmtp.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblSmtp.ForeColor = Color.FromArgb(30, 41, 59);
        lblSmtp.Location = new Point(16, 78);
        lblSmtp.Name = "lblSmtp";
        lblSmtp.Size = new Size(40, 17);
        lblSmtp.TabIndex = 4;
        lblSmtp.Text = "SMTP";
        //
        // txtSmtpHost
        //
        txtSmtpHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSmtpHost.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtSmtpHost.Location = new Point(66, 75);
        txtSmtpHost.Name = "txtSmtpHost";
        txtSmtpHost.Size = new Size(298, 24);
        txtSmtpHost.TabIndex = 5;
        txtSmtpHost.Text = "smtp.gmail.com";
        //
        // lblSmtpPort
        //
        lblSmtpPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSmtpPort.AutoSize = true;
        lblSmtpPort.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblSmtpPort.ForeColor = Color.FromArgb(30, 41, 59);
        lblSmtpPort.Location = new Point(380, 78);
        lblSmtpPort.Name = "lblSmtpPort";
        lblSmtpPort.Size = new Size(31, 17);
        lblSmtpPort.TabIndex = 6;
        lblSmtpPort.Text = "Port";
        //
        // nudSmtpPort
        //
        nudSmtpPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        nudSmtpPort.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        nudSmtpPort.Location = new Point(418, 75);
        nudSmtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudSmtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSmtpPort.Name = "nudSmtpPort";
        nudSmtpPort.Size = new Size(80, 24);
        nudSmtpPort.TabIndex = 7;
        nudSmtpPort.Value = new decimal(new int[] { 465, 0, 0, 0 });
        //
        // pnlToolbar
        //
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.BorderStyle = BorderStyle.FixedSingle;
        pnlToolbar.Controls.Add(btnLoadMore);
        pnlToolbar.Controls.Add(btnReply);
        pnlToolbar.Controls.Add(btnRead);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(lblSearch);
        pnlToolbar.Controls.Add(cboFolder);
        pnlToolbar.Controls.Add(lblFolder);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Enabled = false;
        pnlToolbar.Location = new Point(0, 150);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(980, 46);
        pnlToolbar.TabIndex = 1;
        //
        // lblFolder
        //
        lblFolder.AutoSize = true;
        lblFolder.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblFolder.ForeColor = Color.FromArgb(51, 65, 85);
        lblFolder.Location = new Point(12, 14);
        lblFolder.Name = "lblFolder";
        lblFolder.Size = new Size(58, 15);
        lblFolder.TabIndex = 0;
        lblFolder.Text = "Thư mục:";
        //
        // cboFolder
        //
        cboFolder.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFolder.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cboFolder.FormattingEnabled = true;
        cboFolder.Location = new Point(76, 10);
        cboFolder.Name = "cboFolder";
        cboFolder.Size = new Size(195, 23);
        cboFolder.TabIndex = 1;
        cboFolder.SelectedIndexChanged += cboFolder_SelectedIndexChanged;
        //
        // lblSearch
        //
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSearch.ForeColor = Color.FromArgb(51, 65, 85);
        lblSearch.Location = new Point(288, 14);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(58, 15);
        lblSearch.TabIndex = 2;
        lblSearch.Text = "Tìm kiếm:";
        //
        // txtSearch
        //
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtSearch.Location = new Point(352, 10);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Lọc theo người gửi hoặc tiêu đề...";
        txtSearch.Size = new Size(340, 23);
        txtSearch.TabIndex = 3;
        txtSearch.TextChanged += txtSearch_TextChanged;
        //
        // btnRead
        //
        btnRead.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRead.BackColor = Color.FromArgb(241, 245, 249);
        btnRead.Cursor = Cursors.Hand;
        btnRead.Enabled = false;
        btnRead.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnRead.FlatStyle = FlatStyle.Flat;
        btnRead.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnRead.ForeColor = Color.FromArgb(30, 41, 59);
        btnRead.Location = new Point(706, 8);
        btnRead.Name = "btnRead";
        btnRead.Size = new Size(84, 28);
        btnRead.TabIndex = 4;
        btnRead.Text = "Đọc mail";
        btnRead.UseVisualStyleBackColor = false;
        btnRead.Click += btnRead_Click;
        //
        // btnReply
        //
        btnReply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReply.BackColor = Color.FromArgb(241, 245, 249);
        btnReply.Cursor = Cursors.Hand;
        btnReply.Enabled = false;
        btnReply.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnReply.FlatStyle = FlatStyle.Flat;
        btnReply.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnReply.ForeColor = Color.FromArgb(30, 41, 59);
        btnReply.Location = new Point(796, 8);
        btnReply.Name = "btnReply";
        btnReply.Size = new Size(76, 28);
        btnReply.TabIndex = 5;
        btnReply.Text = "Reply";
        btnReply.UseVisualStyleBackColor = false;
        btnReply.Click += btnReply_Click;
        //
        // btnLoadMore
        //
        btnLoadMore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLoadMore.BackColor = Color.FromArgb(239, 246, 255);
        btnLoadMore.Cursor = Cursors.Hand;
        btnLoadMore.Enabled = false;
        btnLoadMore.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
        btnLoadMore.FlatStyle = FlatStyle.Flat;
        btnLoadMore.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnLoadMore.ForeColor = Color.FromArgb(30, 64, 175);
        btnLoadMore.Location = new Point(878, 8);
        btnLoadMore.Name = "btnLoadMore";
        btnLoadMore.Size = new Size(88, 28);
        btnLoadMore.TabIndex = 6;
        btnLoadMore.Text = "Tải thêm";
        btnLoadMore.UseVisualStyleBackColor = false;
        btnLoadMore.Click += btnLoadMore_Click;
        //
        // lvEmails
        //
        lvEmails.BorderStyle = BorderStyle.FixedSingle;
        lvEmails.Columns.AddRange(new ColumnHeader[] { colIndex, colFrom, colSubject, colDatetime });
        lvEmails.Dock = DockStyle.Fill;
        lvEmails.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lvEmails.FullRowSelect = true;
        lvEmails.GridLines = true;
        lvEmails.HideSelection = false;
        lvEmails.Location = new Point(0, 196);
        lvEmails.MultiSelect = false;
        lvEmails.Name = "lvEmails";
        lvEmails.Size = new Size(980, 400);
        lvEmails.TabIndex = 2;
        lvEmails.UseCompatibleStateImageBehavior = false;
        lvEmails.View = View.Details;
        lvEmails.SelectedIndexChanged += lvEmails_SelectedIndexChanged;
        lvEmails.DoubleClick += lvEmails_DoubleClick;
        lvEmails.KeyDown += lvEmails_KeyDown;
        //
        // colIndex
        //
        colIndex.Text = "#";
        colIndex.Width = 60;
        //
        // colFrom
        //
        colFrom.Text = "From";
        colFrom.Width = 260;
        //
        // colSubject
        //
        colSubject.Text = "Subject";
        colSubject.Width = 460;
        //
        // colDatetime
        //
        colDatetime.Text = "Datetime";
        colDatetime.Width = 170;
        //
        // statusStrip
        //
        statusStrip.BackColor = Color.FromArgb(241, 245, 249);
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip.Location = new Point(0, 596);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(980, 24);
        statusStrip.TabIndex = 3;
        //
        // lblStatus
        //
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(101, 19);
        lblStatus.Text = "Chưa đăng nhập";
        //
        // Bai6
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(980, 620);
        Controls.Add(lvEmails);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlTop);
        Controls.Add(statusStrip);
        MinimumSize = new Size(880, 520);
        Name = "Bai6";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 6 - Email Client";
        FormClosing += Bai6_FormClosing;
        pnlTop.ResumeLayout(false);
        grpLogin.ResumeLayout(false);
        grpLogin.PerformLayout();
        grpSettings.ResumeLayout(false);
        grpSettings.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudImapPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSmtpPort).EndInit();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTop;
    private GroupBox grpLogin;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnSendMail;
    private Button btnRefresh;
    private Button btnLogout;
    private GroupBox grpSettings;
    private Label lblImap;
    private TextBox txtImapHost;
    private Label lblImapPort;
    private NumericUpDown nudImapPort;
    private Label lblSmtp;
    private TextBox txtSmtpHost;
    private Label lblSmtpPort;
    private NumericUpDown nudSmtpPort;
    private Panel pnlToolbar;
    private Label lblFolder;
    private ComboBox cboFolder;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnRead;
    private Button btnReply;
    private Button btnLoadMore;
    private ListView lvEmails;
    private ColumnHeader colIndex;
    private ColumnHeader colFrom;
    private ColumnHeader colSubject;
    private ColumnHeader colDatetime;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
}
