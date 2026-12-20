using System.Net.Sockets;
using System.Security.Authentication;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Lab5;

public sealed class EmailClientService : IDisposable
{
    private readonly SemaphoreSlim _imapLock = new(1, 1);
    private readonly Dictionary<string, MimeMessage> _messageCache = new();
    private ImapClient? _imapClient;
    private EmailAccountConfig? _currentAccount;
    private bool _disposed;

    public EmailAccountConfig? CurrentAccount => _currentAccount;
    public bool IsLoggedIn => _currentAccount != null;

    public static string NormalizePassword(string? password) =>
        (password ?? string.Empty).Replace(" ", string.Empty).Trim();

    public static SecureSocketOptions ResolveImapSocketOptions(int port) => port switch
    {
        993 => SecureSocketOptions.SslOnConnect,
        143 => SecureSocketOptions.StartTlsWhenAvailable,
        _ => SecureSocketOptions.Auto
    };

    public static SecureSocketOptions ResolveSmtpSocketOptions(int port) => port switch
    {
        465 => SecureSocketOptions.SslOnConnect,
        587 => SecureSocketOptions.StartTls,
        25 => SecureSocketOptions.StartTlsWhenAvailable,
        _ => SecureSocketOptions.Auto
    };

    private static async Task<ImapClient> CreateAndAuthenticateImapClientAsync(
        EmailAccountConfig config,
        CancellationToken ct)
    {
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var client = new ImapClient
            {
                Timeout = 45000,
                CheckCertificateRevocation = false
            };

            if (attempt == 1)
            {
                client.SslProtocols = SslProtocols.Tls12;
            }

            try
            {
                await client.ConnectAsync(
                    config.ImapHost.Trim(),
                    config.ImapPort,
                    ResolveImapSocketOptions(config.ImapPort),
                    ct).ConfigureAwait(false);

                await client.AuthenticateAsync(
                    config.Email.Trim(),
                    NormalizePassword(config.Password),
                    ct).ConfigureAwait(false);

                return client;
            }
            catch (Exception ex) when (attempt == 0 &&
                (ex is IOException || ex is SocketException || ex is ImapProtocolException))
            {
                client.Dispose();
                await Task.Delay(400, ct).ConfigureAwait(false);
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }

        throw new InvalidOperationException("Không thể thiết lập kết nối IMAP sau khi thử lại.");
    }

