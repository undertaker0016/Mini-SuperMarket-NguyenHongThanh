
#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormCustomerManagement : Form
    {
        private Button btnDelete = new();

        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        private DataGridView dgvCustomers = new();
        private TextBox txtCustomerId = new();
        private TextBox txtCustomerName = new();
        private TextBox txtPhoneNumber = new();
        private TextBox txtAddress = new();
        private TextBox txtRewardPoints = new();
        private TextBox txtKeyword = new();
        private ComboBox cboMembershipRank = new();

        public FormCustomerManagement()
        {
            BuildUI();
        }

        // ================= GIAO DIỆN =================

        private void BuildUI()
        {
            Text = "QUẢN LÝ KHÁCH HÀNG MINI SUPERMARKET";
            Size = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);

            Label title = new Label
            {
                Text = "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(250, 15),
                Size = new Size(650, 40)
            };
            Controls.Add(title);

            GroupBox grpInfo = new GroupBox
            {
                Text = "THÔNG TIN KHÁCH HÀNG",
                Location = new Point(20, 65),
                Size = new Size(1040, 210)
            };
            Controls.Add(grpInfo);

            AddLabel(grpInfo, "Mã khách hàng:", 20, 35);
            txtCustomerId = AddTextBox(grpInfo, 150, 32, 230);
            txtCustomerId.ReadOnly = true;

            AddLabel(grpInfo, "Họ và tên:", 20, 80);
            txtCustomerName = AddTextBox(grpInfo, 150, 77, 230);

            AddLabel(grpInfo, "Số điện thoại:", 20, 125);
            txtPhoneNumber = AddTextBox(grpInfo, 150, 122, 230);

            AddLabel(grpInfo, "Địa chỉ:", 430, 35);
            txtAddress = AddTextBox(grpInfo, 560, 32, 300);

            AddLabel(grpInfo, "Điểm tích lũy:", 430, 80);
            txtRewardPoints = AddTextBox(grpInfo, 560, 77, 300);
            txtRewardPoints.Text = "0";

            AddLabel(grpInfo, "Hạng thành viên:", 430, 125);

            cboMembershipRank = new ComboBox
            {
                Location = new Point(560, 122),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboMembershipRank.Items.AddRange(new object[]
            {
                "Chuẩn", "Bạc", "Vàng", "Bạch Kim"
            });

            cboMembershipRank.SelectedIndex = 0;
            grpInfo.Controls.Add(cboMembershipRank);

            // NÚT CHỨC NĂNG

            GroupBox grpAction = new GroupBox
            {
                Text = "CHỨC NĂNG",
                Location = new Point(20, 285),
                Size = new Size(1040, 85)
            };
            Controls.Add(grpAction);

            Button btnLoad = CreateButton("TẢI DỮ LIỆU", 15, Color.SteelBlue);
            Button btnAdd = CreateButton("THÊM", 140, Color.SeaGreen);
            Button btnUpdate = CreateButton("CẬP NHẬT", 265, Color.DarkOrange);
            btnDelete = CreateButton("XÓA", 390, Color.Firebrick);
            Button btnClear = CreateButton("LÀM MỚI", 515, Color.Gray);

            grpAction.Controls.AddRange(new Control[]
            {
                btnLoad, btnAdd, btnUpdate, btnDelete, btnClear
            });

            btnLoad.Click += async (s, e) => await LoadCustomersAsync();
            btnAdd.Click += async (s, e) => await AddCustomerAsync();
            btnUpdate.Click += async (s, e) => await UpdateCustomerAsync();
            btnDelete.Click += async (s, e) => await DeleteCustomerAsync();
            btnClear.Click += (s, e) => ClearInputs();

            // TÌM KIẾM

            Controls.Add(new Label
            {
                Text = "Tìm theo tên hoặc SĐT:",
                Location = new Point(25, 390),
                Size = new Size(180, 30)
            });

            txtKeyword = new TextBox
            {
                Location = new Point(205, 387),
                Size = new Size(300, 30)
            };
            Controls.Add(txtKeyword);

            Button btnSearch = CreateButton(
                "TÌM KIẾM", 520, Color.DarkBlue);

            btnSearch.Location = new Point(520, 385);
            Controls.Add(btnSearch);

            btnSearch.Click += async (s, e) =>
                await SearchCustomersAsync();

            txtKeyword.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    await SearchCustomersAsync();
                    e.SuppressKeyPress = true;
                }
            };

            // BẢNG DỮ LIỆU

            dgvCustomers = new DataGridView
            {
                Location = new Point(20, 430),
                Size = new Size(1040, 230),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = true
            };

            dgvCustomers.CellClick += DgvCustomers_CellClick;
            Controls.Add(dgvCustomers);

            Load += async (s, e) =>
            {
                if (SessionManager.CurrentRole != "Admin")
                {
                    btnDelete.Enabled = false;
                    btnDelete.Text = "Xóa (Chỉ Admin)";
                }

                Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
                await LoadCustomersAsync();
            };
        }

        private void AddLabel(
            Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(125, 30),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
        }

        private TextBox AddTextBox(
            Control parent, int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30)
            };

            parent.Controls.Add(txt);
            return txt;
        }

        private Button CreateButton(
            string text, int x, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, 25),
                Size = new Size(115, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        // ================= LOAD =================

        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var data =
                    await client.GetFromJsonAsync<List<CustomerDto>>(
                        "customers");

                dgvCustomers.DataSource = data ?? new List<CustomerDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message);
            }
        }

        // ================= CHỌN KHÁCH HÀNG =================

        private void DgvCustomers_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text =
                row.Cells["CustomerId"].Value?.ToString() ?? "";

            txtCustomerName.Text =
                row.Cells["CustomerName"].Value?.ToString() ?? "";

            txtPhoneNumber.Text =
                row.Cells["PhoneNumber"].Value?.ToString() ?? "";

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString() ?? "";

            txtRewardPoints.Text =
                row.Cells["RewardPoints"].Value?.ToString() ?? "0";

            cboMembershipRank.Text =
                row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
        }

        // ================= KIỂM TRA =================

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text, out int points)
                || points < 0)
            {
                MessageBox.Show("Điểm tích lũy không hợp lệ!");
                return false;
            }

            return true;
        }

        // ================= THÊM =================

        private async Task AddCustomerAsync()
        {
            if (!ValidateInput()) return;

            var customer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = int.Parse(txtRewardPoints.Text),
                MembershipRank = cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync(
                    "customers", customer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else if ((int)response.StatusCode == 409
                      || (int)response.StatusCode == 400)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Không thể thêm khách hàng: " + error);
                }
                else
                {
                    MessageBox.Show("Thêm thất bại: " +
                        await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ================= SỬA =================

        private async Task UpdateCustomerAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            if (!ValidateInput()) return;

            var customer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = int.Parse(txtRewardPoints.Text),
                MembershipRank = cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync(
                    $"customers/{id}", customer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại: " +
                        await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ================= XÓA =================

        private async Task DeleteCustomerAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync(
                    $"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại: " +
                        await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ================= TÌM KIẾM =================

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
                using var client = GetAuthenticatedClient();
                string url = "customers/search?keyword=" +
                    Uri.EscapeDataString(keyword);

                var result =
                    await client.GetFromJsonAsync<List<CustomerDto>>(url);

                dgvCustomers.DataSource =
                    result ?? new List<CustomerDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // ================= LÀM MỚI =================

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

    // ================= DTO =================

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
