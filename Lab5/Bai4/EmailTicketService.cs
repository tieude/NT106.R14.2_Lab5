using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;

namespace Lab5;

/// <summary>
/// Dịch vụ xử lý poster, tạo HTML vé điện tử và gửi email xác nhận qua MailKit SMTP.
/// </summary>
public static class EmailTicketService
{
    private static readonly Regex EmailPattern = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static SmtpConfig LoadConfig(string path)
    {
        if (!File.Exists(path))
            return new SmtpConfig();

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<SmtpConfig>(json) ?? new SmtpConfig();
        }
        catch
        {
            return new SmtpConfig();
        }
    }

    public static void SaveConfig(SmtpConfig config, string path)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(config, JsonOptions));
    }

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        string trimmed = email.Trim();
        return EmailPattern.IsMatch(trimmed) && MailboxAddress.TryParse(trimmed, out _);
    }

    public static string NormalizePassword(string? appPassword) =>
        (appPassword ?? string.Empty).Replace(" ", string.Empty).Trim();

    public static SecureSocketOptions ResolveSocketOptions(int port, bool useSsl)
    {
        if (!useSsl) return SecureSocketOptions.None;
        return port switch
        {
            465 => SecureSocketOptions.SslOnConnect,
            587 => SecureSocketOptions.StartTls,
            _ => SecureSocketOptions.Auto
        };
    }

    /// <summary>
    /// Tải poster từ đường dẫn cục bộ hoặc URL HTTP/HTTPS và chuẩn hóa thành PNG; tự động tạo poster dự phòng nếu lỗi.
    /// </summary>
    public static async Task<byte[]> LoadOrGeneratePosterBytesAsync(HttpClient httpClient, Movie movie)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(movie.PosterUrl))
            {
                string source = movie.PosterUrl.Trim();
                byte[]? rawBytes = null;

                if (File.Exists(source))
                {
                    rawBytes = await File.ReadAllBytesAsync(source).ConfigureAwait(false);
                }
                else if (Uri.TryCreate(source, UriKind.Absolute, out Uri? uri) &&
                         (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    rawBytes = await httpClient.GetByteArrayAsync(uri).ConfigureAwait(false);
                }

                if (rawBytes is { Length: > 0 })
                {
                    return NormalizeImageToPng(rawBytes);
                }
            }
        }
        catch
        {
            // Chuyển sang poster dự phòng khi không tải được ảnh gốc
        }

        return GenerateFallbackPosterPng(movie);
    }

    public static Bitmap BytesToBitmap(byte[] bytes)
    {
        using var ms = new MemoryStream(bytes);
        using var img = Image.FromStream(ms);
        return new Bitmap(img);
    }

    private static byte[] NormalizeImageToPng(byte[] rawBytes)
    {
        using var input = new MemoryStream(rawBytes);
        using var img = Image.FromStream(input);
        using var bmp = new Bitmap(img);
        using var output = new MemoryStream();
        bmp.Save(output, ImageFormat.Png);
        return output.ToArray();
    }

    private static byte[] GenerateFallbackPosterPng(Movie movie)
    {
        const int width = 400;
        const int height = 560;

        using var bmp = new Bitmap(width, height);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        using (var bgBrush = new LinearGradientBrush(
                   new Rectangle(0, 0, width, height),
                   Color.FromArgb(24, 30, 54),
                   Color.FromArgb(120, 24, 36),
                   LinearGradientMode.ForwardDiagonal))
        {
            g.FillRectangle(bgBrush, 0, 0, width, height);
        }

        using (var borderPen = new Pen(Color.FromArgb(245, 196, 81), 3f))
        {
            g.DrawRectangle(borderPen, 16, 16, width - 32, height - 32);
        }

        using var sfCenter = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        using var brandFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        using var brandBrush = new SolidBrush(Color.FromArgb(245, 196, 81));
        g.DrawString("BETA CINEMAS • E-POSTER", brandFont, brandBrush, new RectangleF(24, 42, width - 48, 36), sfCenter);

        using var badgeBrush = new SolidBrush(Color.FromArgb(55, 255, 255, 255));
        g.FillRectangle(badgeBrush, 40, 120, width - 80, 260);

        using var titleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
        using var whiteBrush = new SolidBrush(Color.White);
        string title = string.IsNullOrWhiteSpace(movie.Title) ? "PHIM ĐANG CHIẾU" : movie.Title;
        g.DrawString(title, titleFont, whiteBrush, new RectangleF(52, 136, width - 104, 228), sfCenter);

        using var metaFont = new Font("Segoe UI", 12F, FontStyle.Regular);
        using var softBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
        string meta = string.Join("\n", new[] { movie.Genre, movie.Duration }.Where(s => !string.IsNullOrWhiteSpace(s)));
        if (string.IsNullOrWhiteSpace(meta))
            meta = $"Giá vé chuẩn: {movie.BasePrice:N0} VNĐ";
        g.DrawString(meta, metaFont, softBrush, new RectangleF(32, 410, width - 64, 96), sfCenter);

        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }

    public static string BuildTicketHtml(BookingRecord record, string inlinePosterSrc, string? backgroundPosterUrl)
    {
        string customerName = WebUtility.HtmlEncode(record.CustomerName);
        string customerEmail = WebUtility.HtmlEncode(record.CustomerEmail);
        string movieTitle = WebUtility.HtmlEncode(record.MovieTitle);
        string room = WebUtility.HtmlEncode(record.Room);
        string seatsText = WebUtility.HtmlEncode($"{string.Join(", ", record.Seats)} ({record.Seats.Count} vé)");
        string totalText = WebUtility.HtmlEncode($"{record.TotalAmount:N0} VNĐ");
        string bookedAt = WebUtility.HtmlEncode(record.BookedAt.ToString("dd/MM/yyyy HH:mm:ss"));
        string slogan = WebUtility.HtmlEncode(record.Slogan);
        string safeInlineSrc = WebUtility.HtmlEncode(inlinePosterSrc);

        string bgAttr = string.Empty;
        string bgStyle = "background-color:#0f172a;";
        if (!string.IsNullOrWhiteSpace(backgroundPosterUrl))
        {
            string safeBg = WebUtility.HtmlEncode(backgroundPosterUrl);
            bgAttr = $" background=\"{safeBg}\"";
            bgStyle =
                $"background-color:#0f172a;" +
                $"background-image:linear-gradient(180deg, rgba(15,23,42,0.82) 0%, rgba(15,23,42,0.94) 100%), url('{safeBg}');" +
                $"background-size:cover;background-position:center;";
        }

        return $@"<!DOCTYPE html>
<html lang=""vi"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
  <title>Xác nhận đặt vé - {movieTitle}</title>
</head>
<body style=""margin:0;padding:0;background-color:#0b1120;font-family:'Segoe UI',Arial,sans-serif;"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0""{bgAttr} style=""{bgStyle}padding:32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""640"" cellspacing=""0"" cellpadding=""0"" style=""max-width:640px;width:100%;background-color:rgba(17,24,39,0.92);border:1px solid #334155;border-radius:16px;overflow:hidden;box-shadow:0 18px 40px rgba(0,0,0,0.45);"">
          <tr>
            <td style=""background:linear-gradient(90deg,#991b1b,#dc2626);padding:20px 28px;color:#ffffff;"">
              <div style=""font-size:12px;letter-spacing:2px;text-transform:uppercase;color:#fde68a;font-weight:700;"">BETA CINEMAS • PHÒNG VÉ ĐIỆN TỬ</div>
              <div style=""font-size:22px;font-weight:700;margin-top:4px;"">XÁC NHẬN ĐẶT VÉ THÀNH CÔNG</div>
            </td>
          </tr>
          <tr>
            <td style=""padding:26px 28px;color:#e2e8f0;"">
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td width=""195"" valign=""top"" style=""padding-right:22px;"">
                    <img src=""{safeInlineSrc}"" alt=""Poster {movieTitle}"" width=""180"" style=""display:block;width:180px;max-width:100%;border-radius:10px;border:2px solid #475569;"" />
                  </td>
                  <td valign=""top"">
                    <div style=""font-size:20px;font-weight:700;color:#ffffff;margin-bottom:14px;line-height:1.3;"">{movieTitle}</div>
                    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""6"" style=""font-size:14px;color:#cbd5e1;"">
                      <tr>
                        <td width=""120"" style=""color:#94a3b8;font-weight:600;"">Khách hàng:</td>
                        <td style=""color:#ffffff;font-weight:700;"">{customerName}</td>
                      </tr>
                      <tr>
                        <td style=""color:#94a3b8;font-weight:600;"">Email:</td>
                        <td style=""color:#e2e8f0;"">{customerEmail}</td>
                      </tr>
                      <tr>
                        <td style=""color:#94a3b8;font-weight:600;"">Phòng chiếu:</td>
                        <td style=""color:#ffffff;font-weight:600;"">{room}</td>
                      </tr>
                      <tr>
                        <td style=""color:#94a3b8;font-weight:600;"">Số ghế:</td>
                        <td>
                          <span style=""display:inline-block;background-color:#f59e0b;color:#111827;font-weight:700;padding:4px 10px;border-radius:6px;"">{seatsText}</span>
                        </td>
                      </tr>
                      <tr>
                        <td style=""color:#94a3b8;font-weight:600;"">Tổng tiền:</td>
                        <td style=""color:#fca5a5;font-size:16px;font-weight:700;"">{totalText}</td>
                      </tr>
                      <tr>
                        <td style=""color:#94a3b8;font-weight:600;"">Thời gian đặt:</td>
                        <td style=""color:#cbd5e1;"">{bookedAt}</td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""padding:0 28px;"">
              <div style=""border-top:2px dashed #475569;""></div>
            </td>
          </tr>
          <tr>
            <td style=""padding:20px 28px 26px 28px;background-color:rgba(30,41,59,0.75);text-align:center;"">
              <div style=""font-size:15px;font-style:italic;color:#fde68a;line-height:1.5;font-weight:600;"">“{slogan}”</div>
              <div style=""font-size:12px;color:#94a3b8;margin-top:10px;"">Vui lòng xuất trình email này tại quầy vé trước giờ chiếu 15 phút.</div>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
    }

    public static async Task<string> BuildPreviewHtmlAsync(HttpClient httpClient, BookingRecord record, Movie movie)
    {
        byte[] posterBytes = await LoadOrGeneratePosterBytesAsync(httpClient, movie).ConfigureAwait(false);
        string dataUri = $"data:image/png;base64,{Convert.ToBase64String(posterBytes)}";
        return BuildTicketHtml(record, dataUri, dataUri);
    }

    public static async Task TestConnectionAsync(SmtpConfig config, CancellationToken ct = default)
    {
        using var client = new SmtpClient { Timeout = 15000 };
        await client.ConnectAsync(
            config.Host.Trim(),
            config.Port,
            ResolveSocketOptions(config.Port, config.UseSsl),
            ct).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(config.SenderEmail) && !string.IsNullOrWhiteSpace(config.AppPassword))
        {
            await client.AuthenticateAsync(
                config.SenderEmail.Trim(),
                NormalizePassword(config.AppPassword),
                ct).ConfigureAwait(false);
        }

        await client.DisconnectAsync(true, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gửi duy nhất 1 email xác nhận chứa toàn bộ các ghế đã đặt kèm poster nhúng inline CID và nền poster.
    /// </summary>
    public static async Task SendBookingConfirmationAsync(
        HttpClient httpClient,
        SmtpConfig config,
        BookingRecord record,
        Movie movie,
        CancellationToken ct = default)
    {
        if (!IsValidEmail(record.CustomerEmail))
            throw new ArgumentException("Email khách hàng không hợp lệ.", nameof(record));

        string senderDisplay = string.IsNullOrWhiteSpace(config.SenderDisplayName)
            ? "Phòng Vé Beta Cinemas"
            : config.SenderDisplayName.Trim();

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(senderDisplay, config.SenderEmail.Trim()));
        message.To.Add(new MailboxAddress(record.CustomerName.Trim(), record.CustomerEmail.Trim()));
        message.Subject = $"[Xác nhận đặt vé] {record.MovieTitle} - Ghế: {string.Join(", ", record.Seats)}";

        byte[] posterBytes = await LoadOrGeneratePosterBytesAsync(httpClient, movie).ConfigureAwait(false);

        var builder = new BodyBuilder();
        MimeEntity posterPart = builder.LinkedResources.Add("poster.png", posterBytes, new ContentType("image", "png"));
        string cid = MimeUtils.GenerateMessageId();
        posterPart.ContentId = cid;
        posterPart.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);

        string? backgroundPosterUrl =
            Uri.TryCreate(movie.PosterUrl, UriKind.Absolute, out Uri? bgUri) &&
            (bgUri.Scheme == Uri.UriSchemeHttp || bgUri.Scheme == Uri.UriSchemeHttps)
                ? movie.PosterUrl.Trim()
                : null;

        builder.HtmlBody = BuildTicketHtml(record, $"cid:{cid}", backgroundPosterUrl);

        var plainText = new StringBuilder();
        plainText.AppendLine("XÁC NHẬN ĐẶT VÉ XEM PHIM");
        plainText.AppendLine($"Khách hàng: {record.CustomerName}");
        plainText.AppendLine($"Email: {record.CustomerEmail}");
        plainText.AppendLine($"Phim: {record.MovieTitle}");
        plainText.AppendLine($"Phòng chiếu: {record.Room}");
        plainText.AppendLine($"Số ghế: {string.Join(", ", record.Seats)} ({record.Seats.Count} vé)");
        plainText.AppendLine($"Tổng tiền: {record.TotalAmount:N0} VNĐ");
        plainText.AppendLine($"Thời gian đặt: {record.BookedAt:dd/MM/yyyy HH:mm:ss}");
        plainText.AppendLine($"Lời chúc / Slogan: {record.Slogan}");
        builder.TextBody = plainText.ToString();

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient { Timeout = 20000 };
        await client.ConnectAsync(
            config.Host.Trim(),
            config.Port,
            ResolveSocketOptions(config.Port, config.UseSsl),
            ct).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(config.SenderEmail) && !string.IsNullOrWhiteSpace(config.AppPassword))
        {
            await client.AuthenticateAsync(
                config.SenderEmail.Trim(),
                NormalizePassword(config.AppPassword),
                ct).ConfigureAwait(false);
        }

        await client.SendAsync(message, ct).ConfigureAwait(false);
        await client.DisconnectAsync(true, ct).ConfigureAwait(false);
    }
}
