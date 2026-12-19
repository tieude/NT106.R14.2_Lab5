using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab5;

public partial class XemTruocEmail : Form
{
    private readonly string _htmlContent;

    public XemTruocEmail(string subject, string htmlContent)
    {
        InitializeComponent();
        _htmlContent = htmlContent;
        lblSubject.Text = $"Tiêu đề: {subject}";
    }

    private async void XemTruocEmail_Load(object? sender, EventArgs e)
    {
        try
        {
            await webViewPreview.EnsureCoreWebView2Async();
            webViewPreview.NavigateToString(_htmlContent);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể hiển thị WebView2 ({ex.Message}). Bạn có thể nhấn \"Mở trình duyệt\".",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnOpenBrowser_Click(object? sender, EventArgs e)
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"nt106_lab5_ticket_{Guid.NewGuid():N}.html");
        File.WriteAllText(tempFile, _htmlContent, Encoding.UTF8);
        Process.Start(new ProcessStartInfo(tempFile) { UseShellExecute = true });
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
