using System.Text.Json.Serialization;

namespace HomNayAnGi;

public class DishItem
{
    [JsonPropertyName("Id")]
    public int Id { get; set; }

    [JsonPropertyName("TenMon")]
    public string TenMon { get; set; } = string.Empty;

    [JsonPropertyName("HinhAnh")]
    public string HinhAnh { get; set; } = string.Empty;

    [JsonPropertyName("NguoiDongGop")]
    public string NguoiDongGop { get; set; } = string.Empty;

    public string HinhAnhHienThi =>
        HinhAnh.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase)
            ? "[Ảnh đã lưu trong DB]"
            : HinhAnh;
}

public class DishesVersionResponse
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;
}

public class PendingEmailItem
{
    [JsonPropertyName("email_uid")]
    public string EmailUid { get; set; } = string.Empty;

    [JsonPropertyName("loai_yeu_cau")]
    public string LoaiYeuCau { get; set; } = string.Empty;

    [JsonPropertyName("ten_mon")]
    public string? TenMon { get; set; }

    [JsonPropertyName("hinh_anh")]
    public string? HinhAnh { get; set; }

    [JsonPropertyName("mon_id")]
    public int? MonId { get; set; }

    [JsonPropertyName("nguoi_dong_gop")]
    public string NguoiDongGop { get; set; } = "Người ẩn danh";

    [JsonPropertyName("email_gui")]
    public string EmailGui { get; set; } = string.Empty;

    public string LoaiHienThi => LoaiYeuCau == "ADD" ? "Thêm món" : "Xóa món";

    public string ThongTinHienThi => LoaiYeuCau == "ADD"
        ? $"{TenMon} ({HinhAnh})"
        : $"Xóa món ID: {MonId}";
}
