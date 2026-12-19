using System.Net.Http.Json;
using System.Text.Json;

namespace HomNayAnGi;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(string baseUrl = "http://127.0.0.1:5000")
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(45)
        };
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string raw = await response.Content.ReadAsStringAsync();
        string message = raw;
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("detail", out var detail))
            {
                message = detail.GetString() ?? raw;
            }
        }
        catch
        {
            // Keep raw message if not JSON
        }

        throw new Exception(string.IsNullOrWhiteSpace(message)
            ? $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}"
            : message);
    }

    public const string DefaultAdminEmail = "dongtrithien42@gmail.com";

    public async Task<List<DishItem>> GetDishesAsync()
    {
        using var resp = await _http.GetAsync("/api/dishes");
        await EnsureSuccessOrThrowAsync(resp);
        return await resp.Content.ReadFromJsonAsync<List<DishItem>>() ?? new List<DishItem>();
    }

    public async Task<string> GetDishesVersionAsync()
    {
        using var resp = await _http.GetAsync("/api/dishes/version");
        await EnsureSuccessOrThrowAsync(resp);
        var data = await resp.Content.ReadFromJsonAsync<DishesVersionResponse>();
        return data?.Version ?? string.Empty;
    }

    public async Task<DishItem?> GetRandomDishAsync()
    {
        using var resp = await _http.GetAsync("/api/dishes/random");
        await EnsureSuccessOrThrowAsync(resp);
        return await resp.Content.ReadFromJsonAsync<DishItem>();
    }

    public async Task SendAddEmailAsync(
        string tenMon,
        string hinhAnh,
        string hoTen,
        string emailGui,
        string appPassword,
        string emailNhan)
    {
        var recipient = string.IsNullOrWhiteSpace(emailNhan) ? DefaultAdminEmail : emailNhan.Trim();
        var payload = new
        {
            ten_mon = tenMon,
            hinh_anh = hinhAnh,
            ho_ten = hoTen,
            email_gui = emailGui,
            app_password = appPassword,
            email_nhan = recipient
        };
        using var resp = await _http.PostAsJsonAsync("/api/email/send-add", payload);
        await EnsureSuccessOrThrowAsync(resp);
    }

    public async Task SendDeleteEmailAsync(
        int monId,
        string hoTen,
        string emailGui,
        string appPassword,
        string emailNhan)
    {
        var recipient = string.IsNullOrWhiteSpace(emailNhan) ? DefaultAdminEmail : emailNhan.Trim();
        var payload = new
        {
            mon_id = monId,
            ho_ten = hoTen,
            email_gui = emailGui,
            app_password = appPassword,
            email_nhan = recipient
        };
        using var resp = await _http.PostAsJsonAsync("/api/email/send-delete", payload);
        await EnsureSuccessOrThrowAsync(resp);
    }

    public async Task<List<PendingEmailItem>> FetchPendingEmailsAsync(string emailNhan, string appPassword)
    {
        var payload = new
        {
            email_nhan = emailNhan,
            app_password = appPassword
        };
        using var resp = await _http.PostAsJsonAsync("/api/email/fetch", payload);
        await EnsureSuccessOrThrowAsync(resp);
        return await resp.Content.ReadFromJsonAsync<List<PendingEmailItem>>() ?? new List<PendingEmailItem>();
    }

    public async Task ConfirmPendingAsync(string emailNhan, string appPassword, PendingEmailItem item)
    {
        var payload = new
        {
            email_nhan = emailNhan,
            app_password = appPassword,
            email_uid = item.EmailUid,
            loai_yeu_cau = item.LoaiYeuCau,
            ten_mon = item.TenMon,
            hinh_anh = item.HinhAnh,
            mon_id = item.MonId,
            nguoi_dong_gop = item.NguoiDongGop,
            email_gui = item.EmailGui
        };
        using var resp = await _http.PostAsJsonAsync("/api/email/confirm", payload);
        await EnsureSuccessOrThrowAsync(resp);
    }

    public async Task RejectPendingAsync(string emailNhan, string appPassword, string emailUid)
    {
        var payload = new
        {
            email_nhan = emailNhan,
            app_password = appPassword,
            email_uid = emailUid
        };
        using var resp = await _http.PostAsJsonAsync("/api/email/reject", payload);
        await EnsureSuccessOrThrowAsync(resp);
    }
}
