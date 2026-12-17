using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;

namespace Lab5
{
    public partial class Bai3 : Form
    {
        private const string Pop3Host = "pop.gmail.com";
        private const int Pop3Port = 995;
        private const int MailLimit = 10;   
        public Bai3()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập Email và Password (App password nếu dùng Gmail).");
                return;
            }

            btnLogin.Enabled = false;
            lvMail.Items.Clear();
            lblTotal.Text = "0";
            lblRecent.Text = "0";

            try
            {
                using (var client = new Pop3Client())
                {
                    await client.ConnectAsync(Pop3Host, Pop3Port, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(username, password);

                    int total = client.Count;
                    lblTotal.Text = total.ToString();

                    int recent = Math.Min(MailLimit, total);
                    for (int i = total - 1; i >= total - recent; i--)
                    {
                        MimeMessage message = await client.GetMessageAsync(i);
                        AddMailToListView(message);
                        lblRecent.Text = lvMail.Items.Count.ToString();
                    }

                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được mail: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
        private void AddMailToListView(MimeMessage message)
        {
            string subject = string.IsNullOrEmpty(message.Subject) ? "(Không có tiêu đề)" : message.Subject;

            var item = new ListViewItem(subject);
            item.SubItems.Add(message.From.ToString());
            item.SubItems.Add(message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss"));
            item.Tag = message;
            lvMail.Items.Add(item);
        }

        private void lvMail_DoubleClick(object sender, EventArgs e)
        {
            if (lvMail.SelectedItems.Count == 0) return;

            var message = lvMail.SelectedItems[0].Tag as MimeMessage;
            if (message == null) return;

            MessageBox.Show(message.TextBody ?? "(Email không có nội dung dạng văn bản)", message.Subject);
        }
    }
}
