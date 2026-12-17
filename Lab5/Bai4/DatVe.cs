using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5;

public partial class DatVe : Form
{
    private readonly List<Movie> _movies;
    private readonly Dictionary<string, HashSet<string>> _soldSeatsByShow;
    private readonly List<BookingRecord> _bookingHistory;
    private readonly SmtpConfig _smtpConfig;
    private readonly Action _saveConfigCallback;
    private readonly Action<BookingRecord>? _onBookingConfirmed;
    private readonly Action? _onBookingsUpdated;
    private readonly HttpClient _httpClient;

    private readonly Dictionary<string, Button> _seatButtons = new();
    private readonly HashSet<string> _selectedSeats = new();

    private static readonly HashSet<string> DiscountSeats = new() { "A1", "A5", "C1", "C5" };
    private static readonly HashSet<string> VipSeats = new() { "B2", "B3", "B4" };

    public DatVe(
        List<Movie> movies,
        Dictionary<string, HashSet<string>> soldSeatsByShow,
        List<BookingRecord> bookingHistory,
        SmtpConfig smtpConfig,
        Action saveConfigCallback,
        Action<BookingRecord>? onBookingConfirmed,
        Action? onBookingsUpdated,
        HttpClient httpClient,
        Movie? preselectedMovie = null)
    {
        InitializeComponent();
        _movies = movies;
        _soldSeatsByShow = soldSeatsByShow;
        _bookingHistory = bookingHistory;
        _smtpConfig = smtpConfig;
        _saveConfigCallback = saveConfigCallback;
        _onBookingConfirmed = onBookingConfirmed;
        _onBookingsUpdated = onBookingsUpdated;
        _httpClient = httpClient;

        txtSlogan.Text = _smtpConfig.DefaultSlogan;
        InitializeSeatGrid();
        LoadMovies(preselectedMovie);
    }

