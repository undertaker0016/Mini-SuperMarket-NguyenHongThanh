using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private readonly DataGridView dgvUsers = new();
        private readonly TextBox txtId = new();
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtFullName = new();
        private readonly TextBox txtPassword = new();
        private readonly ComboBox cboRole = new();

        public FormUserManagement()
        {
            BuildUi();
            Load += async (_, _) => await LoadUsersAsync();
        }

        private void BuildUi()
        {
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(14);

            var rightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = UiTheme.CardBg,
                AutoScroll = true,
                Padding = new Padding(16)
            };

            var formTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            formTable.Controls.Add(new Label
            {
                Text = "QUẢN TRỊ TÀI KHOẢN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(242, 245, 243);
            AddField(formTable, "Id:", txtId);
            AddField(formTable, "Tên đăng nhập (Username):", txtUsername);
            AddField(formTable, "Họ và tên (FullName):", txtFullName);
            txtPassword.UseSystemPasswordChar = true;
            AddField(formTable, "Mật khẩu (khi thêm mới):", txtPassword);

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
            AddField(formTable, "Vai trò (Role):", cboRole);

            var btnAddUser = UiTheme.MakeButton("+  Thêm tài khoản", UiTheme.Primary, 40);
            btnAddUser.Dock = DockStyle.Top;
            btnAddUser.Margin = new Padding(0, 14, 0, 6);
            btnAddUser.Click += btnAddUser_Click;
            formTable.Controls.Add(btnAddUser);

            var btnRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                Height = 42,
                Margin = new Padding(0, 2, 0, 0)
            };
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var btnResetPassword = UiTheme.MakeButton("Reset MK", UiTheme.Warning, 36);
            btnResetPassword.Dock = DockStyle.Fill; btnResetPassword.Margin = new Padding(0, 0, 4, 0);
            btnResetPassword.Click += btnResetPassword_Click;

            var btnToggleLock = UiTheme.MakeButton("Khóa / Mở", UiTheme.Neutral, 36);
            btnToggleLock.Dock = DockStyle.Fill; btnToggleLock.Margin = new Padding(4, 0, 0, 0);
            btnToggleLock.Click += btnToggleLock_Click;

            btnRow.Controls.Add(btnResetPassword, 0, 0);
            btnRow.Controls.Add(btnToggleLock, 1, 0);
            formTable.Controls.Add(btnRow);

            rightPanel.Controls.Add(formTable);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.PageBg };

            var gridCard = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardBg, Padding = new Padding(1) };
            UiTheme.StyleGrid(dgvUsers);
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.CellClick += dgvUsers_CellClick;
            gridCard.Controls.Add(dgvUsers);

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(rightPanel);
        }

        private static void AddField(TableLayoutPanel table, string label, Control ctrl)
        {
            table.Controls.Add(UiTheme.MakeFieldLabel(label));
            ctrl.Dock = DockStyle.Fill;
            ctrl.Margin = new Padding(0, 0, 0, 2);
            table.Controls.Add(ctrl);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                dgvUsers.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            txtId.Text = row.Cells["Id"].Value?.ToString() ?? "";
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            var role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
            if (cboRole.Items.Contains(role)) cboRole.SelectedItem = role;
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("users", new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
                });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtId.Clear(); txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear();
                }
                else MessageBox.Show("Tạo thất bại: " + await res.Content.ReadAsStringAsync(), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            try
            {
                var res = await ApiClientService.Client.PutAsync($"users/{id}/reset-password", null);
                if (res.IsSuccessStatusCode) MessageBox.Show("Đã đặt lại mật khẩu về 123456!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else MessageBox.Show("Reset thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            if (txtUsername.Text == SessionManager.CurrentUsername)
            {
                MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var res = await ApiClientService.Client.PutAsync($"users/{id}/toggle-lock", null);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã cập nhật trạng thái Khóa/Mở khóa!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                }
                else MessageBox.Show("Thao tác thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}