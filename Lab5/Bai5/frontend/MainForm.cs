using System.ComponentModel;

namespace HomNayAnGi;

public class MainForm : Form
{
    private readonly ApiClient _api = new();
    private readonly BindingList<DishItem> _dishes = new();
    private CancellationTokenSource? _imageCts;
    private readonly System.Windows.Forms.Timer _pollTimer = new();
    private bool _isPolling;

    // 1. Email config controls
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtAppPassword = new();
    private readonly Button _btnTogglePass = new();
    private readonly Button _btnRefreshDishes = new();

    // 2. Dish list & buttons
    private readonly DataGridView _dgvDishes = new();
    private readonly Button _btnAddDish = new();
    private readonly Button _btnDeleteDish = new();
    private readonly Button _btnRandomDish = new();

    // 3. Preview / Random Dish spotlight
    private readonly GroupBox _grpSpotlight = new();
    private readonly PictureBox _picDish = new();
    private readonly Label _lblImageStatus = new();
    private readonly Label _lblDishTitle = new();
    private readonly Label _lblDishContributor = new();

    private readonly Label _lblStatus = new();

    public MainForm()
    {
        Text = "Hôm nay ăn gì? (Phiên bản 5) - Đóng góp & Duyệt món qua Email";
        Size = new Size(1180, 680);
        MinimumSize = new Size(980, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);

        BuildUi();
        ConfigurePollingTimer();
        Load += async (_, _) =>
        {
            await LoadDishesAsync();
            _pollTimer.Start();
        };
        FormClosing += (_, _) =>
        {
            _pollTimer.Stop();
            _pollTimer.Dispose();
        };
    }

