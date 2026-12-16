using MailKit;
using MailKit.Net.Imap;
using MimeKit;

namespace lab5_bai1_2
{
    public partial class Bai2 : Form
    {
        private const string ImapHost = "imap.gmail.com";
        private const int ImapPort = 993;
        private const int DefaultMessageLimit = 25;

        public Bai2()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string appPassword = txtPassword.Text.Replace(" ", "").Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(appPassword))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Email và App Password.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "LOADING...";
            lvEmails.Items.Clear();

            try
            {
                using var client = new ImapClient();
                await client.ConnectAsync(ImapHost, ImapPort, true);
                await client.AuthenticateAsync(email, appPassword);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                lblTotalCount.Text = inbox.Count.ToString();
                lblRecentCount.Text = inbox.Recent.ToString();

                int startIndex = inbox.Count - 1;
                int endIndex = Math.Max(0, inbox.Count - DefaultMessageLimit);

                var items = new List<ListViewItem>();
                for (int i = startIndex; i >= endIndex; i--)
                {
                    MimeMessage message = await inbox.GetMessageAsync(i);

                    var item = new ListViewItem(message.Subject ?? "(Không có tiêu đề)");
                    item.SubItems.Add(message.From.ToString());
                    item.SubItems.Add(message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss"));
                    item.Tag = message;
                    items.Add(item);
                }

                lvEmails.BeginUpdate();
                lvEmails.Items.AddRange(items.ToArray());
                lvEmails.EndUpdate();

                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đăng nhập hoặc tải email thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "LOGIN";
            }
        }

        private void lvEmails_DoubleClick(object? sender, EventArgs e)
        {
            if (lvEmails.SelectedItems.Count == 0)
            {
                return;
            }

            if (lvEmails.SelectedItems[0].Tag is not MimeMessage message)
            {
                return;
            }

            string content = !string.IsNullOrEmpty(message.TextBody)
                ? message.TextBody
                : (message.HtmlBody ?? "(Không có nội dung)");

            using var detailForm = new Form
            {
                Text = message.Subject ?? "(Không có tiêu đề)",
                Size = new Size(650, 450),
                StartPosition = FormStartPosition.CenterParent
            };

            var txtDetail = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9.5F),
                Text = $"From: {message.From}\r\n" +
                       $"To: {message.To}\r\n" +
                       $"Date: {message.Date.LocalDateTime:dd/MM/yyyy HH:mm:ss}\r\n" +
                       $"Subject: {message.Subject}\r\n" +
                       new string('-', 60) + "\r\n\r\n" +
                       content.Replace("\r\n", "\n").Replace("\n", "\r\n")
            };
            txtDetail.SelectionStart = 0;
            txtDetail.SelectionLength = 0;

            detailForm.Controls.Add(txtDetail);
            detailForm.ShowDialog(this);
        }

        private void Bai2_Load(object sender, EventArgs e)
        {

        }
    }
}

