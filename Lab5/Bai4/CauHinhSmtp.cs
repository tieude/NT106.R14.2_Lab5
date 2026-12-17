using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Lab5;

public partial class CauHinhSmtp : Form
{
    private readonly SmtpConfig _config;

    public CauHinhSmtp(SmtpConfig config)
    {
        InitializeComponent();
        _config = config;
        LoadConfigToControls();
    }

    private void LoadConfigToControls()
    {
        txtHost.Text = string.IsNullOrWhiteSpace(_config.Host) ? "smtp.gmail.com" : _config.Host;
        numPort.Value = _config.Port is >= 1 and <= 65535 ? _config.Port : 465;
        chkSsl.Checked = _config.UseSsl;
        txtSenderName.Text = _config.SenderDisplayName;
        txtSenderEmail.Text = _config.SenderEmail;
        txtAppPassword.Text = _config.AppPassword;
        txtDefaultSlogan.Text = _config.DefaultSlogan;
    }

    private SmtpConfig BuildConfigFromControls() => new()
    {
        Host = txtHost.Text.Trim(),
        Port = (int)numPort.Value,
        UseSsl = chkSsl.Checked,
        SenderDisplayName = txtSenderName.Text.Trim(),
        SenderEmail = txtSenderEmail.Text.Trim(),
        AppPassword = EmailTicketService.NormalizePassword(txtAppPassword.Text),
        DefaultSlogan = txtDefaultSlogan.Text.Trim()
    };

    private bool ValidateInputs(SmtpConfig candidate)
    {
        if (string.IsNullOrWhiteSpace(candidate.Host))
        {
            MessageBox.Show("Vui lòng nhập địa chỉ SMTP Host (ví dụ: smtp.gmail.com).", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHost.Focus();
            return false;
        }

        if (!EmailTicketService.IsValidEmail(candidate.SenderEmail))
        {
            MessageBox.Show("Email người gửi không hợp lệ.", "Sai định dạng Email",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSenderEmail.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(candidate.AppPassword))
        {
            MessageBox.Show("Vui lòng nhập App Password (mật khẩu ứng dụng 16 ký tự từ Google).", "Thiếu mật khẩu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtAppPassword.Focus();
            return false;
        }

        return true;
    }

    private async void btnTestConnection_Click(object? sender, EventArgs e)
    {
        SmtpConfig candidate = BuildConfigFromControls();
        if (!ValidateInputs(candidate)) return;

        btnTestConnection.Enabled = false;
        btnSave.Enabled = false;
        btnTestConnection.Text = "Đang kiểm tra...";

        try
        {
            await EmailTicketService.TestConnectionAsync(candidate);
            MessageBox.Show("Kết nối và xác thực SMTP thành công!", "Kiểm tra SMTP",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kết nối SMTP thất bại:\n{ex.Message}", "Lỗi SMTP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnTestConnection.Text = "Kiểm tra kết nối";
            btnTestConnection.Enabled = true;
            btnSave.Enabled = true;
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        SmtpConfig candidate = BuildConfigFromControls();
        if (!ValidateInputs(candidate)) return;

        _config.Host = candidate.Host;
        _config.Port = candidate.Port;
        _config.UseSsl = candidate.UseSsl;
        _config.SenderDisplayName = string.IsNullOrWhiteSpace(candidate.SenderDisplayName)
            ? "Beta Cinemas - Phòng Vé NT106"
            : candidate.SenderDisplayName;
        _config.SenderEmail = candidate.SenderEmail;
        _config.AppPassword = candidate.AppPassword;
        _config.DefaultSlogan = string.IsNullOrWhiteSpace(candidate.DefaultSlogan)
            ? "Beta Cinemas - Chúc quý khách xem phim vui vẻ!"
            : candidate.DefaultSlogan;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtAppPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void lnkAppPasswordGuide_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("https://myaccount.google.com/apppasswords")
            {
                UseShellExecute = true
            });
        }
        catch
        {
            MessageBox.Show(
                "Truy cập https://myaccount.google.com/apppasswords (đã bật xác minh 2 bước) để tạo App Password 16 ký tự.",
                "Hướng dẫn Gmail App Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