    private void ConfigurePollingTimer()
    {
        _pollTimer.Interval = 12000;
        _pollTimer.Tick += async (_, _) => await PollDishesAsync();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));   // Top: Email config
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Middle: Dishes + Spotlight
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));   // Status bar

        // --- 1. KHU VỰC CẤU HÌNH TÀI KHOẢN EMAIL ---
        var grpEmail = new GroupBox
        {
            Text = "1. Cấu hình Tài khoản Email (Gmail SMTP)",
            Dock = DockStyle.Fill,
            Padding = new Padding(10, 6, 10, 6),
            BackColor = Color.White
        };
        var emailPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1
        };
        emailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        emailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        emailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        emailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        emailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        emailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));

        emailPanel.Controls.Add(new Label { Text = "Email của bạn:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
        _txtEmail.Dock = DockStyle.Fill;
        _txtEmail.Margin = new Padding(4, 12, 10, 4);
        _txtEmail.PlaceholderText = "example@gmail.com";
        emailPanel.Controls.Add(_txtEmail, 1, 0);

        emailPanel.Controls.Add(new Label { Text = "App Password (2FA):", Anchor = AnchorStyles.Left, AutoSize = true }, 2, 0);
        _txtAppPassword.Dock = DockStyle.Fill;
        _txtAppPassword.Margin = new Padding(4, 12, 4, 4);
        _txtAppPassword.UseSystemPasswordChar = true;
        _txtAppPassword.PlaceholderText = "16 ký tự App Password";
        emailPanel.Controls.Add(_txtAppPassword, 3, 0);

        _btnTogglePass.Text = "Hiện";
        _btnTogglePass.Dock = DockStyle.Fill;
        _btnTogglePass.Margin = new Padding(2, 10, 10, 8);
        _btnTogglePass.Click += (_, _) =>
        {
            _txtAppPassword.UseSystemPasswordChar = !_txtAppPassword.UseSystemPasswordChar;
            _btnTogglePass.Text = _txtAppPassword.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        };
        emailPanel.Controls.Add(_btnTogglePass, 4, 0);

        _btnRefreshDishes.Text = "Tải lại DS";
        _btnRefreshDishes.Dock = DockStyle.Fill;
        _btnRefreshDishes.Margin = new Padding(2, 8, 0, 6);
        _btnRefreshDishes.Click += async (_, _) => await LoadDishesAsync();
        emailPanel.Controls.Add(_btnRefreshDishes, 5, 0);

        grpEmail.Controls.Add(emailPanel);
        root.Controls.Add(grpEmail, 0, 0);

        // --- 2 & 3. KHU VỰC DANH SÁCH MÓN ĂN & XEM TRƯỚC / CHỌN NGẪU NHIÊN ---
        var middleSplit = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 6, 0, 6)
        };
        middleSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        middleSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        // Left: Danh sách món ăn
        var grpDishes = new GroupBox
        {
            Text = "2. Danh sách món ăn hiện có (SQL Server)",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            BackColor = Color.White
        };
        var dishesLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        dishesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        dishesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        ConfigureDishesGrid();
        dishesLayout.Controls.Add(_dgvDishes, 0, 0);

        var dishButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 6, 0, 0)
        };

        _btnAddDish.Text = "Thêm món (Gửi Mail)";
        _btnAddDish.Width = 165;
        _btnAddDish.Height = 36;
        _btnAddDish.BackColor = Color.FromArgb(46, 125, 50);
        _btnAddDish.ForeColor = Color.White;
        _btnAddDish.FlatStyle = FlatStyle.Flat;
        _btnAddDish.Click += BtnAddDish_Click;

        _btnDeleteDish.Text = "Xóa món (Gửi Mail)";
        _btnDeleteDish.Width = 165;
        _btnDeleteDish.Height = 36;
        _btnDeleteDish.BackColor = Color.FromArgb(211, 47, 47);
        _btnDeleteDish.ForeColor = Color.White;
        _btnDeleteDish.FlatStyle = FlatStyle.Flat;
        _btnDeleteDish.Click += BtnDeleteDish_Click;

        _btnRandomDish.Text = "Hôm nay ăn gì? (Chọn ngẫu nhiên)";
        _btnRandomDish.Width = 245;
        _btnRandomDish.Height = 36;
        _btnRandomDish.BackColor = Color.FromArgb(245, 124, 0);
        _btnRandomDish.ForeColor = Color.White;
        _btnRandomDish.FlatStyle = FlatStyle.Flat;
        _btnRandomDish.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _btnRandomDish.Click += BtnRandomDish_Click;

        dishButtons.Controls.Add(_btnAddDish);
        dishButtons.Controls.Add(_btnDeleteDish);
        dishButtons.Controls.Add(_btnRandomDish);
        dishesLayout.Controls.Add(dishButtons, 0, 1);

        grpDishes.Controls.Add(dishesLayout);
        middleSplit.Controls.Add(grpDishes, 0, 0);

        // Right: Spotlight / Preview PictureBox
        _grpSpotlight.Text = "3. Xem trước món ăn / Gợi ý hôm nay";
        _grpSpotlight.Dock = DockStyle.Fill;
        _grpSpotlight.Padding = new Padding(10);
        _grpSpotlight.BackColor = Color.White;

        var spotlightLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };
        spotlightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        spotlightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        spotlightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        spotlightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));

        _lblDishTitle.Text = "Chọn một món ăn hoặc bấm \"Hôm nay ăn gì?\"";
        _lblDishTitle.Dock = DockStyle.Fill;
        _lblDishTitle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _lblDishTitle.ForeColor = Color.FromArgb(33, 33, 33);
        _lblDishTitle.TextAlign = ContentAlignment.MiddleCenter;
        spotlightLayout.Controls.Add(_lblDishTitle, 0, 0);

        _lblDishContributor.Text = string.Empty;
        _lblDishContributor.Dock = DockStyle.Fill;
        _lblDishContributor.ForeColor = Color.DimGray;
        _lblDishContributor.TextAlign = ContentAlignment.MiddleCenter;
        spotlightLayout.Controls.Add(_lblDishContributor, 0, 1);

        _picDish.Dock = DockStyle.Fill;
        _picDish.SizeMode = PictureBoxSizeMode.Zoom;
        _picDish.BackColor = Color.FromArgb(248, 249, 250);
        _picDish.BorderStyle = BorderStyle.FixedSingle;
        spotlightLayout.Controls.Add(_picDish, 0, 2);

        _lblImageStatus.Text = string.Empty;
        _lblImageStatus.Dock = DockStyle.Fill;
        _lblImageStatus.ForeColor = Color.Firebrick;
        _lblImageStatus.TextAlign = ContentAlignment.MiddleCenter;
        _lblImageStatus.Visible = false;
        spotlightLayout.Controls.Add(_lblImageStatus, 0, 3);

        _grpSpotlight.Controls.Add(spotlightLayout);
        middleSplit.Controls.Add(_grpSpotlight, 1, 0);

        root.Controls.Add(middleSplit, 0, 1);

        // Status bar
        _lblStatus.Text = "Sẵn sàng.";
        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.ForeColor = Color.DimGray;
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_lblStatus, 0, 2);

        Controls.Add(root);
    }

    private void ConfigureDishesGrid()
    {
        _dgvDishes.Dock = DockStyle.Fill;
        _dgvDishes.AutoGenerateColumns = false;
        _dgvDishes.AllowUserToAddRows = false;
        _dgvDishes.AllowUserToDeleteRows = false;
        _dgvDishes.ReadOnly = true;
        _dgvDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvDishes.MultiSelect = false;
        _dgvDishes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvDishes.RowHeadersVisible = false;
        _dgvDishes.BackgroundColor = Color.White;

        _dgvDishes.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DishItem.Id),
            HeaderText = "ID",
            FillWeight = 12
        });
        _dgvDishes.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DishItem.TenMon),
            HeaderText = "Tên món",
            FillWeight = 32
        });
        _dgvDishes.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DishItem.HinhAnhHienThi),
            HeaderText = "Ảnh món",
            FillWeight = 34
        });
        _dgvDishes.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DishItem.NguoiDongGop),
            HeaderText = "Người đóng góp",
            FillWeight = 22
        });

        _dgvDishes.DataSource = _dishes;
        _dgvDishes.SelectionChanged += DgvDishes_SelectionChanged;
    }

    private static bool AreDishesEqual(IList<DishItem> current, IList<DishItem> latest)
    {
        if (current.Count != latest.Count)
        {
            return false;
        }
        for (int i = 0; i < current.Count; i++)
        {
            if (current[i].Id != latest[i].Id ||
                current[i].TenMon != latest[i].TenMon ||
                current[i].HinhAnh != latest[i].HinhAnh ||
                current[i].NguoiDongGop != latest[i].NguoiDongGop)
            {
                return false;
            }
        }
        return true;
    }

    private async Task LoadDishesAsync(bool silent = false)
    {
        if (!silent)
        {
            _btnRefreshDishes.Enabled = false;
        }
        try
        {
            if (!silent)
            {
                _lblStatus.Text = "Đang đồng bộ email đóng góp và tải danh sách món ăn...";
            }

            int? selectedId = (_dgvDishes.CurrentRow?.DataBoundItem as DishItem)?.Id;
            var items = await _api.GetDishesAsync();

            if (silent && AreDishesEqual(_dishes, items))
            {
                return;
            }

            _dgvDishes.SuspendLayout();
            _dishes.RaiseListChangedEvents = false;
            try
            {
                _dishes.Clear();
                foreach (var item in items)
                {
                    _dishes.Add(item);
                }
            }
            finally
            {
                _dishes.RaiseListChangedEvents = true;
                _dishes.ResetBindings();
                _dgvDishes.ResumeLayout();
            }

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in _dgvDishes.Rows)
                {
                    if (row.DataBoundItem is DishItem dish && dish.Id == selectedId.Value)
                    {
                        row.Selected = true;
                        _dgvDishes.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            _lblStatus.Text = silent
                ? $"Danh sách món ăn vừa được cập nhật tự động ({items.Count} món)."
                : $"Đã tải {items.Count} món ăn.";
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                _lblStatus.Text = "Lỗi kết nối Backend.";
                MessageBox.Show($"Không thể tải danh sách món ăn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!silent)
            {
                _btnRefreshDishes.Enabled = true;
            }
        }
    }

    private async Task PollDishesAsync()
    {
        if (_isPolling || IsDisposed)
        {
            return;
        }

        _isPolling = true;
        try
        {
            await LoadDishesAsync(silent: true);
        }
        catch
        {
            // Ignore transient polling errors so the user is not interrupted
        }
        finally
        {
            _isPolling = false;
        }
    }

    private async void DgvDishes_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvDishes.CurrentRow?.DataBoundItem is DishItem dish)
        {
            await ShowDishInSpotlightAsync(dish, isRandom: false);
        }
    }

    private async Task ShowDishInSpotlightAsync(DishItem dish, bool isRandom)
    {
        _grpSpotlight.Text = isRandom
            ? "3. HÔM NAY ĂN GÌ? (GỢI Ý NGẪU NHIÊN)"
            : "3. Xem trước món ăn";
        _lblDishTitle.Text = $"[{dish.Id}] {dish.TenMon}";
        _lblDishTitle.ForeColor = isRandom ? Color.FromArgb(230, 81, 0) : Color.FromArgb(33, 33, 33);
        _lblDishContributor.Text = $"Đóng góp bởi: {dish.NguoiDongGop}";

        _imageCts?.Cancel();
        _imageCts?.Dispose();
        _imageCts = new CancellationTokenSource();
        await ImageLoader.LoadIntoPictureBoxAsync(_picDish, _lblImageStatus, dish.HinhAnh, _imageCts.Token);
    }

    private void BtnAddDish_Click(object? sender, EventArgs e)
    {
        using var form = new AddDishForm(_api, _txtEmail.Text.Trim(), _txtAppPassword.Text.Trim());
        form.ShowDialog(this);
    }

    private void BtnDeleteDish_Click(object? sender, EventArgs e)
    {
        int? selectedId = (_dgvDishes.CurrentRow?.DataBoundItem as DishItem)?.Id;
        using var form = new DeleteDishForm(_api, selectedId, _txtEmail.Text.Trim(), _txtAppPassword.Text.Trim());
        form.ShowDialog(this);
    }

    private async void BtnRandomDish_Click(object? sender, EventArgs e)
    {
        _btnRandomDish.Enabled = false;
        try
        {
            _lblStatus.Text = "Đang chọn ngẫu nhiên món ăn...";
            var dish = await _api.GetRandomDishAsync();
            if (dish != null)
            {
                await ShowDishInSpotlightAsync(dish, isRandom: true);
                _lblStatus.Text = $"Gợi ý hôm nay: {dish.TenMon}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể chọn món ngẫu nhiên:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _btnRandomDish.Enabled = true;
        }
    }
}
