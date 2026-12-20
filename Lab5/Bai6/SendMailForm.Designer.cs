#nullable disable
namespace Lab5;

partial class SendMailForm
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
        lblFrom = new Label();
        txtFrom = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblTo = new Label();
        txtTo = new TextBox();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblBody = new Label();
        chkHtml = new CheckBox();
        txtBody = new TextBox();
        lblAttachment = new Label();
        txtAttachment = new TextBox();
        btnBrowse = new Button();
        btnClearAttachment = new Button();
        lblSendStatus = new Label();
        btnSend = new Button();
        SuspendLayout();
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblFrom.ForeColor = Color.FromArgb(30, 41, 59);
        lblFrom.Location = new Point(16, 18);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(37, 17);
        lblFrom.TabIndex = 0;
        lblFrom.Text = "From";
        //
        // txtFrom
        //
        txtFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtFrom.BackColor = Color.FromArgb(241, 245, 249);
        txtFrom.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtFrom.Location = new Point(102, 15);
        txtFrom.Name = "txtFrom";
        txtFrom.ReadOnly = true;
        txtFrom.Size = new Size(560, 24);
        txtFrom.TabIndex = 1;
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblName.ForeColor = Color.FromArgb(30, 41, 59);
        lblName.Location = new Point(16, 52);
        lblName.Name = "lblName";
        lblName.Size = new Size(41, 17);
        lblName.TabIndex = 2;
        lblName.Text = "Name";
        //
        // txtName
        //
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtName.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtName.Location = new Point(102, 49);
        txtName.Name = "txtName";
        txtName.PlaceholderText = "Tên hiển thị (không bắt buộc)";
        txtName.Size = new Size(560, 24);
        txtName.TabIndex = 3;
        //
        // lblTo
        //
        lblTo.AutoSize = true;
        lblTo.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblTo.ForeColor = Color.FromArgb(30, 41, 59);
        lblTo.Location = new Point(16, 86);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(21, 17);
        lblTo.TabIndex = 4;
        lblTo.Text = "To";
        //
        // txtTo
        //
        txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTo.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtTo.Location = new Point(102, 83);
        txtTo.Name = "txtTo";
        txtTo.PlaceholderText = "email1@gmail.com, email2@gmail.com";
        txtTo.Size = new Size(560, 24);
        txtTo.TabIndex = 5;
        //
        // lblSubject
        //
        lblSubject.AutoSize = true;
        lblSubject.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblSubject.ForeColor = Color.FromArgb(30, 41, 59);
        lblSubject.Location = new Point(16, 120);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(49, 17);
        lblSubject.TabIndex = 6;
        lblSubject.Text = "Subject";
        //
        // txtSubject
        //
        txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSubject.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        txtSubject.Location = new Point(102, 117);
        txtSubject.Name = "txtSubject";
        txtSubject.Size = new Size(560, 24);
        txtSubject.TabIndex = 7;
        //
        // lblBody
        //
        lblBody.AutoSize = true;
        lblBody.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblBody.ForeColor = Color.FromArgb(30, 41, 59);
        lblBody.Location = new Point(16, 156);
        lblBody.Name = "lblBody";
        lblBody.Size = new Size(36, 17);
        lblBody.TabIndex = 8;
        lblBody.Text = "Body";
        //
        // chkHtml
        //
        chkHtml.AutoSize = true;
        chkHtml.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        chkHtml.ForeColor = Color.FromArgb(30, 41, 59);
        chkHtml.Location = new Point(102, 154);
        chkHtml.Name = "chkHtml";
        chkHtml.Size = new Size(60, 21);
        chkHtml.TabIndex = 9;
        chkHtml.Text = "HTML";
        chkHtml.UseVisualStyleBackColor = true;
        //
        // txtBody
        //
        txtBody.AcceptsReturn = true;
        txtBody.AcceptsTab = true;
        txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtBody.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        txtBody.Location = new Point(102, 181);
        txtBody.Multiline = true;
        txtBody.Name = "txtBody";
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Size = new Size(560, 260);
        txtBody.TabIndex = 10;
        //
        // lblAttachment
        //
        lblAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAttachment.AutoSize = true;
        lblAttachment.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        lblAttachment.ForeColor = Color.FromArgb(30, 41, 59);
        lblAttachment.Location = new Point(16, 456);
        lblAttachment.Name = "lblAttachment";
        lblAttachment.Size = new Size(71, 17);
        lblAttachment.TabIndex = 11;
        lblAttachment.Text = "Attachment";
        //
        // txtAttachment
        //
        txtAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtAttachment.BackColor = Color.FromArgb(241, 245, 249);
        txtAttachment.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        txtAttachment.Location = new Point(102, 453);
        txtAttachment.Name = "txtAttachment";
        txtAttachment.PlaceholderText = "Chưa chọn tệp đính kèm";
        txtAttachment.ReadOnly = true;
        txtAttachment.Size = new Size(398, 23);
        txtAttachment.TabIndex = 12;
        //
        // btnBrowse
        //
        btnBrowse.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnBrowse.BackColor = Color.FromArgb(241, 245, 249);
        btnBrowse.Cursor = Cursors.Hand;
        btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnBrowse.FlatStyle = FlatStyle.Flat;
        btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnBrowse.ForeColor = Color.FromArgb(30, 41, 59);
        btnBrowse.Location = new Point(508, 451);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(86, 27);
        btnBrowse.TabIndex = 13;
        btnBrowse.Text = "Browse...";
        btnBrowse.UseVisualStyleBackColor = false;
        btnBrowse.Click += btnBrowse_Click;
        //
        // btnClearAttachment
        //
        btnClearAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClearAttachment.BackColor = Color.FromArgb(254, 242, 242);
        btnClearAttachment.Cursor = Cursors.Hand;
        btnClearAttachment.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
        btnClearAttachment.FlatStyle = FlatStyle.Flat;
        btnClearAttachment.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        btnClearAttachment.ForeColor = Color.FromArgb(185, 28, 28);
        btnClearAttachment.Location = new Point(600, 451);
        btnClearAttachment.Name = "btnClearAttachment";
        btnClearAttachment.Size = new Size(62, 27);
        btnClearAttachment.TabIndex = 14;
        btnClearAttachment.Text = "Xóa";
        btnClearAttachment.UseVisualStyleBackColor = false;
        btnClearAttachment.Click += btnClearAttachment_Click;
        //
        // lblSendStatus
        //
        lblSendStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblSendStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblSendStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblSendStatus.Location = new Point(16, 496);
        lblSendStatus.Name = "lblSendStatus";
        lblSendStatus.Size = new Size(510, 22);
        lblSendStatus.TabIndex = 15;
        //
        // btnSend
        //
        btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSend.BackColor = Color.FromArgb(30, 64, 175);
        btnSend.Cursor = Cursors.Hand;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSend.ForeColor = Color.White;
        btnSend.Location = new Point(548, 490);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(114, 34);
        btnSend.TabIndex = 16;
        btnSend.Text = "Send";
        btnSend.UseVisualStyleBackColor = false;
        btnSend.Click += btnSend_Click;
        //
        // SendMailForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(680, 540);
        Controls.Add(btnSend);
        Controls.Add(lblSendStatus);
        Controls.Add(btnClearAttachment);
        Controls.Add(btnBrowse);
        Controls.Add(txtAttachment);
        Controls.Add(lblAttachment);
        Controls.Add(txtBody);
        Controls.Add(chkHtml);
        Controls.Add(lblBody);
        Controls.Add(txtSubject);
        Controls.Add(lblSubject);
        Controls.Add(txtTo);
        Controls.Add(lblTo);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(txtFrom);
        Controls.Add(lblFrom);
        MinimumSize = new Size(560, 420);
        Name = "SendMailForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Send Mail";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblFrom;
    private TextBox txtFrom;
    private Label lblName;
    private TextBox txtName;
    private Label lblTo;
    private TextBox txtTo;
    private Label lblSubject;
    private TextBox txtSubject;
    private Label lblBody;
    private CheckBox chkHtml;
    private TextBox txtBody;
    private Label lblAttachment;
    private TextBox txtAttachment;
    private Button btnBrowse;
    private Button btnClearAttachment;
    private Label lblSendStatus;
    private Button btnSend;
}
