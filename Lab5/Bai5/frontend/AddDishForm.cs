using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace HomNayAnGi;

public class AddDishForm : Form
{
    private readonly ApiClient _api;
    private readonly TextBox _txtTenMon = new();
    private readonly TextBox _txtHinhAnh = new();
    private readonly Button _btnChonFile = new();
    private string? _selectedLocalFilePath;
    private readonly TextBox _txtHoTen = new();
    private readonly TextBox _txtEmailGui = new();
    private readonly TextBox _txtAppPassword = new();
    private readonly CheckBox _chkShowPass = new();
    private readonly TextBox _txtEmailNhan = new();
    private readonly Button _btnGui = new();
    private readonly Button _btnHuy = new();

    public AddDishForm(ApiClient api, string defaultEmail, string defaultAppPassword)
    {
        _api = api;
        Text = "Thêm món ăn (Gửi Email Đóng Góp)";
        Size = new Size(560, 410);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout(defaultEmail, defaultAppPassword);
    }

    private void InitializeLayout(string defaultEmail, string defaultAppPassword)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 3,
            RowCount = 8,
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));

        panel.Controls.Add(new Label { Text = "Tên món (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
        _txtTenMon.Dock = DockStyle.Fill;
        _txtTenMon.PlaceholderText = "Ví dụ: Bánh xèo miền Tây";
        panel.Controls.Add(_txtTenMon, 1, 0);
        panel.SetColumnSpan(_txtTenMon, 2);

        panel.Controls.Add(new Label { Text = "Ảnh món (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
        _txtHinhAnh.Dock = DockStyle.Fill;
        _txtHinhAnh.PlaceholderText = "URL ảnh hoặc chọn file từ máy...";
        _txtHinhAnh.TextChanged += (_, _) =>
        {
            if (!string.IsNullOrEmpty(_selectedLocalFilePath) &&
                !_txtHinhAnh.Text.StartsWith("[Ảnh từ máy:", StringComparison.Ordinal))
            {
                _selectedLocalFilePath = null;
            }
        };
        panel.Controls.Add(_txtHinhAnh, 1, 1);
        _btnChonFile.Text = "Chọn file...";
        _btnChonFile.Dock = DockStyle.Fill;
        _btnChonFile.Click += BtnChonFile_Click;
        panel.Controls.Add(_btnChonFile, 2, 1);

        panel.Controls.Add(new Label { Text = "Họ và tên người gửi:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 2);
        _txtHoTen.Dock = DockStyle.Fill;
        _txtHoTen.PlaceholderText = "Để trống sẽ mặc định là \"Người ẩn danh\"";
        panel.Controls.Add(_txtHoTen, 1, 2);
        panel.SetColumnSpan(_txtHoTen, 2);

        var lblHint = new Label
        {
            Text = "* Ghi chú: Để trống Họ và tên sẽ mặc định gửi với tên \"Người ẩn danh\".",
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        panel.Controls.Add(lblHint, 1, 3);
        panel.SetColumnSpan(lblHint, 2);

        panel.Controls.Add(new Label { Text = "Email người gửi (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 4);
        _txtEmailGui.Dock = DockStyle.Fill;
        _txtEmailGui.Text = defaultEmail;
        panel.Controls.Add(_txtEmailGui, 1, 4);
        panel.SetColumnSpan(_txtEmailGui, 2);

        panel.Controls.Add(new Label { Text = "App Password (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 5);
        _txtAppPassword.Dock = DockStyle.Fill;
        _txtAppPassword.UseSystemPasswordChar = true;
        _txtAppPassword.Text = defaultAppPassword;
        panel.Controls.Add(_txtAppPassword, 1, 5);
        _chkShowPass.Text = "Hiện";
        _chkShowPass.AutoSize = true;
        _chkShowPass.Anchor = AnchorStyles.Left;
        _chkShowPass.CheckedChanged += (_, _) => _txtAppPassword.UseSystemPasswordChar = !_chkShowPass.Checked;
        panel.Controls.Add(_chkShowPass, 2, 5);

        panel.Controls.Add(new Label { Text = "Email người nhận:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 6);
        _txtEmailNhan.Dock = DockStyle.Fill;
        _txtEmailNhan.Text = ApiClient.DefaultAdminEmail;
        _txtEmailNhan.PlaceholderText = $"Mặc định: {ApiClient.DefaultAdminEmail}";
        panel.Controls.Add(_txtEmailNhan, 1, 6);
        panel.SetColumnSpan(_txtEmailNhan, 2);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };
        _btnHuy.Text = "Đóng";
        _btnHuy.Width = 90;
        _btnHuy.Height = 34;
        _btnHuy.Click += (_, _) => Close();

        _btnGui.Text = "Gửi Email Đóng Góp";
        _btnGui.Width = 170;
        _btnGui.Height = 34;
        _btnGui.BackColor = Color.FromArgb(25, 118, 210);
        _btnGui.ForeColor = Color.White;
        _btnGui.FlatStyle = FlatStyle.Flat;
        _btnGui.Click += BtnGui_Click;

        btnFlow.Controls.Add(_btnHuy);
        btnFlow.Controls.Add(_btnGui);
        panel.Controls.Add(btnFlow, 0, 7);
        panel.SetColumnSpan(btnFlow, 3);

        for (int i = 0; i < 7; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        }
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Controls.Add(panel);
    }

    private void BtnChonFile_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Chọn ảnh món ăn",
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|All Files|*.*"
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _selectedLocalFilePath = dlg.FileName;
            _txtHinhAnh.Text = $"[Ảnh từ máy: {Path.GetFileName(dlg.FileName)}]";
        }
    }

    private static string ConvertFileToBase64DataUri(string filePath)
    {
        const int maxDimension = 800;
        const int maxRawBytes = 300 * 1024;

        byte[] rawBytes = File.ReadAllBytes(filePath);
        string ext = Path.GetExtension(filePath).TrimStart('.').ToLowerInvariant();
        if (ext == "jpg") ext = "jpeg";

        using var inputStream = new MemoryStream(rawBytes);
        using var original = Image.FromStream(inputStream);

        bool needsResize = original.Width > maxDimension || original.Height > maxDimension || rawBytes.Length > maxRawBytes;
        if (!needsResize && ext is "jpeg" or "png" or "gif" or "bmp" or "webp")
        {
            return $"data:image/{ext};base64,{Convert.ToBase64String(rawBytes)}";
        }

        double scale = Math.Min(
            1.0,
            Math.Min((double)maxDimension / original.Width, (double)maxDimension / original.Height)
        );
        int targetW = Math.Max(1, (int)Math.Round(original.Width * scale));
        int targetH = Math.Max(1, (int)Math.Round(original.Height * scale));

        using var resized = new Bitmap(targetW, targetH);
        using (var g = Graphics.FromImage(resized))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.DrawImage(original, 0, 0, targetW, targetH);
        }

        using var outStream = new MemoryStream();
        var jpegEncoder = ImageCodecInfo.GetImageEncoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
        if (jpegEncoder != null)
        {
            using var encParams = new EncoderParameters(1);
            encParams.Param[0] = new EncoderParameter(Encoder.Quality, 82L);
            resized.Save(outStream, jpegEncoder, encParams);
        }
        else
        {
            resized.Save(outStream, ImageFormat.Jpeg);
        }

        return $"data:image/jpeg;base64,{Convert.ToBase64String(outStream.ToArray())}";
    }

    private async void BtnGui_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtTenMon.Text) || string.IsNullOrWhiteSpace(_txtHinhAnh.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Tên món và Ảnh món.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtEmailGui.Text) || string.IsNullOrWhiteSpace(_txtAppPassword.Text))
        {
            MessageBox.Show("Vui lòng nhập Email người gửi và App Password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _btnGui.Enabled = false;
        _btnGui.Text = "Đang gửi...";
        try
        {
            string hinhAnhValue = _txtHinhAnh.Text.Trim();
            if (!string.IsNullOrEmpty(_selectedLocalFilePath) && File.Exists(_selectedLocalFilePath))
            {
                hinhAnhValue = ConvertFileToBase64DataUri(_selectedLocalFilePath);
            }
            else if (File.Exists(hinhAnhValue))
            {
                hinhAnhValue = ConvertFileToBase64DataUri(hinhAnhValue);
            }

            var emailNhan = string.IsNullOrWhiteSpace(_txtEmailNhan.Text)
                ? ApiClient.DefaultAdminEmail
                : _txtEmailNhan.Text.Trim();
            await _api.SendAddEmailAsync(
                _txtTenMon.Text.Trim(),
                hinhAnhValue,
                _txtHoTen.Text.Trim(),
                _txtEmailGui.Text.Trim(),
                _txtAppPassword.Text.Trim(),
                emailNhan
            );
            MessageBox.Show("Đã gửi email đóng góp món ăn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể gửi email:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _btnGui.Enabled = true;
            _btnGui.Text = "Gửi Email Đóng Góp";
        }
    }
}
