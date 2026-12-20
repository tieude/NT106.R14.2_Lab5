using System.Diagnostics;
using System.Text;
using Microsoft.Web.WebView2.Core;
using MimeKit;

namespace Lab5;

public partial class EmailDetailForm : Form
{
    private readonly MimeMessage _message;
    private readonly EmailClientService _emailService;
    private readonly string _renderedHtml;

    public EmailDetailForm(MimeMessage message, EmailClientService emailService)
    {
        InitializeComponent();
        _message = message;
        _emailService = emailService;
        _renderedHtml = EmailHtmlHelper.BuildReadableHtml(message);

        string subject = string.IsNullOrWhiteSpace(message.Subject)
            ? "(Không có tiêu đề)"
            : message.Subject;

        Text = subject;
        lblFrom.Text = $"From: {message.From}";
        lblTo.Text = $"To: {message.To}";
        lblDate.Text = $"Date: {message.Date.LocalDateTime:dd/MM/yyyy HH:mm:ss}";
        lblSubject.Text = subject;

        PopulateAttachments();
    }

    private void PopulateAttachments()
    {
        var attachments = _message.Attachments.ToList();
        if (attachments.Count == 0)
        {
            pnlAttachments.Visible = false;
            return;
        }

        pnlAttachments.Visible = true;
        flpAttachments.Controls.Clear();

        foreach (MimeEntity attachment in attachments)
        {
            string fileName = attachment.ContentDisposition?.FileName
                ?? attachment.ContentType.Name
                ?? "attachment.bin";

            var btn = new Button
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.FromArgb(239, 246, 255),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Regular),
                ForeColor = Color.FromArgb(30, 64, 175),
                Margin = new Padding(0, 3, 8, 3),
                Padding = new Padding(8, 2, 8, 2),
                Text = fileName,
                Tag = attachment
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btn.Click += AttachmentButton_Click;
            flpAttachments.Controls.Add(btn);
        }
    }

    private void AttachmentButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: MimeEntity entity } btn)
        {
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            FileName = btn.Text,
            Filter = "Tất cả tệp (*.*)|*.*"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var stream = File.Create(saveDialog.FileName);
            if (entity is MessagePart { Message: not null } messagePart)
            {
                messagePart.Message.WriteTo(stream);
            }
            else if (entity is MimePart { Content: not null } mimePart)
            {
                mimePart.Content.DecodeTo(stream);
            }

            MessageBox.Show(
                $"Đã lưu tệp đính kèm tại:\n{saveDialog.FileName}",
                "Tải xuống thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể lưu tệp đính kèm:\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void EmailDetailForm_Load(object? sender, EventArgs e)
    {
        try
        {
            string userDataFolder = Path.Combine(Path.GetTempPath(), "NT106_Lab5_Bai6_WebView2");
            try
            {
                CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await webViewBody.EnsureCoreWebView2Async(env);
            }
            catch
            {
                await webViewBody.EnsureCoreWebView2Async();
            }

            webViewBody.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
            webViewBody.NavigateToString(_renderedHtml);
        }
        catch
        {
            webViewBody.Visible = false;
            txtFallbackBody.Visible = true;
            txtFallbackBody.Text = EmailHtmlHelper.GetPlainTextFallback(_message);
            txtFallbackBody.SelectionStart = 0;
            txtFallbackBody.SelectionLength = 0;
        }
    }

    private static void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.Uri))
        {
            return;
        }

        if (e.Uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            e.Uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            e.Cancel = true;
            try
            {
                Process.Start(new ProcessStartInfo(e.Uri) { UseShellExecute = true });
            }
            catch
            {
                // Bỏ qua nếu không mở được trình duyệt mặc định.
            }
        }
    }

    private void btnReply_Click(object? sender, EventArgs e)
    {
        using var sendForm = new SendMailForm(_emailService, _message);
        sendForm.ShowDialog(this);
    }

    private void btnOpenBrowser_Click(object? sender, EventArgs e)
    {
        try
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"nt106_lab5_mail_{Guid.NewGuid():N}.html");
            File.WriteAllText(tempFile, _renderedHtml, Encoding.UTF8);
            Process.Start(new ProcessStartInfo(tempFile) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể mở bằng trình duyệt:\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
