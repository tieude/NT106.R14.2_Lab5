using System.Net;
using System.Text.RegularExpressions;
using MimeKit;

namespace Lab5;

public static class EmailHtmlHelper
{
    private const string ResponsiveStyle =
        "<meta charset=\"utf-8\" />" +
        "<style>" +
        "body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 14px; line-height: 1.6; color: #1e293b; margin: 16px; word-wrap: break-word; }" +
        "img { max-width: 100%; height: auto; }" +
        "table { max-width: 100%; }" +
        "pre { white-space: pre-wrap; word-wrap: break-word; }" +
        "blockquote { margin: 8px 0 8px 12px; padding-left: 12px; border-left: 3px solid #cbd5e1; color: #475569; }" +
        "</style>";

    public static string BuildReadableHtml(MimeMessage message)
    {
        if (!string.IsNullOrWhiteSpace(message.HtmlBody))
        {
            string html = message.HtmlBody;

            foreach (var part in message.BodyParts.OfType<MimePart>())
            {
                if (string.IsNullOrWhiteSpace(part.ContentId) || part.Content == null)
                {
                    continue;
                }

                string cid = part.ContentId.Trim('<', '>');
                if (string.IsNullOrEmpty(cid))
                {
                    continue;
                }

                try
                {
                    using var ms = new MemoryStream();
                    part.Content.DecodeTo(ms);
                    string mimeType = part.ContentType?.MimeType ?? "application/octet-stream";
                    string dataUri = $"data:{mimeType};base64,{Convert.ToBase64String(ms.ToArray())}";
                    html = Regex.Replace(
                        html,
                        $"cid:{Regex.Escape(cid)}",
                        dataUri,
                        RegexOptions.IgnoreCase);
                }
                catch
                {
                    // Bỏ qua tài nguyên inline không giải mã được để vẫn hiển thị nội dung email.
                }
            }

            if (Regex.IsMatch(html, "<html\\b", RegexOptions.IgnoreCase))
            {
                if (Regex.IsMatch(html, "<head\\b[^>]*>", RegexOptions.IgnoreCase))
                {
                    return Regex.Replace(
                        html,
                        "(<head\\b[^>]*>)",
                        $"$1{ResponsiveStyle}",
                        RegexOptions.IgnoreCase);
                }

                return Regex.Replace(
                    html,
                    "(<html\\b[^>]*>)",
                    $"$1<head>{ResponsiveStyle}</head>",
                    RegexOptions.IgnoreCase);
            }

            return $"<!DOCTYPE html><html lang=\"vi\"><head>{ResponsiveStyle}</head><body>{html}</body></html>";
        }

        string plainText = message.TextBody ?? "(Email không có nội dung)";
        string encoded = WebUtility.HtmlEncode(plainText);
        return
            $"<!DOCTYPE html><html lang=\"vi\"><head>{ResponsiveStyle}</head>" +
            $"<body><div style=\"white-space:pre-wrap;word-wrap:break-word;font-family:'Segoe UI',Arial,sans-serif;font-size:14px;line-height:1.6;color:#1e293b;\">{encoded}</div></body></html>";
    }

    public static string GetPlainTextFallback(MimeMessage message)
    {
        string raw;
        if (!string.IsNullOrEmpty(message.TextBody))
        {
            raw = message.TextBody;
        }
        else if (!string.IsNullOrEmpty(message.HtmlBody))
        {
            string withoutScripts = Regex.Replace(
                message.HtmlBody,
                "<(script|style)\\b[^>]*>.*?</\\1>",
                string.Empty,
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            string stripped = Regex.Replace(withoutScripts, "<[^>]+>", " ");
            raw = WebUtility.HtmlDecode(stripped);
        }
        else
        {
            raw = "(Email không có nội dung)";
        }

        return raw.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n").Trim();
    }

    public static string GetReplyAddress(MimeMessage original)
    {
        return original.ReplyTo.Mailboxes.FirstOrDefault()?.Address
            ?? original.From.Mailboxes.FirstOrDefault()?.Address
            ?? string.Empty;
    }

    public static string BuildReplySubject(string? originalSubject)
    {
        if (string.IsNullOrWhiteSpace(originalSubject))
        {
            return "Re: ";
        }

        string trimmed = originalSubject.Trim();
        return trimmed.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"Re: {trimmed}";
    }

    public static string BuildReplyQuote(MimeMessage original, bool isHtml)
    {
        string snippet = GetPlainTextFallback(original);
        string from = original.From.ToString();
        string date = original.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");
        string subject = original.Subject ?? "(Không có tiêu đề)";

        if (isHtml)
        {
            return
                "<br><br><hr>" +
                $"<p><b>Từ:</b> {WebUtility.HtmlEncode(from)}<br>" +
                $"<b>Ngày:</b> {WebUtility.HtmlEncode(date)}<br>" +
                $"<b>Tiêu đề:</b> {WebUtility.HtmlEncode(subject)}</p>" +
                $"<blockquote>{WebUtility.HtmlEncode(snippet).Replace("\r\n", "<br>")}</blockquote>";
        }

        return
            "\r\n\r\n--- Thư gốc ---\r\n" +
            $"Từ: {from}\r\n" +
            $"Ngày: {date}\r\n" +
            $"Tiêu đề: {subject}\r\n\r\n" +
            snippet;
    }
}
