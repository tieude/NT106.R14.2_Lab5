using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lab5;

/// <summary>
/// Thông tin một bộ phim đang chiếu tại phòng vé.
/// </summary>
public class Movie
{
    public string Title { get; set; } = string.Empty;
    public string DetailUrl { get; set; } = string.Empty;
    public string PosterUrl { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public decimal BasePrice { get; set; } = 75000m;
    public List<int> Rooms { get; set; } = new() { 1, 2, 3 };

    public override string ToString() => Title;
}

/// <summary>
/// Lưu thông tin một giao dịch đặt vé của khách hàng.
/// </summary>
public class BookingRecord
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string MovieTitle { get; set; } = string.Empty;
    public string PosterUrl { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public List<string> Seats { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string Slogan { get; set; } = string.Empty;
    public bool EmailSent { get; set; }
    public DateTime BookedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// Cấu hình SMTP để gửi email xác nhận đặt vé.
/// </summary>
public class SmtpConfig
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 465;
    public bool UseSsl { get; set; } = true;
    public string SenderEmail { get; set; } = string.Empty;
    public string AppPassword { get; set; } = string.Empty;
    public string SenderDisplayName { get; set; } = "Beta Cinemas - Phòng Vé NT106";
    public string DefaultSlogan { get; set; } =
        "Beta Cinemas - Điện ảnh cho mọi nhà! Chúc quý khách có những giây phút thưởng thức phim thật tuyệt vời và đáng nhớ!";

    [JsonIgnore]
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Host) &&
        Port is > 0 and <= 65535 &&
        !string.IsNullOrWhiteSpace(SenderEmail) &&
        !string.IsNullOrWhiteSpace(AppPassword);
}
