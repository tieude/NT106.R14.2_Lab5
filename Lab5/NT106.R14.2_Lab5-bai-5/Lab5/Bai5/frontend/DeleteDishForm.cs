namespace HomNayAnGi;

public class DeleteDishForm : Form
{
    private readonly ApiClient _api;
    private readonly NumericUpDown _numMonId = new();
    private readonly TextBox _txtHoTen = new();
    private readonly TextBox _txtEmailGui = new();
    private readonly TextBox _txtAppPassword = new();
    private readonly CheckBox _chkShowPass = new();
    private readonly TextBox _txtEmailNhan = new();
    private readonly Button _btnGui = new();
    private readonly Button _btnHuy = new();

    public DeleteDishForm(ApiClient api, int? selectedDishId, string defaultEmail, string defaultAppPassword)
    {
        _api = api;
        Text = "Xóa món ăn (Gửi Email Yêu Cầu Xóa)";
        Size = new Size(520, 340);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout(selectedDishId, defaultEmail, defaultAppPassword);
    }

    private void InitializeLayout(int? selectedDishId, string defaultEmail, string defaultAppPassword)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 3,
            RowCount = 6
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));

        panel.Controls.Add(new Label { Text = "ID món cần xóa (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
        _numMonId.Minimum = 1;
        _numMonId.Maximum = 999999;
        _numMonId.Value = selectedDishId is > 0 ? selectedDishId.Value : 1;
        _numMonId.Dock = DockStyle.Fill;
        panel.Controls.Add(_numMonId, 1, 0);
        panel.SetColumnSpan(_numMonId, 2);

        panel.Controls.Add(new Label { Text = "Họ và tên người gửi:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
        _txtHoTen.Dock = DockStyle.Fill;
        _txtHoTen.PlaceholderText = "Để trống sẽ mặc định là \"Người ẩn danh\"";
        panel.Controls.Add(_txtHoTen, 1, 1);
        panel.SetColumnSpan(_txtHoTen, 2);

        panel.Controls.Add(new Label { Text = "Email người gửi (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 2);
        _txtEmailGui.Dock = DockStyle.Fill;
        _txtEmailGui.Text = defaultEmail;
        panel.Controls.Add(_txtEmailGui, 1, 2);
        panel.SetColumnSpan(_txtEmailGui, 2);

        panel.Controls.Add(new Label { Text = "App Password (*):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 3);
        _txtAppPassword.Dock = DockStyle.Fill;
        _txtAppPassword.UseSystemPasswordChar = true;
        _txtAppPassword.Text = defaultAppPassword;
        panel.Controls.Add(_txtAppPassword, 1, 3);
        _chkShowPass.Text = "Hiện";
        _chkShowPass.AutoSize = true;
        _chkShowPass.Anchor = AnchorStyles.Left;
        _chkShowPass.CheckedChanged += (_, _) => _txtAppPassword.UseSystemPasswordChar = !_chkShowPass.Checked;
        panel.Controls.Add(_chkShowPass, 2, 3);

        panel.Controls.Add(new Label { Text = "Email người nhận:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 4);
        _txtEmailNhan.Dock = DockStyle.Fill;
        _txtEmailNhan.Text = ApiClient.DefaultAdminEmail;
        _txtEmailNhan.PlaceholderText = $"Mặc định: {ApiClient.DefaultAdminEmail}";
        panel.Controls.Add(_txtEmailNhan, 1, 4);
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

        _btnGui.Text = "Gửi Email Xóa Món";
        _btnGui.Width = 170;
        _btnGui.Height = 34;
        _btnGui.BackColor = Color.FromArgb(211, 47, 47);
        _btnGui.ForeColor = Color.White;
        _btnGui.FlatStyle = FlatStyle.Flat;
        _btnGui.Click += BtnGui_Click;

        btnFlow.Controls.Add(_btnHuy);
        btnFlow.Controls.Add(_btnGui);
        panel.Controls.Add(btnFlow, 0, 5);
        panel.SetColumnSpan(btnFlow, 3);

        for (int i = 0; i < 5; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        }
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Controls.Add(panel);
    }

    private async void BtnGui_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtEmailGui.Text) || string.IsNullOrWhiteSpace(_txtAppPassword.Text))
        {
            MessageBox.Show("Vui lòng nhập Email người gửi và App Password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _btnGui.Enabled = false;
        _btnGui.Text = "Đang gửi...";
        try
        {
            var emailNhan = string.IsNullOrWhiteSpace(_txtEmailNhan.Text)
                ? ApiClient.DefaultAdminEmail
                : _txtEmailNhan.Text.Trim();
            await _api.SendDeleteEmailAsync(
                (int)_numMonId.Value,
                _txtHoTen.Text.Trim(),
                _txtEmailGui.Text.Trim(),
                _txtAppPassword.Text.Trim(),
                emailNhan
            );
            MessageBox.Show($"Đã gửi email yêu cầu xóa món ID {_numMonId.Value} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            _btnGui.Text = "Gửi Email Xóa Món";
        }
    }
}
