namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBai1_Click(object? sender, EventArgs e)
        {
            using var formBai1 = new Bai1.Bai1();
            OpenChildForm(formBai1);
        }

        private void btnBai2_Click(object? sender, EventArgs e)
        {
            using var formBai2 = new Bai2.Bai2();
            OpenChildForm(formBai2);
        }

        private void btnBai3_Click(object? sender, EventArgs e)
        {
            // TODO: Khi thành viên nhóm hoàn thành Bài 3, thay bằng:
            // using var formBai3 = new Bai3();
            // OpenChildForm(formBai3);
            ShowPendingMessage("Bài 3: Đọc Mail (POP3)");
        }

        private void btnBai4_Click(object? sender, EventArgs e)
        {
            // TODO: Khi thành viên nhóm hoàn thành Bài 4, thay bằng:
            // using var formBai4 = new Bai4();
            // OpenChildForm(formBai4);
            ShowPendingMessage("Bài 4: Quản lý phòng vé");
        }

        private void btnBai5_Click(object? sender, EventArgs e)
        {
            // TODO: Khi thành viên nhóm hoàn thành Bài 5, thay bằng:
            // using var formBai5 = new Bai5();
            // OpenChildForm(formBai5);
            ShowPendingMessage("Bài 5: Hôm nay ăn gì?");
        }

        private void btnBai6_Click(object? sender, EventArgs e)
        {
            // TODO: Khi thành viên nhóm hoàn thành Bài 6, thay bằng:
            // using var formBai6 = new Bai6();
            // OpenChildForm(formBai6);
            ShowPendingMessage("Bài 6: Email Client");
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private static void ShowPendingMessage(string baiTitle)
        {
            MessageBox.Show(
                $"{baiTitle} chưa được tích hợp vào form điều hướng.\nVui lòng gắn form tương ứng khi thành viên nhóm hoàn thành.",
                "Chưa tích hợp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OpenChildForm(Form childForm)
        {
            Hide();
            try
            {
                childForm.ShowDialog(this);
            }
            finally
            {
                Show();
                Activate();
            }
        }
    }
}