    public async Task LoginAsync(EmailAccountConfig config, CancellationToken ct = default)
    {
        await _imapLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            DisposeImapClientLocked();
            _messageCache.Clear();

            ImapClient client = await CreateAndAuthenticateImapClientAsync(config, ct).ConfigureAwait(false);
            _imapClient = client;
            _currentAccount = new EmailAccountConfig
            {
                Email = config.Email.Trim(),
                Password = NormalizePassword(config.Password),
                ImapHost = config.ImapHost.Trim(),
                ImapPort = config.ImapPort,
                SmtpHost = config.SmtpHost.Trim(),
                SmtpPort = config.SmtpPort
            };
        }
        finally
        {
            _imapLock.Release();
        }
    }

    private async Task EnsureConnectedLockedAsync(CancellationToken ct)
    {
        if (_currentAccount == null)
        {
            throw new InvalidOperationException("Bạn chưa đăng nhập tài khoản email.");
        }

        if (_imapClient != null && _imapClient.IsConnected && _imapClient.IsAuthenticated)
        {
            return;
        }

        DisposeImapClientLocked();
        _imapClient = await CreateAndAuthenticateImapClientAsync(_currentAccount, ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<EmailFolderInfo>> GetFoldersAsync(CancellationToken ct = default)
    {
        await _imapLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            await EnsureConnectedLockedAsync(ct).ConfigureAwait(false);

            var folders = new List<EmailFolderInfo>
            {
                new() { FullName = "INBOX", DisplayName = "Hộp thư đến (INBOX)" }
            };
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "INBOX" };

            TryAddSpecialFolder(folders, seen, SpecialFolder.Sent, "Đã gửi");
            TryAddSpecialFolder(folders, seen, SpecialFolder.Drafts, "Thư nháp");
            TryAddSpecialFolder(folders, seen, SpecialFolder.Junk, "Spam");
            TryAddSpecialFolder(folders, seen, SpecialFolder.Trash, "Thùng rác");

            return folders;
        }
        finally
        {
            _imapLock.Release();
        }
    }

    private void TryAddSpecialFolder(
        List<EmailFolderInfo> target,
        HashSet<string> seen,
        SpecialFolder specialFolder,
        string displayName)
    {
        try
        {
            var folder = _imapClient!.GetFolder(specialFolder);
            if (folder != null && seen.Add(folder.FullName))
            {
                target.Add(new EmailFolderInfo
                {
                    FullName = folder.FullName,
                    DisplayName = displayName
                });
            }
        }
        catch
        {
            // Bỏ qua nếu máy chủ IMAP không hỗ trợ thư mục đặc biệt này.
        }
    }

    private async Task<IMailFolder> OpenFolderLockedAsync(
        string folderFullName,
        FolderAccess access,
        CancellationToken ct)
    {
        IMailFolder folder = folderFullName.Equals("INBOX", StringComparison.OrdinalIgnoreCase)
            ? _imapClient!.Inbox
            : await _imapClient!.GetFolderAsync(folderFullName, ct).ConfigureAwait(false);

        try
        {
            await folder.OpenAsync(access, ct).ConfigureAwait(false);
        }
        catch when (access == FolderAccess.ReadWrite)
        {
            await folder.OpenAsync(FolderAccess.ReadOnly, ct).ConfigureAwait(false);
        }

        return folder;
    }

    public async Task<EmailPageResult> FetchMessagesPageAsync(
        string folderFullName,
        int? endIndexInclusive,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        await _imapLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            await EnsureConnectedLockedAsync(ct).ConfigureAwait(false);
            IMailFolder folder = await OpenFolderLockedAsync(folderFullName, FolderAccess.ReadOnly, ct).ConfigureAwait(false);

            int total = folder.Count;
            if (total == 0)
            {
                return new EmailPageResult { TotalCount = 0, NextEndIndex = -1 };
            }

            int maxIdx = endIndexInclusive.HasValue
                ? Math.Min(endIndexInclusive.Value, total - 1)
                : total - 1;

            if (maxIdx < 0)
            {
                return new EmailPageResult { TotalCount = total, NextEndIndex = -1 };
            }

            int minIdx = Math.Max(0, maxIdx - pageSize + 1);
            var query = MessageSummaryItems.UniqueId
                | MessageSummaryItems.Envelope
                | MessageSummaryItems.Flags
                | MessageSummaryItems.BodyStructure;

            var summaries = await folder.FetchAsync(minIdx, maxIdx, query, ct).ConfigureAwait(false);
            var items = summaries
                .OrderByDescending(s => s.Index)
                .Select(s => new EmailSummaryItem
                {
                    Index = s.Index,
                    UniqueId = s.UniqueId,
                    FolderFullName = folderFullName,
                    From = s.Envelope?.From?.ToString() is { Length: > 0 } fromText ? fromText : "(Không rõ)",
                    Subject = string.IsNullOrWhiteSpace(s.Envelope?.Subject)
                        ? "(Không có tiêu đề)"
                        : s.Envelope.Subject,
                    DateLocal = (s.Envelope?.Date ?? s.InternalDate ?? DateTimeOffset.MinValue).LocalDateTime,
                    IsSeen = (s.Flags & MessageFlags.Seen) != 0,
                    HasAttachments = s.Attachments.Any()
                })
                .ToList();

            return new EmailPageResult
            {
                Items = items,
                TotalCount = total,
                NextEndIndex = minIdx - 1
            };
        }
        finally
        {
            _imapLock.Release();
        }
    }

    public async Task<MimeMessage> GetMessageAsync(
        string folderFullName,
        UniqueId uid,
        bool markAsSeen = true,
        CancellationToken ct = default)
    {
        string cacheKey = $"{folderFullName}::{uid.Id}";

        await _imapLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_messageCache.TryGetValue(cacheKey, out var cached))
            {
                if (markAsSeen)
                {
                    await TryMarkSeenLockedAsync(folderFullName, uid, ct).ConfigureAwait(false);
                }

                return cached;
            }

            await EnsureConnectedLockedAsync(ct).ConfigureAwait(false);
            FolderAccess access = markAsSeen ? FolderAccess.ReadWrite : FolderAccess.ReadOnly;
            IMailFolder folder = await OpenFolderLockedAsync(folderFullName, access, ct).ConfigureAwait(false);

            MimeMessage message = await folder.GetMessageAsync(uid, ct).ConfigureAwait(false);

            if (markAsSeen && folder.Access == FolderAccess.ReadWrite)
            {
                try
                {
                    await folder.AddFlagsAsync(uid, MessageFlags.Seen, true, ct).ConfigureAwait(false);
                }
                catch
                {
                    // Bỏ qua nếu máy chủ không cho phép cập nhật trạng thái đã đọc.
                }
            }

            _messageCache[cacheKey] = message;
            return message;
        }
        finally
        {
            _imapLock.Release();
        }
    }

    private async Task TryMarkSeenLockedAsync(string folderFullName, UniqueId uid, CancellationToken ct)
    {
        try
        {
            await EnsureConnectedLockedAsync(ct).ConfigureAwait(false);
            IMailFolder folder = await OpenFolderLockedAsync(folderFullName, FolderAccess.ReadWrite, ct).ConfigureAwait(false);
            if (folder.Access == FolderAccess.ReadWrite)
            {
                await folder.AddFlagsAsync(uid, MessageFlags.Seen, true, ct).ConfigureAwait(false);
            }
        }
        catch
        {
            // Không chặn việc mở email nếu đánh dấu đã đọc thất bại.
        }
    }

    public void ClearCache() => _messageCache.Clear();

    public async Task SendEmailAsync(OutgoingEmailRequest request, CancellationToken ct = default)
    {
        if (_currentAccount == null)
        {
            throw new InvalidOperationException("Bạn chưa đăng nhập tài khoản email.");
        }

        var recipients = ParseRecipients(request.ToRaw);
        if (recipients.Count == 0)
        {
            throw new ArgumentException("Vui lòng nhập ít nhất một địa chỉ email người nhận (To).");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(request.DisplayName.Trim(), _currentAccount.Email));
        foreach (var recipient in recipients)
        {
            message.To.Add(recipient);
        }

        message.Subject = request.Subject;

        if (!string.IsNullOrWhiteSpace(request.InReplyTo))
        {
            message.InReplyTo = request.InReplyTo;
        }

        foreach (string refId in request.References)
        {
            if (!string.IsNullOrWhiteSpace(refId))
            {
                message.References.Add(refId);
            }
        }

        var builder = new BodyBuilder();
        if (request.IsHtml)
        {
            builder.HtmlBody = request.Body;
        }
        else
        {
            builder.TextBody = request.Body;
        }

        foreach (string filePath in request.AttachmentPaths)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Không tìm thấy tệp đính kèm: {filePath}", filePath);
            }

            await builder.Attachments.AddAsync(filePath, ct).ConfigureAwait(false);
        }

        message.Body = builder.ToMessageBody();

        SmtpClient? smtp = null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var candidate = new SmtpClient
            {
                Timeout = 45000,
                CheckCertificateRevocation = false
            };

            if (attempt == 1)
            {
                candidate.SslProtocols = SslProtocols.Tls12;
            }

            try
            {
                await candidate.ConnectAsync(
                    _currentAccount.SmtpHost,
                    _currentAccount.SmtpPort,
                    ResolveSmtpSocketOptions(_currentAccount.SmtpPort),
                    ct).ConfigureAwait(false);

                await candidate.AuthenticateAsync(
                    _currentAccount.Email,
                    _currentAccount.Password,
                    ct).ConfigureAwait(false);

                smtp = candidate;
                break;
            }
            catch (Exception ex) when (attempt == 0 && (ex is IOException || ex is SocketException))
            {
                candidate.Dispose();
                await Task.Delay(400, ct).ConfigureAwait(false);
            }
            catch
            {
                candidate.Dispose();
                throw;
            }
        }

        if (smtp == null)
        {
            throw new InvalidOperationException("Không thể thiết lập kết nối SMTP sau khi thử lại.");
        }

        using (smtp)
        {
            await smtp.SendAsync(message, ct).ConfigureAwait(false);
            await smtp.DisconnectAsync(true, ct).ConfigureAwait(false);
        }
    }

    public static List<MailboxAddress> ParseRecipients(string rawTo)
    {
        var result = new List<MailboxAddress>();
        string[] parts = (rawTo ?? string.Empty).Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string raw in parts)
        {
            string trimmed = raw.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                continue;
            }

            if (!MailboxAddress.TryParse(trimmed, out var address))
            {
                throw new FormatException($"Địa chỉ email không hợp lệ: {trimmed}");
            }

            result.Add(address);
        }

        return result;
    }

    public async Task LogoutAsync()
    {
        await _imapLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_imapClient != null)
            {
                try
                {
                    if (_imapClient.IsConnected)
                    {
                        using var disconnectCts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                        await _imapClient.DisconnectAsync(true, disconnectCts.Token).ConfigureAwait(false);
                    }
                }
                catch
                {
                    // Bỏ qua lỗi khi ngắt kết nối socket đã hết hạn hoặc bị đóng từ phía server.
                }
                finally
                {
                    _imapClient.Dispose();
                    _imapClient = null;
                }
            }

            _messageCache.Clear();
            _currentAccount = null;
        }
        finally
        {
            _imapLock.Release();
        }
    }

    private void DisposeImapClientLocked()
    {
        if (_imapClient == null)
        {
            return;
        }

        try
        {
            if (_imapClient.IsConnected)
            {
                _imapClient.Disconnect(true);
            }
        }
        catch
        {
            // Bỏ qua lỗi khi ngắt kết nối trong quá trình dọn dẹp tài nguyên.
        }
        finally
        {
            _imapClient.Dispose();
            _imapClient = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        DisposeImapClientLocked();
        _messageCache.Clear();
        _currentAccount = null;
        _imapLock.Dispose();
    }
}
