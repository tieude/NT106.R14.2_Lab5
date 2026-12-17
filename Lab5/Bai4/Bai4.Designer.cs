#nullable disable
namespace Lab5;

partial class Bai4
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
        pnlHeader = new Panel();
        btnSmtpConfig = new Button();
        btnOpenBooking = new Button();
        btnFetch = new Button();
        txtURL = new TextBox();
        lblTitle = new Label();
        pnlProgress = new Panel();
        lblStatus = new Label();
        progressBar = new ProgressBar();
        flpMovies = new FlowLayoutPanel();
        pnlHeader.SuspendLayout();
        pnlProgress.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = SystemColors.Window;
        pnlHeader.Controls.Add(btnSmtpConfig);
        pnlHeader.Controls.Add(btnOpenBooking);
        pnlHeader.Controls.Add(btnFetch);
        pnlHeader.Controls.Add(txtURL);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(880, 124);
        pnlHeader.TabIndex = 0;

        // lblTitle
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Sitka Text Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitle.ForeColor = Color.Brown;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(880, 56);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "PHIM ĐANG CHIẾU";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // txtURL
        txtURL.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtURL.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtURL.Location = new Point(12, 70);
        txtURL.Name = "txtURL";
        txtURL.Size = new Size(456, 29);
        txtURL.TabIndex = 1;
        txtURL.Text = "https://betacinemas.vn/phim.htm";

        // btnFetch
        btnFetch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFetch.BackColor = SystemColors.ScrollBar;
        btnFetch.Cursor = Cursors.Hand;
        btnFetch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnFetch.ForeColor = SystemColors.ControlText;
        btnFetch.Location = new Point(480, 65);
        btnFetch.Name = "btnFetch";
        btnFetch.Size = new Size(118, 39);
        btnFetch.TabIndex = 2;
        btnFetch.Text = "Tải phim";
        btnFetch.UseVisualStyleBackColor = false;
        btnFetch.Click += btnFetch_Click;

        // btnOpenBooking
        btnOpenBooking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpenBooking.BackColor = SystemColors.ScrollBar;
        btnOpenBooking.Cursor = Cursors.Hand;
        btnOpenBooking.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnOpenBooking.ForeColor = SystemColors.ControlText;
        btnOpenBooking.Location = new Point(608, 65);
        btnOpenBooking.Name = "btnOpenBooking";
        btnOpenBooking.Size = new Size(118, 39);
        btnOpenBooking.TabIndex = 3;
        btnOpenBooking.Text = "Đặt vé";
        btnOpenBooking.UseVisualStyleBackColor = false;
        btnOpenBooking.Click += btnOpenBooking_Click;

        // btnSmtpConfig
        btnSmtpConfig.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSmtpConfig.BackColor = SystemColors.ScrollBar;
        btnSmtpConfig.Cursor = Cursors.Hand;
        btnSmtpConfig.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSmtpConfig.ForeColor = SystemColors.ControlText;
        btnSmtpConfig.Location = new Point(736, 65);
        btnSmtpConfig.Name = "btnSmtpConfig";
        btnSmtpConfig.Size = new Size(132, 39);
        btnSmtpConfig.TabIndex = 4;
        btnSmtpConfig.Text = "Cấu hình Mail";
        btnSmtpConfig.UseVisualStyleBackColor = false;
        btnSmtpConfig.Click += btnSmtpConfig_Click;

        // pnlProgress
        pnlProgress.Controls.Add(lblStatus);
        pnlProgress.Controls.Add(progressBar);
        pnlProgress.Dock = DockStyle.Top;
        pnlProgress.Location = new Point(0, 124);
        pnlProgress.Name = "pnlProgress";
        pnlProgress.Size = new Size(880, 88);
        pnlProgress.TabIndex = 1;

        // progressBar
        progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Location = new Point(12, 7);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(856, 30);
        progressBar.TabIndex = 0;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStatus.Location = new Point(12, 48);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(321, 23);
        lblStatus.TabIndex = 1;
        lblStatus.Text = "Nhấn Tải phim để trích xuất dữ liệu.";

        // flpMovies
        flpMovies.AutoScroll = true;
        flpMovies.Dock = DockStyle.Fill;
        flpMovies.FlowDirection = FlowDirection.TopDown;
        flpMovies.Location = new Point(0, 212);
        flpMovies.Name = "flpMovies";
        flpMovies.Padding = new Padding(12);
        flpMovies.Size = new Size(880, 328);
        flpMovies.TabIndex = 2;
        flpMovies.WrapContents = false;
        flpMovies.Resize += flpMovies_Resize;

        // Bai4
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        ClientSize = new Size(880, 540);
        Controls.Add(flpMovies);
        Controls.Add(pnlProgress);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(840, 516);
        Name = "Bai4";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 4 - Quản lý phòng vé (Lab 5)";
        Load += Bai4_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlProgress.ResumeLayout(false);
        pnlProgress.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Button btnSmtpConfig;
    private Button btnOpenBooking;
    private Button btnFetch;
    private TextBox txtURL;
    private Label lblTitle;
    private Panel pnlProgress;
    private Label lblStatus;
    private ProgressBar progressBar;
    private FlowLayoutPanel flpMovies;
}