#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormCustomerManagement : Form
    {
        private readonly DataGridView dgvCustomers = new();
        private readonly TextBox txtCustomerId = new();
        private readonly TextBox txtCustomerName = new();
        private readonly TextBox txtPhoneNumber = new();
        private readonly TextBox txtAddress = new();
        private readonly TextBox txtRewardPoints = new();
        private readonly TextBox txtKeyword = new();
        private readonly ComboBox cboMembershipRank = new();
        private readonly Button btnDelete = UiTheme.MakeButton("Xóa", UiTheme.Danger, 38);

        public FormCustomerManagement()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Quản lý Khách hàng - Rau sạch Đà Lạt Farm";
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(14);

            // Thanh tìm kiếm trên cùng
            var topCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(12, 11, 12, 10)
            };

            var topFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            txtKeyword.Width = 260;
            txtKeyword.PlaceholderText = "🔍 Tìm theo tên hoặc SĐT...";
            txtKeyword.Margin = new Padding(0, 3, 10, 0);
            txtKeyword.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    await SearchCustomersAsync();
                    e.SuppressKeyPress = true;
                }
            };

            var btnSearch = UiTheme.MakeButton("Tìm kiếm", UiTheme.Info, 32);
            btnSearch.Width = 100; btnSearch.Margin = new Padding(0, 0, 8, 0);
            btnSearch.Click += async (_, _) => await SearchCustomersAsync();

            var btnLoad = UiTheme.MakeButton("Tải lại", UiTheme.Neutral, 32);
            btnLoad.Width = 90; btnLoad.Margin = new Padding(0, 0, 8, 0);
            btnLoad.Click += async (_, _) => { txtKeyword.Clear(); await LoadCustomersAsync(); };

            var btnClear = UiTheme.MakeButton("Làm mới", UiTheme.Warning, 32);
            btnClear.Width = 95;
            btnClear.Click += (_, _) => ClearInputs();

            topFlow.Controls.AddRange(new Control[] { txtKeyword, btnSearch, btnLoad, btnClear });
            topCard.Controls.Add(topFlow);

            var topGap = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = UiTheme.PageBg };

            // Panel nhập liệu bên phải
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
                Text = "THÔNG TIN KHÁCH HÀNG",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            txtCustomerId.ReadOnly = true;
            txtCustomerId.BackColor = Color.FromArgb(242, 245, 243);
            AddField(formTable, "Mã khách hàng:", txtCustomerId);
            AddField(formTable, "Họ và tên:", txtCustomerName);
            AddField(formTable, "Số điện thoại:", txtPhoneNumber);
            AddField(formTable, "Địa chỉ:", txtAddress);

            txtRewardPoints.Text = "0";
            AddField(formTable, "Điểm tích lũy:", txtRewardPoints);

            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.SelectedIndex = 0;
            AddField(formTable, "Hạng thành viên:", cboMembershipRank);

            var btnRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 3,
                Height = 44,
                Margin = new Padding(0, 14, 0, 0)
            };
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

            var btnAdd = UiTheme.MakeButton("Thêm", UiTheme.Primary, 38);
            btnAdd.Dock = DockStyle.Fill; btnAdd.Margin = new Padding(0, 0, 4, 0);
            btnAdd.Click += async (_, _) => await AddCustomerAsync();

            var btnUpdate = UiTheme.MakeButton("Sửa", UiTheme.Info, 38);
            btnUpdate.Dock = DockStyle.Fill; btnUpdate.Margin = new Padding(2, 0, 2, 0);
            btnUpdate.Click += async (_, _) => await UpdateCustomerAsync();

            btnDelete.Dock = DockStyle.Fill; btnDelete.Margin = new Padding(4, 0, 0, 0);
            btnDelete.Click += async (_, _) => await DeleteCustomerAsync();

            btnRow.Controls.Add(btnAdd, 0, 0);
            btnRow.Controls.Add(btnUpdate, 1, 0);
            btnRow.Controls.Add(btnDelete, 2, 0);
            formTable.Controls.Add(btnRow);

            rightPanel.Controls.Add(formTable);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.PageBg };

            // Bảng dữ liệu bọc trong Card trắng
            var gridCard = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardBg, Padding = new Padding(1) };
            UiTheme.StyleGrid(dgvCustomers);
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.CellClick += DgvCustomers_CellClick;
            gridCard.Controls.Add(dgvCustomers);

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(rightPanel);
            Controls.Add(topGap);
            Controls.Add(topCard);

            Load += async (_, _) =>
            {
                if (SessionManager.CurrentRole != "Admin")
                {
                    btnDelete.Enabled = false;
                    btnDelete.Text = "Xóa";
                    btnDelete.BackColor = UiTheme.Neutral;
                }
                await LoadCustomersAsync();
            };
        }

        private static void AddField(TableLayoutPanel table, string label, Control ctrl)
        {
            table.Controls.Add(UiTheme.MakeFieldLabel(label));
            ctrl.Dock = DockStyle.Fill;
            ctrl.Margin = new Padding(0, 0, 0, 2);
            table.Controls.Add(ctrl);
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var data = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = data ?? new List<CustomerDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? "";
            txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
            cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtRewardPoints.Text, out int points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async Task AddCustomerAsync()
        {
            if (!ValidateInput()) return;
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("customers", new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = int.Parse(txtRewardPoints.Text),
                    MembershipRank = cboMembershipRank.Text
                });

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Không thể thêm khách hàng: " + await response.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateCustomerAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;

            try
            {
                var response = await ApiClientService.Client.PutAsJsonAsync($"customers/{id}", new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = int.Parse(txtRewardPoints.Text),
                    MembershipRank = cboMembershipRank.Text
                });

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại: " + await response.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task DeleteCustomerAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var response = await ApiClientService.Client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại: " + await response.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SearchCustomersAsync()
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                var result = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>(
                    $"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result ?? new List<CustomerDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
            txtCustomerName.Focus();
        }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}