    private void InitializeSeatGrid()
    {
        tlpSeats.Controls.Clear();
        _seatButtons.Clear();

        string[] rows = { "A", "B", "C" };
        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 1; c <= 5; c++)
            {
                string seatCode = $"{rows[r]}{c}";
                Button btnSeat = new()
                {
                    Text = seatCode,
                    Tag = seatCode,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(6),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnSeat.FlatAppearance.BorderSize = 1;
                btnSeat.FlatAppearance.BorderColor = Color.Silver;
                btnSeat.Click += SeatButton_Click;

                _seatButtons[seatCode] = btnSeat;
                tlpSeats.Controls.Add(btnSeat, c - 1, r);
            }
        }
    }

    private void LoadMovies(Movie? preselectedMovie)
    {
        cboMovie.DataSource = null;
        cboMovie.DataSource = _movies;
        cboMovie.DisplayMember = nameof(Movie.Title);

        if (preselectedMovie != null)
        {
            int idx = _movies.FindIndex(m => m.Title == preselectedMovie.Title);
            if (idx >= 0) cboMovie.SelectedIndex = idx;
        }
        else if (_movies.Count > 0)
        {
            cboMovie.SelectedIndex = 0;
        }

        LoadRoomsAndPosterForSelectedMovie();
    }

    private async void LoadRoomsAndPosterForSelectedMovie()
    {
        if (cboMovie.SelectedItem is not Movie movie) return;

        cboRoom.Items.Clear();
        foreach (int room in movie.Rooms)
        {
            cboRoom.Items.Add($"Phòng {room}");
        }
        if (cboRoom.Items.Count > 0) cboRoom.SelectedIndex = 0;

        lblBasePrice.Text = $"Giá vé chuẩn: {movie.BasePrice:N0} VNĐ";
        RefreshSeatStates();
        await RefreshPosterPreviewAsync(movie);
    }

    private async Task RefreshPosterPreviewAsync(Movie movie)
    {
        try
        {
            byte[] bytes = await EmailTicketService.LoadOrGeneratePosterBytesAsync(_httpClient, movie);
            Image? oldImg = picPosterPreview.Image;
            picPosterPreview.Image = EmailTicketService.BytesToBitmap(bytes);
            oldImg?.Dispose();
        }
        catch
        {
            // Bỏ qua nếu form đang đóng
        }
    }

    private void cboSelection_Changed(object? sender, EventArgs e)
    {
        if (sender == cboMovie)
        {
            LoadRoomsAndPosterForSelectedMovie();
            return;
        }
        RefreshSeatStates();
    }

    private string GetCurrentShowKey()
    {
        string movieTitle = (cboMovie.SelectedItem as Movie)?.Title ?? string.Empty;
        string room = cboRoom.SelectedItem?.ToString() ?? string.Empty;
        return $"{movieTitle}||{room}";
    }

    private void RefreshSeatStates()
    {
        _selectedSeats.Clear();
        string showKey = GetCurrentShowKey();
        _soldSeatsByShow.TryGetValue(showKey, out HashSet<string>? soldSeats);

        foreach (var kvp in _seatButtons)
        {
            string code = kvp.Key;
            Button btn = kvp.Value;

            if (soldSeats != null && soldSeats.Contains(code))
            {
                btn.Enabled = false;
                btn.BackColor = Color.FromArgb(231, 76, 60);
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.Enabled = true;
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
            }
        }

        UpdateSummary();
    }

    private void SeatButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not string seatCode) return;

        if (_selectedSeats.Contains(seatCode))
        {
            _selectedSeats.Remove(seatCode);
            btn.BackColor = Color.White;
            btn.ForeColor = Color.Black;
        }
        else
        {
            _selectedSeats.Add(seatCode);
            btn.BackColor = Color.FromArgb(230, 126, 34);
            btn.ForeColor = Color.White;
        }

        UpdateSummary();
    }

    private static decimal GetSeatPrice(string seatCode, decimal basePrice)
    {
        if (DiscountSeats.Contains(seatCode)) return basePrice * 0.25m;
        if (VipSeats.Contains(seatCode)) return basePrice * 2.0m;
        return basePrice;
    }

    private decimal CalculateTotal(decimal basePrice) =>
        _selectedSeats.Sum(s => GetSeatPrice(s, basePrice));

    private void UpdateSummary()
    {
        if (cboMovie.SelectedItem is not Movie movie || _selectedSeats.Count == 0)
        {
            lblSelectedInfo.Text = "Ghế đang chọn: Chưa chọn";
            lblTotalPrice.Text = "Tổng tiền: 0 VNĐ";
            return;
        }

        var sorted = _selectedSeats.OrderBy(s => s).ToList();
        decimal total = CalculateTotal(movie.BasePrice);
        lblSelectedInfo.Text = $"Ghế đang chọn: {string.Join(", ", sorted)} ({sorted.Count} vé)";
        lblTotalPrice.Text = $"Tổng tiền: {total:N0} VNĐ";
    }

    private async void btnBrowsePoster_Click(object? sender, EventArgs e)
    {
        if (cboMovie.SelectedItem is not Movie movie) return;

        using var ofd = new OpenFileDialog
        {
            Title = "Chọn ảnh Poster phim",
            Filter = "Hình ảnh (*.png;*.jpg;*.jpeg;*.webp;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.bmp|Tất cả (*.*)|*.*"
        };

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            movie.PosterUrl = ofd.FileName;
            await RefreshPosterPreviewAsync(movie);
        }
    }

    private void btnConfigSmtp_Click(object? sender, EventArgs e)
    {
        using var configForm = new CauHinhSmtp(_smtpConfig);
        if (configForm.ShowDialog(this) == DialogResult.OK)
        {
            _saveConfigCallback();
            if (string.IsNullOrWhiteSpace(txtSlogan.Text))
                txtSlogan.Text = _smtpConfig.DefaultSlogan;
        }
    }

    private bool ValidateBookingInputs(out Movie? selectedMovie, out string customerName, out string customerEmail, out string slogan)
    {
        selectedMovie = cboMovie.SelectedItem as Movie;
        customerName = txtCustomerName.Text.Trim();
        customerEmail = txtCustomerEmail.Text.Trim();
        slogan = string.IsNullOrWhiteSpace(txtSlogan.Text)
            ? _smtpConfig.DefaultSlogan
            : txtSlogan.Text.Trim();

        if (string.IsNullOrEmpty(customerName))
        {
            MessageBox.Show("Vui lòng nhập họ và tên khách hàng.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCustomerName.Focus();
            return false;
        }

        if (!EmailTicketService.IsValidEmail(customerEmail))
        {
            MessageBox.Show("Vui lòng nhập địa chỉ Email khách hàng hợp lệ (vd: khachhang@gmail.com).", "Email không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCustomerEmail.Focus();
            return false;
        }

        if (selectedMovie == null || cboRoom.SelectedItem == null)
        {
            MessageBox.Show("Vui lòng chọn phim và phòng chiếu.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (_selectedSeats.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn ít nhất 1 ghế ngồi.", "Chưa chọn ghế",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private async void btnConfirm_Click(object? sender, EventArgs e)
    {
        if (!ValidateBookingInputs(out Movie? movie, out string customerName, out string customerEmail, out string slogan) ||
            movie == null)
        {
            return;
        }

        bool shouldSendEmail = _smtpConfig.IsConfigured;
        if (!shouldSendEmail)
        {
            DialogResult setupChoice = MessageBox.Show(
                "Chưa cấu hình tài khoản SMTP (Gmail + App Password) để gửi email xác nhận.\n\n" +
                "• Chọn YES để mở màn hình Cấu hình SMTP ngay bây giờ.\n" +
                "• Chọn NO để tiếp tục xử lý mà không gửi mail (lưu vé tại quầy).",
                "Chưa cấu hình Email SMTP",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (setupChoice == DialogResult.Cancel) return;

            if (setupChoice == DialogResult.Yes)
            {
                btnConfigSmtp_Click(sender, e);
                shouldSendEmail = _smtpConfig.IsConfigured;
                if (!shouldSendEmail)
                {
                    DialogResult saveOnly = MessageBox.Show(
                        "SMTP vẫn chưa được cấu hình đầy đủ. Bạn có muốn chỉ lưu vé tại quầy (trạng thái Chưa gửi mail) không?",
                        "Xác nhận lưu vé",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (saveOnly != DialogResult.Yes) return;
                }
            }
        }

        string showKey = GetCurrentShowKey();
        if (!_soldSeatsByShow.ContainsKey(showKey))
            _soldSeatsByShow[showKey] = new HashSet<string>();

        var bookedSeats = _selectedSeats.OrderBy(s => s).ToList();
        foreach (string seat in bookedSeats)
            _soldSeatsByShow[showKey].Add(seat);

        decimal total = CalculateTotal(movie.BasePrice);
        string roomName = cboRoom.SelectedItem?.ToString() ?? string.Empty;

        var record = new BookingRecord
        {
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            MovieTitle = movie.Title,
            PosterUrl = movie.PosterUrl,
            Room = roomName,
            Seats = bookedSeats,
            TotalAmount = total,
            Slogan = slogan,
            EmailSent = false,
            BookedAt = DateTime.Now
        };

        SetBusyState(true, "Đang gửi mail...");
        string? emailError = null;

        try
        {
            if (shouldSendEmail)
            {
                await EmailTicketService.SendBookingConfirmationAsync(_httpClient, _smtpConfig, record, movie);
                record.EmailSent = true;
            }
        }
        catch (Exception ex)
        {
            emailError = ex.Message;
            record.EmailSent = false;
        }
        finally
        {
            SetBusyState(false, "Xác nhận đặt vé");
        }

        _onBookingConfirmed?.Invoke(record);

        string summaryBody =
            $"Khách hàng: {customerName}\n" +
            $"Email: {customerEmail}\n" +
            $"Phim: {movie.Title}\n" +
            $"Phòng chiếu: {roomName}\n" +
            $"Vé đã đặt: {string.Join(", ", bookedSeats)} ({bookedSeats.Count} vé)\n" +
            $"Tổng thanh toán: {total:N0} VNĐ\n" +
            $"Lời chúc / Slogan: {slogan}";

        if (record.EmailSent)
        {
            MessageBox.Show(
                $"ĐẶT VÉ & GỬI EMAIL THÀNH CÔNG!\n\n{summaryBody}\n\n" +
                $"Hệ thống đã gửi 1 email xác nhận (gộp {bookedSeats.Count} ghế kèm Poster phim) tới {customerEmail}.",
                "Đặt vé thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        else if (!shouldSendEmail)
        {
            MessageBox.Show(
                $"ĐÃ LƯU VÉ TẠI QUẦY (CHƯA GỬI EMAIL)\n\n{summaryBody}\n\n" +
                "Bạn có thể cấu hình SMTP rồi gửi lại email trong mục \"Lịch sử & Xuất vé\".",
                "Đã lưu đặt vé",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show(
                $"ĐÃ GIỮ GHẾ & LƯU VÉ, NHƯNG GỬI EMAIL THẤT BẠI!\n\n{summaryBody}\n\n" +
                $"Chi tiết lỗi SMTP: {emailError}\n\n" +
                "Gợi ý: Kiểm tra lại Gmail App Password (16 ký tự), kết nối mạng hoặc gửi lại trong \"Lịch sử & Xuất vé\".",
                "Cảnh báo gửi Email",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        txtCustomerName.Clear();
        txtCustomerEmail.Clear();
        RefreshSeatStates();
    }

    private void SetBusyState(bool busy, string confirmButtonText)
    {
        btnConfirm.Enabled = !busy;
        btnConfirm.Text = confirmButtonText;
        btnExportInfo.Enabled = !busy;
        btnConfigSmtp.Enabled = !busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void btnExportInfo_Click(object? sender, EventArgs e)
    {
        if (_bookingHistory.Count == 0)
        {
            MessageBox.Show("Chưa có vé nào được đặt.", "Thông tin vé",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var infoForm = new Form
        {
            Text = "Lịch sử đặt vé & Gửi lại Email xác nhận",
            Size = new Size(780, 500),
            StartPosition = FormStartPosition.CenterParent
        };

        var txtInfo = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10F)
        };

        void RefreshReportText()
        {
            BookingRecord highest = _bookingHistory.OrderByDescending(b => b.TotalAmount).First();
            var sb = new StringBuilder();
            sb.AppendLine("DANH SÁCH CÁC VÉ ĐÃ ĐƯỢC ĐẶT:");
            sb.AppendLine("--------------------------------------------------------------------------");
            for (int i = 0; i < _bookingHistory.Count; i++)
            {
                BookingRecord b = _bookingHistory[i];
                string mailState = b.EmailSent ? "Đã gửi mail" : "Chưa gửi mail";
                sb.AppendLine(
                    $"{i + 1}. {b.CustomerName} ({b.CustomerEmail}) | {b.MovieTitle} | {b.Room} | " +
                    $"Ghế: {string.Join(", ", b.Seats)} | {b.TotalAmount:N0} VNĐ | [{mailState}]");
            }

            sb.AppendLine();
            sb.AppendLine("HÓA ĐƠN CÓ GIÁ TRỊ CAO NHẤT:");
            sb.AppendLine("--------------------------------------------------------------------------");
            sb.AppendLine($"Khách hàng: {highest.CustomerName} ({highest.CustomerEmail})");
            sb.AppendLine($"Phim: {highest.MovieTitle}");
            sb.AppendLine($"Phòng: {highest.Room}");
            sb.AppendLine($"Ghế đã đặt: {string.Join(", ", highest.Seats)}");
            sb.AppendLine($"Tổng tiền: {highest.TotalAmount:N0} VNĐ");
            txtInfo.Text = sb.ToString();
        }

        RefreshReportText();

        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            Padding = new Padding(12, 10, 12, 10)
        };

        var lblSelect = new Label
        {
            AutoSize = true,
            Location = new Point(12, 18),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "Chọn vé gửi lại:"
        };

        var cboBookings = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(126, 14),
            Size = new Size(320, 26),
            Font = new Font("Segoe UI", 9.5F)
        };

        void ReloadCombo()
        {
            cboBookings.Items.Clear();
            for (int i = 0; i < _bookingHistory.Count; i++)
            {
                BookingRecord b = _bookingHistory[i];
                string flag = b.EmailSent ? "✓" : "!";
                cboBookings.Items.Add($"#{i + 1} [{flag}] {b.CustomerName} - {b.MovieTitle} ({string.Join(", ", b.Seats)})");
            }
            if (cboBookings.Items.Count > 0)
                cboBookings.SelectedIndex = cboBookings.Items.Count - 1;
        }

        ReloadCombo();

        var btnPreview = new Button
        {
            BackColor = SystemColors.ScrollBar,
            ForeColor = SystemColors.ControlText,
            UseVisualStyleBackColor = false,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Location = new Point(456, 11),
            Size = new Size(134, 34),
            Text = "Xem mẫu Email",
            Cursor = Cursors.Hand
        };

        btnPreview.Click += async (_, _) =>
        {
            int idx = cboBookings.SelectedIndex;
            if (idx < 0 || idx >= _bookingHistory.Count) return;

            BookingRecord target = _bookingHistory[idx];
            Movie matchedMovie = _movies.FirstOrDefault(m => m.Title == target.MovieTitle)
                                 ?? new Movie { Title = target.MovieTitle, PosterUrl = target.PosterUrl };

            btnPreview.Enabled = false;
            try
            {
                string html = await EmailTicketService.BuildPreviewHtmlAsync(_httpClient, target, matchedMovie);
                string subject = $"[Xác nhận đặt vé] {target.MovieTitle} - Ghế: {string.Join(", ", target.Seats)}";
                using var previewForm = new XemTruocEmail(subject, html);
                previewForm.ShowDialog(infoForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tạo bản xem trước: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnPreview.Enabled = true;
            }
        };

        var btnResend = new Button
        {
            BackColor = SystemColors.ScrollBar,
            ForeColor = SystemColors.ControlText,
            UseVisualStyleBackColor = false,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Location = new Point(600, 11),
            Size = new Size(150, 34),
            Text = "Gửi lại Email",
            Cursor = Cursors.Hand
        };

        btnResend.Click += async (_, _) =>
        {
            int idx = cboBookings.SelectedIndex;
            if (idx < 0 || idx >= _bookingHistory.Count) return;

            if (!_smtpConfig.IsConfigured)
            {
                MessageBox.Show("Vui lòng cấu hình SMTP trước khi gửi email.", "Chưa cấu hình SMTP",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookingRecord target = _bookingHistory[idx];
            Movie matchedMovie = _movies.FirstOrDefault(m => m.Title == target.MovieTitle)
                                 ?? new Movie { Title = target.MovieTitle, PosterUrl = target.PosterUrl };

            btnResend.Enabled = false;
            btnResend.Text = "Đang gửi...";
            try
            {
                await EmailTicketService.SendBookingConfirmationAsync(_httpClient, _smtpConfig, target, matchedMovie);
                target.EmailSent = true;
                _onBookingsUpdated?.Invoke();
                RefreshReportText();
                ReloadCombo();
                cboBookings.SelectedIndex = idx;
                MessageBox.Show($"Đã gửi lại email xác nhận tới {target.CustomerEmail}!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gửi lại email thất bại:\n{ex.Message}", "Lỗi SMTP",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnResend.Text = "Gửi lại Email xác nhận";
                btnResend.Enabled = true;
            }
        };

        pnlBottom.Controls.Add(lblSelect);
        pnlBottom.Controls.Add(cboBookings);
        pnlBottom.Controls.Add(btnPreview);
        pnlBottom.Controls.Add(btnResend);

        infoForm.Controls.Add(txtInfo);
        infoForm.Controls.Add(pnlBottom);
        infoForm.ShowDialog(this);
    }
}
