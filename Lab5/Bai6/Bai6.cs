using MimeKit;

namespace Lab5;

public partial class Bai6 : Form
{
    private const int PageSize = 20;

    private readonly EmailClientService _emailService = new();
    private readonly List<EmailSummaryItem> _loadedSummaries = new();
    private readonly Font _regularRowFont;
    private readonly Font _unreadRowFont;

    private bool _suppressFolderChange;
    private bool _isBusy;
    private int _nextEndIndex = -1;
    private int _totalFolderCount;
    private string _currentFolderFullName = "INBOX";

    public Bai6()
    {
        InitializeComponent();
        _regularRowFont = new Font(lvEmails.Font, FontStyle.Regular);
        _unreadRowFont = new Font(lvEmails.Font, FontStyle.Bold);
        AcceptButton = btnLogin;
        SetLoggedInState(false);
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = EmailClientService.NormalizePassword(txtPassword.Text);
        string imapHost = txtImapHost.Text.Trim();
        string smtpHost = txtSmtpHost.Text.Trim();
        int imapPort = (int)nudImapPort.Value;
        int smtpPort = (int)nudSmtpPort.Value;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(
                "Vui lòng nhập đầy đủ Tài khoản email và Mật khẩu (App Password nếu dùng Gmail).",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!MailboxAddress.TryParse(email, out _))
        {
            MessageBox.Show(
                "Địa chỉ email không hợp lệ.",
                "Lỗi định dạng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(imapHost) || string.IsNullOrWhiteSpace(smtpHost))
        {
            MessageBox.Show(
                "Vui lòng nhập đầy đủ địa chỉ máy chủ IMAP và SMTP.",
                "Thiếu cấu hình",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        SetBusy(true, "Đang đăng nhập và tải danh sách thư mục...");
        try
        {
            var config = new EmailAccountConfig
            {
                Email = email,
                Password = password,
                ImapHost = imapHost,
                ImapPort = imapPort,
                SmtpHost = smtpHost,
                SmtpPort = smtpPort
            };

            await _emailService.LoginAsync(config);
            var folders = await _emailService.GetFoldersAsync();

            _suppressFolderChange = true;
            try
            {
                cboFolder.Items.Clear();
                foreach (var folder in folders)
                {
                    cboFolder.Items.Add(folder);
                }

                if (cboFolder.Items.Count > 0)
                {
                    cboFolder.SelectedIndex = 0;
                    _currentFolderFullName = ((EmailFolderInfo)cboFolder.SelectedItem!).FullName;
                }
            }
            finally
            {
                _suppressFolderChange = false;
            }

            SetLoggedInState(true);
            await LoadFolderPageCoreAsync(_currentFolderFullName, append: false);
        }
        catch (Exception ex)
        {
            SetLoggedInState(false);
            lblStatus.Text = "Đăng nhập thất bại";

            string details = FormatExceptionDetails(ex);
            string hint = ex is MailKit.Security.AuthenticationException
                ? "\n\nLưu ý: Nếu dùng Gmail, hãy sử dụng App Password (16 ký tự) thay cho mật khẩu tài khoản Google."
                : (ex is IOException || ex is System.Net.Sockets.SocketException
                    ? "\n\nLưu ý: Kết nối mạng hoặc SSL/TLS bị ngắt đột ngột. Vui lòng kiểm tra mạng, VPN/tường lửa hoặc thử đăng nhập lại."
                    : string.Empty);

            MessageBox.Show(
                this,
                $"Không thể đăng nhập vào máy chủ email:\n{details}{hint}",
                "Lỗi đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false, lblStatus.Text);
        }
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        if (!_emailService.IsLoggedIn)
        {
            return;
        }

        _emailService.ClearCache();
        await LoadFolderPageAsync(_currentFolderFullName, append: false);
    }

    private async void btnLoadMore_Click(object? sender, EventArgs e)
    {
        if (!_emailService.IsLoggedIn || _nextEndIndex < 0)
        {
            return;
        }

        await LoadFolderPageAsync(_currentFolderFullName, append: true);
    }

    private async void cboFolder_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressFolderChange || !_emailService.IsLoggedIn)
        {
            return;
        }

        if (cboFolder.SelectedItem is EmailFolderInfo folder)
        {
            _currentFolderFullName = folder.FullName;
            await LoadFolderPageAsync(_currentFolderFullName, append: false);
        }
    }

    private async Task LoadFolderPageAsync(string folderFullName, bool append)
    {
        if (_isBusy)
        {
            return;
        }

        SetBusy(true, append ? "Đang tải thêm email..." : $"Đang tải danh sách email ({folderFullName})...");
        try
        {
            await LoadFolderPageCoreAsync(folderFullName, append);
        }
        finally
        {
            SetBusy(false, lblStatus.Text);
        }
    }

    private async Task LoadFolderPageCoreAsync(string folderFullName, bool append)
    {
        int? endIndex = append ? _nextEndIndex : null;
        lblStatus.Text = append ? "Đang tải thêm email..." : $"Đang tải danh sách email ({folderFullName})...";

        try
        {
            EmailPageResult page = await _emailService.FetchMessagesPageAsync(folderFullName, endIndex, PageSize);

            if (!append)
            {
                _loadedSummaries.Clear();
            }

            _loadedSummaries.AddRange(page.Items);
            _totalFolderCount = page.TotalCount;
            _nextEndIndex = page.NextEndIndex;

            ApplySearchFilter();
            UpdateStatusText();
            btnLoadMore.Enabled = _nextEndIndex >= 0;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Lỗi khi tải email";
            MessageBox.Show(
                this,
                $"Không thể tải danh sách email:\n{FormatExceptionDetails(ex)}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplySearchFilter();
        if (_emailService.IsLoggedIn)
        {
            UpdateStatusText();
        }
    }

    private void ApplySearchFilter()
    {
        string keyword = txtSearch.Text.Trim();
        IEnumerable<EmailSummaryItem> filtered = _loadedSummaries;

        if (!string.IsNullOrEmpty(keyword))
        {
            filtered = _loadedSummaries.Where(item =>
                item.From.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                item.Subject.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        lvEmails.BeginUpdate();
        try
        {
            lvEmails.Items.Clear();
            foreach (var summary in filtered)
            {
                string displaySubject = summary.HasAttachments
                    ? $"[Đính kèm] {summary.Subject}"
                    : summary.Subject;

                string dateText = summary.DateLocal == DateTime.MinValue
                    ? string.Empty
                    : summary.DateLocal.ToString("dd/MM/yyyy HH:mm:ss");

                var row = new ListViewItem((summary.Index + 1).ToString())
                {
                    Tag = summary,
                    Font = summary.IsSeen ? _regularRowFont : _unreadRowFont,
                    ForeColor = summary.IsSeen ? Color.FromArgb(51, 65, 85) : Color.FromArgb(15, 23, 42)
                };
                row.SubItems.Add(summary.From);
                row.SubItems.Add(displaySubject);
                row.SubItems.Add(dateText);
                lvEmails.Items.Add(row);
            }
        }
        finally
        {
            lvEmails.EndUpdate();
        }

        UpdateSelectionButtons();
    }

    private void lvEmails_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateSelectionButtons();
    }

    private async void lvEmails_DoubleClick(object? sender, EventArgs e)
    {
        await OpenSelectedEmailAsync();
    }

    private async void lvEmails_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await OpenSelectedEmailAsync();
        }
    }

    private async void btnRead_Click(object? sender, EventArgs e)
    {
        await OpenSelectedEmailAsync();
    }

    private async Task OpenSelectedEmailAsync()
    {
        if (_isBusy || lvEmails.SelectedItems.Count == 0)
        {
            return;
        }

        ListViewItem selectedRow = lvEmails.SelectedItems[0];
        if (selectedRow.Tag is not EmailSummaryItem summary)
        {
            return;
        }

        SetBusy(true, "Đang tải nội dung email...");
        try
        {
            MimeMessage message = await _emailService.GetMessageAsync(
                summary.FolderFullName,
                summary.UniqueId,
                markAsSeen: true);

            summary.IsSeen = true;
            selectedRow.Font = _regularRowFont;
            selectedRow.ForeColor = Color.FromArgb(51, 65, 85);

            UpdateStatusText();
            SetBusy(false, lblStatus.Text);

            using var detailForm = new EmailDetailForm(message, _emailService);
            detailForm.ShowDialog(this);
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Không thể mở email";
            MessageBox.Show(
                this,
                $"Lỗi khi đọc nội dung email:\n{FormatExceptionDetails(ex)}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (_isBusy)
            {
                SetBusy(false, lblStatus.Text);
            }
        }
    }

    private async void btnReply_Click(object? sender, EventArgs e)
    {
        if (_isBusy || lvEmails.SelectedItems.Count == 0)
        {
            return;
        }

        if (lvEmails.SelectedItems[0].Tag is not EmailSummaryItem summary)
        {
            return;
        }

        SetBusy(true, "Đang tải email gốc để trả lời...");
        try
        {
            MimeMessage message = await _emailService.GetMessageAsync(
                summary.FolderFullName,
                summary.UniqueId,
                markAsSeen: false);

            UpdateStatusText();
            SetBusy(false, lblStatus.Text);
            using var sendForm = new SendMailForm(_emailService, message);
            sendForm.ShowDialog(this);
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Không thể mở cửa sổ trả lời";
            MessageBox.Show(
                this,
                $"Lỗi khi tải email để trả lời:\n{FormatExceptionDetails(ex)}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (_isBusy)
            {
                SetBusy(false, lblStatus.Text);
            }
        }
    }

    private void btnSendMail_Click(object? sender, EventArgs e)
    {
        if (!_emailService.IsLoggedIn)
        {
            return;
        }

        using var sendForm = new SendMailForm(_emailService);
        sendForm.ShowDialog(this);
    }

    private async void btnLogout_Click(object? sender, EventArgs e)
    {
        SetBusy(true, "Đang đăng xuất...");
        try
        {
            await _emailService.LogoutAsync();
            _loadedSummaries.Clear();
            _nextEndIndex = -1;
            _totalFolderCount = 0;
            _currentFolderFullName = "INBOX";

            lvEmails.Items.Clear();
            txtSearch.Clear();
            txtPassword.Clear();

            _suppressFolderChange = true;
            try
            {
                cboFolder.Items.Clear();
            }
            finally
            {
                _suppressFolderChange = false;
            }

            SetLoggedInState(false);
            lblStatus.Text = "Đã đăng xuất";
        }
        finally
        {
            SetBusy(false, lblStatus.Text);
        }
    }

    private void SetLoggedInState(bool loggedIn)
    {
        txtEmail.Enabled = !loggedIn;
        txtPassword.Enabled = !loggedIn;
        grpSettings.Enabled = !loggedIn;

        btnLogin.Visible = !loggedIn;
        btnSendMail.Visible = loggedIn;
        btnRefresh.Visible = loggedIn;
        btnLogout.Visible = loggedIn;

        pnlToolbar.Enabled = loggedIn;
        AcceptButton = loggedIn ? null : btnLogin;

        if (!loggedIn)
        {
            btnLoadMore.Enabled = false;
            btnRead.Enabled = false;
            btnReply.Enabled = false;
        }
        else
        {
            UpdateSelectionButtons();
        }
    }

    private void SetBusy(bool busy, string? statusText)
    {
        _isBusy = busy;
        lblStatus.Text = statusText ?? string.Empty;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

        btnLogin.Enabled = !busy;
        btnSendMail.Enabled = !busy;
        btnRefresh.Enabled = !busy;
        btnLogout.Enabled = !busy;
        cboFolder.Enabled = !busy && _emailService.IsLoggedIn;
        btnLoadMore.Enabled = !busy && _emailService.IsLoggedIn && _nextEndIndex >= 0;

        UpdateSelectionButtons();
    }

    private void UpdateSelectionButtons()
    {
        bool canAct = !_isBusy && _emailService.IsLoggedIn && lvEmails.SelectedItems.Count > 0;
        btnRead.Enabled = canAct;
        btnReply.Enabled = canAct;
    }

    private void UpdateStatusText()
    {
        string account = _emailService.CurrentAccount?.Email ?? string.Empty;
        string folderName = (cboFolder.SelectedItem as EmailFolderInfo)?.DisplayName ?? _currentFolderFullName;
        int shown = lvEmails.Items.Count;
        int loaded = _loadedSummaries.Count;

        lblStatus.Text = string.IsNullOrWhiteSpace(txtSearch.Text)
            ? $"Đã đăng nhập: {account} | {folderName} | Đang hiển thị {loaded}/{_totalFolderCount} email"
            : $"Đã đăng nhập: {account} | {folderName} | Lọc: {shown}/{loaded} email đã tải (tổng {_totalFolderCount})";
    }

    private static string FormatExceptionDetails(Exception ex)
    {
        var messages = new List<string>();
        Exception? current = ex;
        while (current != null)
        {
            if (!string.IsNullOrWhiteSpace(current.Message) &&
                !messages.Contains(current.Message, StringComparer.Ordinal))
            {
                messages.Add(current.Message);
            }

            current = current.InnerException;
        }

        return messages.Count == 0 ? ex.GetType().Name : string.Join("\n→ ", messages);
    }

    private void Bai6_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _emailService.Dispose();
        _regularRowFont.Dispose();
        _unreadRowFont.Dispose();
    }
}
