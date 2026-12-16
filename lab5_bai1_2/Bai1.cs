using MailKit;
using MailKit.Net.Smtp;
using MimeKit;

namespace lab5_bai1_2
{
    public partial class Bai1 : Form
    {
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 465;

        public Bai1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Replace(" ", "").Trim();
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtBody.Text;

            if (string.IsNullOrWhiteSpace(fromEmail) ||
                string.IsNullOrWhiteSpace(appPassword) ||
                string.IsNullOrWhiteSpace(toEmail))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Email người gửi (From), App Password và Email người nhận (To).",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!MailboxAddress.TryParse(fromEmail, out var fromAddress))
            {
                MessageBox.Show("Địa chỉ email người gửi (From) không hợp lệ.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!MailboxAddress.TryParse(toEmail, out var toAddress))
            {
                MessageBox.Show("Địa chỉ email người nhận (To) không hợp lệ.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            btnSend.Text = "SENDING...";

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("", fromAddress.Address));
                message.To.Add(new MailboxAddress("", toAddress.Address));
                message.Subject = subject;
                message.Body = new TextPart("plain")
                {
                    Text = body
                };

                using var client = new SmtpClient();
                await client.ConnectAsync(SmtpHost, SmtpPort, true);
                await client.AuthenticateAsync(fromAddress.Address, appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gửi email thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "SEND";
            }
        }
    }
}
