#nullable disable
using Microsoft.Web.WebView2.WinForms;

namespace Lab5;

partial class XemTruocEmail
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
        pnlTop = new Panel();
        lblSubject = new Label();
        btnOpenBrowser = new Button();
        btnClose = new Button();
        webViewPreview = new WebView2();
        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)webViewPreview).BeginInit();
        SuspendLayout();

        pnlTop.BackColor = SystemColors.Window;
        pnlTop.BorderStyle = BorderStyle.FixedSingle;
        pnlTop.Controls.Add(lblSubject);
        pnlTop.Controls.Add(btnOpenBrowser);
        pnlTop.Controls.Add(btnClose);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(840, 62);
        pnlTop.TabIndex = 0;

        lblSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubject.AutoEllipsis = true;
        lblSubject.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblSubject.ForeColor = Color.FromArgb(30, 41, 59);
        lblSubject.Location = new Point(14, 15);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(560, 32);
        lblSubject.TabIndex = 0;
        lblSubject.Text = "Tiêu đề:";
        lblSubject.TextAlign = ContentAlignment.MiddleLeft;

        btnOpenBrowser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpenBrowser.BackColor = SystemColors.ScrollBar;
        btnOpenBrowser.Cursor = Cursors.Hand;
        btnOpenBrowser.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnOpenBrowser.ForeColor = SystemColors.ControlText;
        btnOpenBrowser.Location = new Point(588, 13);
        btnOpenBrowser.Name = "btnOpenBrowser";
        btnOpenBrowser.Size = new Size(136, 36);
        btnOpenBrowser.TabIndex = 1;
        btnOpenBrowser.Text = "Mở trình duyệt";
        btnOpenBrowser.UseVisualStyleBackColor = false;
        btnOpenBrowser.Click += btnOpenBrowser_Click;

        btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClose.BackColor = SystemColors.ScrollBar;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnClose.ForeColor = SystemColors.ControlText;
        btnClose.Location = new Point(734, 13);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(90, 36);
        btnClose.TabIndex = 2;
        btnClose.Text = "Đóng";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;

        webViewPreview.AllowExternalDrop = false;
        webViewPreview.DefaultBackgroundColor = Color.FromArgb(15, 23, 42);
        webViewPreview.Dock = DockStyle.Fill;
        webViewPreview.Location = new Point(0, 62);
        webViewPreview.Name = "webViewPreview";
        webViewPreview.Size = new Size(840, 618);
        webViewPreview.TabIndex = 1;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        ClientSize = new Size(840, 680);
        Controls.Add(webViewPreview);
        Controls.Add(pnlTop);
        Name = "XemTruocEmail";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xem trước Email xác nhận vé";
        Load += XemTruocEmail_Load;
        pnlTop.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)webViewPreview).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblSubject;
    private Button btnOpenBrowser;
    private Button btnClose;
    private WebView2 webViewPreview;
}
