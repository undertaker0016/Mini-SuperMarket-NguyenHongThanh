using System;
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
            Text = "Đăng nhập hệ thống - Đà Lạt Farm";
            Size = new Size(440, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);

            var banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = UiTheme.SidebarBg
            };
            banner.Controls.Add(new Label
            {
                Text = "🌿  ĐÀ LẠT FARM POS",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(banner);

            Controls.Add(new Label { Text = "Tài khoản:", Location = new Point(36, 92), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = UiTheme.TextDark });
            txtUser.Location = new Point(135, 88);
            txtUser.Size = new Size(250, 27);
            txtUser.PlaceholderText = "admin01 / cashier01 / ware01";
            Controls.Add(txtUser);

            Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(36, 138), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = UiTheme.TextDark });
            txtPass.Location = new Point(135, 134);
            txtPass.Size = new Size(250, 27);
            txtPass.UseSystemPasswordChar = true;
            txtPass.Text = "123456";
            Controls.Add(txtPass);

            btnLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            btnLogin.Location = new Point(135, 186);
            btnLogin.Size = new Size(250, 40);
            btnLogin.BackColor = UiTheme.Primary;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;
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
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                if (await ApiClientService.LoginAsync(username, password))
                {
                    MessageBox.Show(
                        $"Xin chào {SessionManager.CurrentFullName}!\nVai trò: {SessionManager.CurrentRole}",
                        "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    using var shell = new FormMainShell();
                    Hide();
                    shell.ShowDialog();
                    Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}