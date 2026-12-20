using MimeKit;

namespace Lab5;

public partial class SendMailForm : Form
{
    private readonly EmailClientService _emailService;
    private readonly MimeMessage? _replyToMessage;
    private readonly List<string> _attachmentPaths = new();

    public SendMailForm(EmailClientService emailService, MimeMessage? replyToMessage = null)
    {
        InitializeComponent();
        _emailService = emailService;
        _replyToMessage = replyToMessage;

        txtFrom.Text = _emailService.CurrentAccount?.Email ?? string.Empty;

        if (_replyToMessage != null)
        {
            Text = "Reply Mail";
            txtTo.Text = EmailHtmlHelper.GetReplyAddress(_replyToMessage);
            txtSubject.Text = EmailHtmlHelper.BuildReplySubject(_replyToMessage.Subject);
            txtBody.Text = EmailHtmlHelper.BuildReplyQuote(_replyToMessage, isHtml: false);
            txtBody.SelectionStart = 0;
            txtBody.SelectionLength = 0;
            ActiveControl = txtBody;
        }
        else
        {
            Text = "Send Mail";
            ActiveControl = txtTo;
        }
    }

    private void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Filter = "Tất cả tệp (*.*)|*.*",
            Multiselect = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (string filePath in dialog.FileNames)
        {
            if (!_attachmentPaths.Contains(filePath, StringComparer.OrdinalIgnoreCase))
            {
                _attachmentPaths.Add(filePath);
            }
        }

        UpdateAttachmentText();
    }

    private void btnClearAttachment_Click(object? sender, EventArgs e)
    {
        _attachmentPaths.Clear();
        UpdateAttachmentText();
    }

    private void UpdateAttachmentText()
    {
        txtAttachment.Text = string.Join("; ", _attachmentPaths);
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string toRaw = txtTo.Text.Trim();
        if (string.IsNullOrWhiteSpace(toRaw))
        {
            MessageBox.Show(
                "Vui lòng nhập ít nhất một địa chỉ email người nhận (To).",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtTo.Focus();
            return;
        }

        try
        {
            var parsed = EmailClientService.ParseRecipients(toRaw);
            if (parsed.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng nhập địa chỉ email người nhận hợp lệ.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTo.Focus();
                return;
            }
        }
        catch (FormatException ex)
        {
            MessageBox.Show(ex.Message, "Lỗi định dạng email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTo.Focus();
            return;
        }

        foreach (string path in _attachmentPaths)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show(
                    $"Tệp đính kèm không còn tồn tại:\n{path}",
                    "Lỗi tệp đính kèm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
        }

        var request = new OutgoingEmailRequest
        {
            DisplayName = txtName.Text.Trim(),
            ToRaw = toRaw,
            Subject = txtSubject.Text.Trim(),
            Body = txtBody.Text,
            IsHtml = chkHtml.Checked,
            AttachmentPaths = new List<string>(_attachmentPaths)
        };

        if (_replyToMessage != null)
        {
            if (!string.IsNullOrWhiteSpace(_replyToMessage.MessageId))
            {
                request.InReplyTo = _replyToMessage.MessageId;
            }

            foreach (string refId in _replyToMessage.References)
            {
                request.References.Add(refId);
            }

            if (!string.IsNullOrWhiteSpace(_replyToMessage.MessageId) &&
                !request.References.Contains(_replyToMessage.MessageId, StringComparer.OrdinalIgnoreCase))
            {
                request.References.Add(_replyToMessage.MessageId);
            }
        }

        SetSendingState(true);
        try
        {
            await _emailService.SendEmailAsync(request);
            MessageBox.Show(
                "Gửi email thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblSendStatus.Text = "Gửi thất bại";
            MessageBox.Show(
                $"Gửi email thất bại:\n{ex.Message}",
                "Lỗi gửi mail",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            SetSendingState(false);
        }
    }

    private void SetSendingState(bool sending)
    {
        btnSend.Enabled = !sending;
        btnSend.Text = sending ? "Sending..." : "Send";
        btnBrowse.Enabled = !sending;
        btnClearAttachment.Enabled = !sending;
        txtName.Enabled = !sending;
        txtTo.Enabled = !sending;
        txtSubject.Enabled = !sending;
        txtBody.Enabled = !sending;
        chkHtml.Enabled = !sending;
        Cursor = sending ? Cursors.WaitCursor : Cursors.Default;
        lblSendStatus.Text = sending ? "Đang gửi email qua SMTP..." : lblSendStatus.Text;
    }
}
