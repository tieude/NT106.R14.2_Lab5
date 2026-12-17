#nullable disable
namespace Lab5;

partial class DatVe
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblHeaderTitle = new Label();
        pnlFooter = new Panel();
        lblSelectedInfo = new Label();
        lblTotalPrice = new Label();
        btnConfigSmtp = new Button();
        btnExportInfo = new Button();
        btnConfirm = new Button();
        pnlBody = new Panel();
        grpSeats = new GroupBox();
        tlpSeats = new TableLayoutPanel();
        lblScreen = new Label();
        grpInfo = new GroupBox();
        lblLegend = new Label();
        txtSlogan = new TextBox();
        lblSlogan = new Label();
        btnBrowsePoster = new Button();
        picPosterPreview = new PictureBox();
        lblBasePrice = new Label();
        cboRoom = new ComboBox();
        lblRoom = new Label();
        cboMovie = new ComboBox();
        lblMovie = new Label();
        txtCustomerEmail = new TextBox();
        lblCustomerEmail = new Label();
        txtCustomerName = new TextBox();
        lblCustomerName = new Label();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        grpSeats.SuspendLayout();
        grpInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picPosterPreview).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = SystemColors.Window;
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(900, 66);
        pnlHeader.TabIndex = 0;

        lblHeaderTitle.Dock = DockStyle.Fill;
        lblHeaderTitle.Font = new Font("Sitka Text Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.Brown;
        lblHeaderTitle.Location = new Point(0, 0);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(900, 66);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "ĐẶT VÉ XEM PHIM";
        lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

        // pnlFooter
        pnlFooter.BackColor = SystemColors.Window;
        pnlFooter.BorderStyle = BorderStyle.FixedSingle;
        pnlFooter.Controls.Add(lblSelectedInfo);
        pnlFooter.Controls.Add(lblTotalPrice);
        pnlFooter.Controls.Add(btnConfigSmtp);
        pnlFooter.Controls.Add(btnExportInfo);
        pnlFooter.Controls.Add(btnConfirm);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 498);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(15, 10, 15, 10);
        pnlFooter.Size = new Size(900, 82);
        pnlFooter.TabIndex = 1;

        lblSelectedInfo.AutoSize = true;
        lblSelectedInfo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSelectedInfo.Location = new Point(16, 12);
        lblSelectedInfo.Name = "lblSelectedInfo";
        lblSelectedInfo.Size = new Size(194, 20);
        lblSelectedInfo.TabIndex = 0;
        lblSelectedInfo.Text = "Ghế đang chọn: Chưa chọn";

        lblTotalPrice.AutoSize = true;
        lblTotalPrice.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTotalPrice.ForeColor = Color.Brown;
        lblTotalPrice.Location = new Point(16, 42);
        lblTotalPrice.Name = "lblTotalPrice";
        lblTotalPrice.Size = new Size(156, 25);
        lblTotalPrice.TabIndex = 1;
        lblTotalPrice.Text = "Tổng tiền: 0 VNĐ";

        btnConfigSmtp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnConfigSmtp.BackColor = SystemColors.ScrollBar;
        btnConfigSmtp.Cursor = Cursors.Hand;
        btnConfigSmtp.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnConfigSmtp.ForeColor = SystemColors.ControlText;
        btnConfigSmtp.Location = new Point(382, 17);
        btnConfigSmtp.Name = "btnConfigSmtp";
        btnConfigSmtp.Size = new Size(150, 44);
        btnConfigSmtp.TabIndex = 2;
        btnConfigSmtp.Text = "Cấu hình Mail";
        btnConfigSmtp.UseVisualStyleBackColor = false;
        btnConfigSmtp.Click += btnConfigSmtp_Click;

        btnExportInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportInfo.BackColor = SystemColors.ScrollBar;
        btnExportInfo.Cursor = Cursors.Hand;
        btnExportInfo.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnExportInfo.ForeColor = SystemColors.ControlText;
        btnExportInfo.Location = new Point(542, 17);
        btnExportInfo.Name = "btnExportInfo";
        btnExportInfo.Size = new Size(164, 44);
        btnExportInfo.TabIndex = 3;
        btnExportInfo.Text = "Xuất thông tin";
        btnExportInfo.UseVisualStyleBackColor = false;
        btnExportInfo.Click += btnExportInfo_Click;

        btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnConfirm.BackColor = SystemColors.ScrollBar;
        btnConfirm.Cursor = Cursors.Hand;
        btnConfirm.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnConfirm.ForeColor = SystemColors.ControlText;
        btnConfirm.Location = new Point(716, 17);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(168, 44);
        btnConfirm.TabIndex = 4;
        btnConfirm.Text = "Xác nhận đặt vé";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Click += btnConfirm_Click;

        // pnlBody
        pnlBody.BackColor = SystemColors.Window;
        pnlBody.Controls.Add(grpSeats);
        pnlBody.Controls.Add(grpInfo);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 66);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new Padding(15, 6, 15, 12);
        pnlBody.Size = new Size(900, 432);
        pnlBody.TabIndex = 2;

        // grpSeats
        grpSeats.Controls.Add(tlpSeats);
        grpSeats.Controls.Add(lblScreen);
        grpSeats.Dock = DockStyle.Fill;
        grpSeats.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpSeats.Location = new Point(390, 6);
        grpSeats.Name = "grpSeats";
        grpSeats.Padding = new Padding(12);
        grpSeats.Size = new Size(495, 414);
        grpSeats.TabIndex = 1;
        grpSeats.TabStop = false;
        grpSeats.Text = "Sơ đồ ghế ngồi";

        lblScreen.BackColor = SystemColors.ScrollBar;
        lblScreen.BorderStyle = BorderStyle.FixedSingle;
        lblScreen.Dock = DockStyle.Top;
        lblScreen.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblScreen.ForeColor = SystemColors.ControlText;
        lblScreen.Location = new Point(12, 26);
        lblScreen.Name = "lblScreen";
        lblScreen.Size = new Size(471, 30);
        lblScreen.TabIndex = 0;
        lblScreen.Text = "MÀN HÌNH CHIẾU";
        lblScreen.TextAlign = ContentAlignment.MiddleCenter;

        tlpSeats.ColumnCount = 5;
        tlpSeats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpSeats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpSeats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpSeats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpSeats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpSeats.Dock = DockStyle.Fill;
        tlpSeats.Location = new Point(12, 56);
        tlpSeats.Name = "tlpSeats";
        tlpSeats.Padding = new Padding(8, 16, 8, 8);
        tlpSeats.RowCount = 3;
        tlpSeats.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tlpSeats.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tlpSeats.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        tlpSeats.Size = new Size(471, 346);
        tlpSeats.TabIndex = 1;

        // grpInfo
        grpInfo.Controls.Add(lblLegend);
        grpInfo.Controls.Add(txtSlogan);
        grpInfo.Controls.Add(lblSlogan);
        grpInfo.Controls.Add(btnBrowsePoster);
        grpInfo.Controls.Add(picPosterPreview);
        grpInfo.Controls.Add(lblBasePrice);
        grpInfo.Controls.Add(cboRoom);
        grpInfo.Controls.Add(lblRoom);
        grpInfo.Controls.Add(cboMovie);
        grpInfo.Controls.Add(lblMovie);
        grpInfo.Controls.Add(txtCustomerEmail);
        grpInfo.Controls.Add(lblCustomerEmail);
        grpInfo.Controls.Add(txtCustomerName);
        grpInfo.Controls.Add(lblCustomerName);
        grpInfo.Dock = DockStyle.Left;
        grpInfo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpInfo.Location = new Point(15, 6);
        grpInfo.Name = "grpInfo";
        grpInfo.Size = new Size(375, 414);
        grpInfo.TabIndex = 0;
        grpInfo.TabStop = false;
        grpInfo.Text = "Thông tin đặt vé";

        lblCustomerName.AutoSize = true;
        lblCustomerName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCustomerName.Location = new Point(15, 26);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Size = new Size(109, 19);
        lblCustomerName.TabIndex = 0;
        lblCustomerName.Text = "Tên khách hàng:";

        txtCustomerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtCustomerName.Location = new Point(15, 47);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.PlaceholderText = "Nhập họ tên khách hàng...";
        txtCustomerName.Size = new Size(344, 26);
        txtCustomerName.TabIndex = 1;

        lblCustomerEmail.AutoSize = true;
        lblCustomerEmail.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCustomerEmail.Location = new Point(15, 79);
        lblCustomerEmail.Name = "lblCustomerEmail";
        lblCustomerEmail.Size = new Size(118, 19);
        lblCustomerEmail.TabIndex = 2;
        lblCustomerEmail.Text = "Email khách hàng:";

        txtCustomerEmail.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtCustomerEmail.Location = new Point(15, 100);
        txtCustomerEmail.Name = "txtCustomerEmail";
        txtCustomerEmail.PlaceholderText = "Nhập email nhận vé...";
        txtCustomerEmail.Size = new Size(344, 26);
        txtCustomerEmail.TabIndex = 3;

        lblMovie.AutoSize = true;
        lblMovie.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMovie.Location = new Point(15, 132);
        lblMovie.Name = "lblMovie";
        lblMovie.Size = new Size(79, 19);
        lblMovie.TabIndex = 4;
        lblMovie.Text = "Chọn phim:";

        cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMovie.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cboMovie.Location = new Point(15, 153);
        cboMovie.Name = "cboMovie";
        cboMovie.Size = new Size(344, 27);
        cboMovie.TabIndex = 5;
        cboMovie.SelectedIndexChanged += cboSelection_Changed;

        lblRoom.AutoSize = true;
        lblRoom.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRoom.Location = new Point(15, 187);
        lblRoom.Name = "lblRoom";
        lblRoom.Size = new Size(92, 19);
        lblRoom.TabIndex = 6;
        lblRoom.Text = "Phòng chiếu:";

        cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRoom.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cboRoom.Location = new Point(15, 208);
        cboRoom.Name = "cboRoom";
        cboRoom.Size = new Size(230, 27);
        cboRoom.TabIndex = 7;
        cboRoom.SelectedIndexChanged += cboSelection_Changed;

        lblBasePrice.AutoSize = true;
        lblBasePrice.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblBasePrice.ForeColor = Color.Brown;
        lblBasePrice.Location = new Point(15, 243);
        lblBasePrice.Name = "lblBasePrice";
        lblBasePrice.Size = new Size(168, 19);
        lblBasePrice.TabIndex = 8;
        lblBasePrice.Text = "Giá vé chuẩn: 75,000 VNĐ";

        btnBrowsePoster.BackColor = SystemColors.ScrollBar;
        btnBrowsePoster.Cursor = Cursors.Hand;
        btnBrowsePoster.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnBrowsePoster.ForeColor = SystemColors.ControlText;
        btnBrowsePoster.Location = new Point(15, 271);
        btnBrowsePoster.Name = "btnBrowsePoster";
        btnBrowsePoster.Size = new Size(230, 30);
        btnBrowsePoster.TabIndex = 9;
        btnBrowsePoster.Text = "Đổi ảnh Poster...";
        btnBrowsePoster.UseVisualStyleBackColor = false;
        btnBrowsePoster.Click += btnBrowsePoster_Click;

        picPosterPreview.BackColor = Color.FromArgb(240, 240, 240);
        picPosterPreview.BorderStyle = BorderStyle.FixedSingle;
        picPosterPreview.Location = new Point(257, 187);
        picPosterPreview.Name = "picPosterPreview";
        picPosterPreview.Size = new Size(102, 114);
        picPosterPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picPosterPreview.TabIndex = 10;
        picPosterPreview.TabStop = false;

        lblSlogan.AutoSize = true;
        lblSlogan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSlogan.Location = new Point(15, 308);
        lblSlogan.Name = "lblSlogan";
        lblSlogan.Size = new Size(134, 19);
        lblSlogan.TabIndex = 11;
        lblSlogan.Text = "Lời chúc / Slogan rạp:";

        txtSlogan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtSlogan.Location = new Point(15, 329);
        txtSlogan.Name = "txtSlogan";
        txtSlogan.Size = new Size(344, 25);
        txtSlogan.TabIndex = 12;

        lblLegend.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblLegend.ForeColor = Color.DimGray;
        lblLegend.Location = new Point(15, 360);
        lblLegend.Name = "lblLegend";
        lblLegend.Size = new Size(344, 48);
        lblLegend.TabIndex = 13;
        lblLegend.Text =
            "• Vé vớt (A1,A5,C1,C5): 25% | Vé VIP (B2,B3,B4): 200%\r\n" +
            "• Vé thường: 100% | Trống: Trắng, Chọn: Cam, Đã đặt: Đỏ";

        // DatVe
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        ClientSize = new Size(900, 580);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "DatVe";
        StartPosition = FormStartPosition.CenterParent;
        Text = "DatVe";
        pnlHeader.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        pnlBody.ResumeLayout(false);
        grpSeats.ResumeLayout(false);
        grpInfo.ResumeLayout(false);
        grpInfo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picPosterPreview).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private Panel pnlFooter;
    private Label lblSelectedInfo;
    private Label lblTotalPrice;
    private Button btnConfigSmtp;
    private Button btnExportInfo;
    private Button btnConfirm;
    private Panel pnlBody;
    private GroupBox grpInfo;
    private Label lblLegend;
    private TextBox txtSlogan;
    private Label lblSlogan;
    private Button btnBrowsePoster;
    private PictureBox picPosterPreview;
    private Label lblBasePrice;
    private ComboBox cboRoom;
    private Label lblRoom;
    private ComboBox cboMovie;
    private Label lblMovie;
    private TextBox txtCustomerEmail;
    private Label lblCustomerEmail;
    private TextBox txtCustomerName;
    private Label lblCustomerName;
    private GroupBox grpSeats;
    private Label lblScreen;
    private TableLayoutPanel tlpSeats;
}
