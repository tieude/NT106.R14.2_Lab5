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
            using var formBai1 = new Bai1();
            OpenChildForm(formBai1);
        }

        private void btnBai2_Click(object? sender, EventArgs e)
        {
            using var formBai2 = new Bai2();
            OpenChildForm(formBai2);
        }

        private void btnBai3_Click(object? sender, EventArgs e)
        {
            using var formBai3 = new Bai3();
            OpenChildForm(formBai3);
        }

        private void btnBai4_Click(object? sender, EventArgs e)
        {
            using var formBai4 = new Bai4();
            OpenChildForm(formBai4);
        }

        private void btnBai5_Click(object? sender, EventArgs e)
        {
            using var formBai5 = new HomNayAnGi.MainForm();
            OpenChildForm(formBai5);
        }

        private void btnBai6_Click(object? sender, EventArgs e)
        {
            using var formBai6 = new Bai6();
            OpenChildForm(formBai6);
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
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
