using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormLogin : Form
    {
        private readonly TextBox txtUser = new();
        private readonly TextBox txtPass = new();
        private readonly Button btnLogin = new();

        public FormLogin()
        {
            Text = "Ðãng nh?p h? th?ng";
            Size = new Size(420, 260);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(new Label
            {
                Text = "Tài kho?n:",
                Location = new Point(35, 40),
                AutoSize = true
            });
            txtUser.Location = new Point(145, 36);
            txtUser.Size = new Size(220, 25);
            Controls.Add(txtUser);

            Controls.Add(new Label
            {
                Text = "M?t kh?u:",
                Location = new Point(35, 85),
                AutoSize = true
            });
            txtPass.Location = new Point(145, 81);
            txtPass.Size = new Size(220, 25);
            txtPass.UseSystemPasswordChar = true;
            Controls.Add(txtPass);

            btnLogin.Text = "Ðãng nh?p h? th?ng";
            btnLogin.Location = new Point(145, 130);
            btnLogin.Size = new Size(220, 35);
            btnLogin.Click += btnLogin_Click;
            Controls.Add(btnLogin);

            AcceptButton = btnLogin;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui l?ng nh?p ð?y ð? tài kho?n và m?t kh?u!", "C?nh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (await ApiClientService.LoginAsync(username, password))
                {
                    MessageBox.Show($"Ðãng nh?p thành công v?i quy?n: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    using Form mainForm = SessionManager.CurrentRole == "Admin"
                        ? new FormAdminDashboard()
                        : new FormCategoryManagement();
                    Hide();
                    mainForm.ShowDialog();
                    Close();
                }
                else
                {
                    MessageBox.Show("Sai tài kho?n ho?c m?t kh?u!", "Ðãng nh?p th?t b?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i k?t n?i ð?n Server: " + ex.Message, "L?i h? th?ng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
