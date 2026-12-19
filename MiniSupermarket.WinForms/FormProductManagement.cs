using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private readonly DataGridView dgvProducts = new();
        private readonly TextBox txtSearch = new();
        private readonly ComboBox cboFilterCategory = new();
        private readonly TextBox txtId = new();
        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtProductName = new();
        private readonly NumericUpDown nudPrice = new();
        private readonly NumericUpDown nudStock = new();
        private readonly ComboBox cboCategory = new();
        private List<ProductDto> _allProducts = new();

        public FormProductManagement()
        {
            BuildUi();
            Load += async (_, _) =>
            {
                await LoadCategoriesToComboAsync();
                await LoadProductsAsync();
            };
        }

        private void BuildUi()
        {
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(14);

            // Thanh tìm kiếm & lọc (Card trắng trên cùng)
            var topCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(12, 11, 12, 10)
            };

            var topFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true
            };

            txtSearch.Width = 230;
            txtSearch.PlaceholderText = "🔍 Tìm tên, mã vạch...";
            txtSearch.Margin = new Padding(0, 3, 10, 0);

            cboFilterCategory.Width = 220;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Margin = new Padding(0, 3, 10, 0);
            cboFilterCategory.SelectedIndexChanged += (_, _) => ApplyProductFilter();

            var btnSearch = UiTheme.MakeButton("Tìm kiếm", UiTheme.Info, 32);
            btnSearch.Width = 100;
            btnSearch.Margin = new Padding(0, 0, 8, 0);
            btnSearch.Click += async (_, _) => await LoadProductsAsync(txtSearch.Text.Trim());

            var btnLoad = UiTheme.MakeButton("Tải lại", UiTheme.Neutral, 32);
            btnLoad.Width = 90;
            btnLoad.Click += async (_, _) =>
            {
                txtSearch.Clear();
                if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
                await LoadProductsAsync();
            };

            topFlow.Controls.AddRange(new Control[] { txtSearch, cboFilterCategory, btnSearch, btnLoad });
            topCard.Controls.Add(topFlow);

            var topGap = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = UiTheme.PageBg };

            // Panel chi tiết bên phải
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
                Text = "THÔNG TIN SẢN PHẨM",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(242, 245, 243);
            AddField(formTable, "Mã SP (ProductId):", txtId);
            AddField(formTable, "Mã vạch (Barcode):", txtBarcode);
            AddField(formTable, "Tên nông sản:", txtProductName);

            nudPrice.Maximum = 100000000; nudPrice.Increment = 1000; nudPrice.ThousandsSeparator = true;
            AddField(formTable, "Đơn giá (đ):", nudPrice);

            nudStock.Maximum = 100000;
            AddField(formTable, "Số lượng tồn kho:", nudStock);

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            AddField(formTable, "Nhóm hàng:", cboCategory);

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
            btnAdd.Click += btnAdd_Click;

            var btnUpdate = UiTheme.MakeButton("Sửa", UiTheme.Info, 38);
            btnUpdate.Dock = DockStyle.Fill; btnUpdate.Margin = new Padding(2, 0, 2, 0);
            btnUpdate.Click += btnUpdate_Click;

            var btnDelete = UiTheme.MakeButton("Xóa", UiTheme.Danger, 38);
            btnDelete.Dock = DockStyle.Fill; btnDelete.Margin = new Padding(4, 0, 0, 0);
            btnDelete.Click += btnDelete_Click;

            btnRow.Controls.Add(btnAdd, 0, 0);
            btnRow.Controls.Add(btnUpdate, 1, 0);
            btnRow.Controls.Add(btnDelete, 2, 0);
            formTable.Controls.Add(btnRow);

            rightPanel.Controls.Add(formTable);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.PageBg };

            // Bảng dữ liệu bọc trong Card trắng
            var gridCard = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardBg, Padding = new Padding(1) };
            UiTheme.StyleGrid(dgvProducts);
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.CellClick += dgvProducts_CellClick;
            gridCard.Controls.Add(dgvProducts);

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(rightPanel);
            Controls.Add(topGap);
            Controls.Add(topCard);
        }

        private static void AddField(TableLayoutPanel table, string label, Control ctrl)
        {
            table.Controls.Add(UiTheme.MakeFieldLabel(label));
            ctrl.Dock = DockStyle.Fill;
            ctrl.Margin = new Padding(0, 0, 0, 2);
            table.Controls.Add(ctrl);
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryItemDto>>("categories") ?? new();
                cboCategory.DataSource = categories;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                var filterList = new List<CategoryItemDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync(string keyword = "")
        {
            try
            {
                string url = string.IsNullOrEmpty(keyword) ? "products" : $"products/search?keyword={Uri.EscapeDataString(keyword)}";
                _allProducts = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(url) ?? new();
                ApplyProductFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyProductFilter()
        {
            dgvProducts.DataSource = (cboFilterCategory.SelectedValue is int catId && catId > 0)
                ? _allProducts.FindAll(p => p.CategoryId == catId)
                : _allProducts;
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? "";
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            nudPrice.Value = Math.Min(nudPrice.Maximum, Convert.ToDecimal(row.Cells["Price"].Value ?? 0));
            nudStock.Value = Math.Min(nudStock.Maximum, Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0));
            if (row.Cells["CategoryId"].Value != null)
                cboCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cboCategory.SelectedValue == null) return;
            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("products", new
                {
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = nudPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    CategoryId = (int)cboCategory.SelectedValue
                });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm nông sản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else MessageBox.Show("Thêm thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || cboCategory.SelectedValue == null) return;
            try
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", new
                {
                    ProductId = id,
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = nudPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    CategoryId = (int)cboCategory.SelectedValue
                });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else MessageBox.Show("Cập nhật thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            if (MessageBox.Show($"Xác nhận xóa nông sản ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa nông sản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else MessageBox.Show("Không thể xóa (chỉ Admin có quyền xóa hoặc sản phẩm đang nằm trong đơn hàng).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ClearInputs() { txtId.Clear(); txtBarcode.Clear(); txtProductName.Clear(); nudPrice.Value = 0; nudStock.Value = 0; }
    }

    public class CategoryItemDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}