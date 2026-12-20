#nullable disable
using Microsoft.Web.WebView2.WinForms;

namespace Lab5;

partial class EmailDetailForm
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
        pnlHeader = new Panel();
        lblFrom = new Label();
        lblTo = new Label();
        lblDate = new Label();
        lblSubject = new Label();
        btnReply = new Button();
        btnOpenBrowser = new Button();
        btnClose = new Button();
        pnlAttachments = new Panel();
        lblAttachmentsTitle = new Label();
        flpAttachments = new FlowLayoutPanel();
        pnlBody = new Panel();
        webViewBody = new WebView2();
        txtFallbackBody = new TextBox();
        pnlHeader.SuspendLayout();
        pnlAttachments.SuspendLayout();
        pnlBody.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)webViewBody).BeginInit();
        SuspendLayout();
        //
        // pnlHeader
        //
        pnlHeader.BackColor = Color.White;
        pnlHeader.BorderStyle = BorderStyle.FixedSingle;
        pnlHeader.Controls.Add(btnClose);
        pnlHeader.Controls.Add(btnOpenBrowser);
        pnlHeader.Controls.Add(btnReply);
        pnlHeader.Controls.Add(lblSubject);
        pnlHeader.Controls.Add(lblDate);
        pnlHeader.Controls.Add(lblTo);
        pnlHeader.Controls.Add(lblFrom);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(14, 10, 14, 10);
        pnlHeader.Size = new Size(900, 118);
        pnlHeader.TabIndex = 0;
        //
        // lblFrom
        //
        lblFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblFrom.AutoEllipsis = true;
        lblFrom.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblFrom.ForeColor = Color.FromArgb(51, 65, 85);
        lblFrom.Location = new Point(14, 10);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(560, 20);
        lblFrom.TabIndex = 0;
        lblFrom.Text = "From:";
        //
        // lblTo
        //
        lblTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTo.AutoEllipsis = true;
        lblTo.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblTo.ForeColor = Color.FromArgb(51, 65, 85);
        lblTo.Location = new Point(14, 32);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(560, 20);
        lblTo.TabIndex = 1;
        lblTo.Text = "To:";
        //
        // lblDate
        //
        lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDate.AutoEllipsis = true;
        lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblDate.ForeColor = Color.FromArgb(100, 116, 139);
        lblDate.Location = new Point(14, 54);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(560, 18);
        lblDate.TabIndex = 2;
        lblDate.Text = "Date:";
        //
        // lblSubject
        //
        lblSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubject.AutoEllipsis = true;
        lblSubject.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblSubject.ForeColor = Color.FromArgb(15, 23, 42);
        lblSubject.Location = new Point(14, 78);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(868, 28);
        lblSubject.TabIndex = 3;
        lblSubject.Text = "(Không có tiêu đề)";
        //
        // btnReply
        //
        btnReply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReply.BackColor = Color.FromArgb(30, 64, 175);
        btnReply.Cursor = Cursors.Hand;
        btnReply.FlatAppearance.BorderSize = 0;
        btnReply.FlatStyle = FlatStyle.Flat;
        btnReply.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReply.ForeColor = Color.White;
        btnReply.Location = new Point(588, 12);
        btnReply.Name = "btnReply";
        btnReply.Size = new Size(84, 32);
        btnReply.TabIndex = 4;
        btnReply.Text = "Reply";
        btnReply.UseVisualStyleBackColor = false;
        btnReply.Click += btnReply_Click;
        //
        // btnOpenBrowser
        //
        btnOpenBrowser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpenBrowser.BackColor = Color.FromArgb(241, 245, 249);
        btnOpenBrowser.Cursor = Cursors.Hand;
        btnOpenBrowser.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnOpenBrowser.FlatStyle = FlatStyle.Flat;
        btnOpenBrowser.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnOpenBrowser.ForeColor = Color.FromArgb(30, 41, 59);
        btnOpenBrowser.Location = new Point(680, 12);
        btnOpenBrowser.Name = "btnOpenBrowser";
        btnOpenBrowser.Size = new Size(118, 32);
        btnOpenBrowser.TabIndex = 5;
        btnOpenBrowser.Text = "Mở trình duyệt";
        btnOpenBrowser.UseVisualStyleBackColor = false;
        btnOpenBrowser.Click += btnOpenBrowser_Click;
        //
        // btnClose
        //
        btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClose.BackColor = Color.FromArgb(241, 245, 249);
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnClose.ForeColor = Color.FromArgb(30, 41, 59);
        btnClose.Location = new Point(806, 12);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(76, 32);
        btnClose.TabIndex = 6;
        btnClose.Text = "Đóng";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        //
        // pnlAttachments
        //
        pnlAttachments.BackColor = Color.FromArgb(248, 250, 252);
        pnlAttachments.BorderStyle = BorderStyle.FixedSingle;
        pnlAttachments.Controls.Add(flpAttachments);
        pnlAttachments.Controls.Add(lblAttachmentsTitle);
        pnlAttachments.Dock = DockStyle.Top;
        pnlAttachments.Location = new Point(0, 118);
        pnlAttachments.Name = "pnlAttachments";
        pnlAttachments.Padding = new Padding(14, 6, 14, 6);
        pnlAttachments.Size = new Size(900, 48);
        pnlAttachments.TabIndex = 1;
        pnlAttachments.Visible = false;
        //
        // lblAttachmentsTitle
        //
        lblAttachmentsTitle.Dock = DockStyle.Left;
        lblAttachmentsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAttachmentsTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblAttachmentsTitle.Location = new Point(14, 6);
        lblAttachmentsTitle.Name = "lblAttachmentsTitle";
        lblAttachmentsTitle.Size = new Size(106, 34);
        lblAttachmentsTitle.TabIndex = 0;
        lblAttachmentsTitle.Text = "Tệp đính kèm:";
        lblAttachmentsTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // flpAttachments
        //
        flpAttachments.AutoScroll = true;
        flpAttachments.Dock = DockStyle.Fill;
        flpAttachments.Location = new Point(120, 6);
        flpAttachments.Name = "flpAttachments";
        flpAttachments.Size = new Size(764, 34);
        flpAttachments.TabIndex = 1;
        flpAttachments.WrapContents = false;
        //
        // pnlBody
        //
        pnlBody.BackColor = Color.White;
        pnlBody.Controls.Add(txtFallbackBody);
        pnlBody.Controls.Add(webViewBody);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 166);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new Size(900, 484);
        pnlBody.TabIndex = 2;
        //
        // webViewBody
        //
        webViewBody.AllowExternalDrop = false;
        webViewBody.DefaultBackgroundColor = Color.White;
        webViewBody.Dock = DockStyle.Fill;
        webViewBody.Location = new Point(0, 0);
        webViewBody.Name = "webViewBody";
        webViewBody.Size = new Size(900, 484);
        webViewBody.TabIndex = 0;
        //
        // txtFallbackBody
        //
        txtFallbackBody.BackColor = Color.White;
        txtFallbackBody.BorderStyle = BorderStyle.None;
        txtFallbackBody.Dock = DockStyle.Fill;
        txtFallbackBody.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtFallbackBody.Location = new Point(0, 0);
        txtFallbackBody.Multiline = true;
        txtFallbackBody.Name = "txtFallbackBody";
        txtFallbackBody.ReadOnly = true;
        txtFallbackBody.ScrollBars = ScrollBars.Both;
        txtFallbackBody.Size = new Size(900, 484);
        txtFallbackBody.TabIndex = 1;
        txtFallbackBody.Visible = false;
        //
        // EmailDetailForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(900, 650);
        Controls.Add(pnlBody);
        Controls.Add(pnlAttachments);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(720, 460);
        Name = "EmailDetailForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đọc email";
        Load += EmailDetailForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlAttachments.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        pnlBody.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)webViewBody).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblFrom;
    private Label lblTo;
    private Label lblDate;
    private Label lblSubject;
    private Button btnReply;
    private Button btnOpenBrowser;
    private Button btnClose;
    private Panel pnlAttachments;
    private Label lblAttachmentsTitle;
    private FlowLayoutPanel flpAttachments;
    private Panel pnlBody;
    private WebView2 webViewBody;
    private TextBox txtFallbackBody;
}
