using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormAdminDashboard : Form
    {
        private readonly Label lblStatus = new();

        public FormAdminDashboard()
        {
            Text = "Dashboard Admin - Mini Supermarket";
            Size = new Size(720, 420);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);

            var title = new Label
            {
                Text = "DASHBOARD QU?N TR?",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(35, 30),
                AutoSize = true
            };
            Controls.Add(title);

            lblStatus.Text = "Ðang k?t n?i ð?n h? th?ng...";
            lblStatus.Location = new Point(40, 100);
            lblStatus.Size = new Size(620, 55);
            Controls.Add(lblStatus);

            var btnCategories = CreateButton("Qu?n l? danh m?c", 40, 190);
            btnCategories.Click += (sender, e) =>
            {
                using var form = new FormCategoryManagement();
                form.ShowDialog(this);
            };
            Controls.Add(btnCategories);

            var btnCustomers = CreateButton("Qu?n l? khách hàng", 260, 190);
            btnCustomers.Click += (sender, e) =>
            {
                using var form = new FormCustomerManagement();
                form.ShowDialog(this);
            };
            Controls.Add(btnCustomers);

            var btnClose = CreateButton("Ðãng xu?t", 480, 190);
            btnClose.Click += (sender, e) => Close();
            Controls.Add(btnClose);

            Load += FormAdminDashboard_Load;
        }

        private async void FormAdminDashboard_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Ch? Admin m?i ðý?c truy c?p Dashboard.", "T? ch?i truy c?p",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            try
            {
                var json = await ApiClientService.GetDataWithTokenAsync("categories/admin-dashboard");
                using var document = JsonDocument.Parse(json);
                lblStatus.Text = document.RootElement.GetProperty("message").GetString()
                    ?? "Ðãng nh?p Dashboard thành công.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Không th? t?i Dashboard: " + ex.Message;
            }
        }

        private static Button CreateButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(190, 50),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }
    }
}
