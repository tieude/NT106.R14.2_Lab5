namespace HomNayAnGi;

public static class ImageLoader
{
    private static readonly HttpClient ImageHttpClient = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("HomNayAnGiWinForms/5.0");
        return client;
    }

    public static async Task LoadIntoPictureBoxAsync(
        PictureBox pictureBox,
        Label statusLabel,
        string? imageSource,
        CancellationToken cancellationToken = default)
    {
        pictureBox.Image?.Dispose();
        pictureBox.Image = null;

        if (string.IsNullOrWhiteSpace(imageSource))
        {
            statusLabel.Text = "Chưa có đường dẫn ảnh.";
            statusLabel.Visible = true;
            return;
        }

        string source = imageSource.Trim();
        statusLabel.Text = "Đang tải ảnh...";
        statusLabel.Visible = true;

        try
        {
            Image loadedImage;
            if (source.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            {
                int base64Index = source.IndexOf("base64,", StringComparison.OrdinalIgnoreCase);
                if (base64Index < 0)
                {
                    statusLabel.Text = "Chuỗi ảnh Base64 không hợp lệ.";
                    statusLabel.Visible = true;
                    return;
                }

                string base64Data = source[(base64Index + "base64,".Length)..].Trim();
                byte[] imageBytes = Convert.FromBase64String(base64Data);
                using var ms = new MemoryStream(imageBytes);
                using var temp = Image.FromStream(ms);
                loadedImage = new Bitmap(temp);
            }
            else if (Uri.TryCreate(source, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                using var resp = await ImageHttpClient.GetAsync(uri, cancellationToken);
                resp.EnsureSuccessStatusCode();
                await using var stream = await resp.Content.ReadAsStreamAsync(cancellationToken);
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms, cancellationToken);
                ms.Position = 0;
                using var temp = Image.FromStream(ms);
                loadedImage = new Bitmap(temp);
            }
            else if (File.Exists(source))
            {
                await using var fs = File.OpenRead(source);
                using var temp = Image.FromStream(fs);
                loadedImage = new Bitmap(temp);
            }
            else
            {
                statusLabel.Text = "Không tìm thấy tệp ảnh hoặc URL không hợp lệ.";
                statusLabel.Visible = true;
                return;
            }

            if (cancellationToken.IsCancellationRequested)
            {
                loadedImage.Dispose();
                return;
            }

            pictureBox.Image = loadedImage;
            statusLabel.Visible = false;
        }
        catch (OperationCanceledException)
        {
            // Ignore cancelled loads when switching rows quickly
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Không tải được ảnh: {ex.Message}";
            statusLabel.Visible = true;
        }
    }
}
