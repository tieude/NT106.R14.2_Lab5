using MailKit;

namespace Lab5;

public sealed class EmailAccountConfig
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ImapHost { get; set; } = "imap.gmail.com";
    public int ImapPort { get; set; } = 993;
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 465;
}

public sealed class EmailFolderInfo
{
    public string FullName { get; init; } = "INBOX";
    public string DisplayName { get; init; } = "Hộp thư đến (INBOX)";

    public override string ToString() => DisplayName;
}

public sealed class EmailSummaryItem
{
    public int Index { get; init; }
    public UniqueId UniqueId { get; init; }
    public string FolderFullName { get; init; } = "INBOX";
    public string From { get; init; } = string.Empty;
    public string Subject { get; init; } = "(Không có tiêu đề)";
    public DateTime DateLocal { get; init; }
    public bool IsSeen { get; set; }
    public bool HasAttachments { get; init; }
}

public sealed class EmailPageResult
{
    public IReadOnlyList<EmailSummaryItem> Items { get; init; } = Array.Empty<EmailSummaryItem>();
    public int TotalCount { get; init; }
    public int NextEndIndex { get; init; } = -1;
}

public sealed class OutgoingEmailRequest
{
    public string DisplayName { get; set; } = string.Empty;
    public string ToRaw { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; }
    public List<string> AttachmentPaths { get; set; } = new();
    public string? InReplyTo { get; set; }
    public List<string> References { get; set; } = new();
}
