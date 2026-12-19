using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        

        public FormCategoryManagement()
        {
            InitializeComponent();
            Controls.Clear();
            BuildUi();
        }

        private void BuildUi()
        {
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
            txtKeyword.PlaceholderText = "🔍 Tìm kiếm tên nhóm hàng...";
            txtKeyword.Margin = new Padding(0, 3, 10, 0);
            txtKeyword.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    await SearchCategoriesAsync();
                    e.SuppressKeyPress = true;
                }
            };

            StyleInlineButton(btnSearch, "Tìm kiếm", UiTheme.Info, 100);
            btnSearch.Click += btnSearch_Click;

            StyleInlineButton(btnLoad, "Tải lại", UiTheme.Neutral, 90);
            btnLoad.Click += btnLoad_Click;

            StyleInlineButton(btnClear, "Làm mới", UiTheme.Warning, 95);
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
                Text = "THÔNG TIN NHÓM HÀNG",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(242, 245, 243);
            AddField(formTable, "Mã nhóm hàng (CategoryId):", txtId);
            AddField(formTable, "Tên nhóm hàng:", txtCategoryName);

            txtDescription.Multiline = true;
            txtDescription.Height = 90;
            AddField(formTable, "Mô tả:", txtDescription);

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

            StyleGridActionButton(btnAdd, "Thêm", UiTheme.Primary);
            btnAdd.Margin = new Padding(0, 0, 4, 0);
            btnAdd.Click += btnAdd_Click;

            StyleGridActionButton(btnUpdate, "Sửa", UiTheme.Info);
            btnUpdate.Margin = new Padding(2, 0, 2, 0);
            btnUpdate.Click += btnUpdate_Click;

            StyleGridActionButton(btnDelete, "Xóa", UiTheme.Danger);
            btnDelete.Margin = new Padding(4, 0, 0, 0);
            btnDelete.Click += btnDelete_Click;

            btnRow.Controls.Add(btnAdd, 0, 0);
            btnRow.Controls.Add(btnUpdate, 1, 0);
            btnRow.Controls.Add(btnDelete, 2, 0);
            formTable.Controls.Add(btnRow);

            rightPanel.Controls.Add(formTable);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.PageBg };

            // Bảng dữ liệu bọc trong Card trắng
            var gridCard = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardBg, Padding = new Padding(1) };
            UiTheme.StyleGrid(dgvCategories);
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.CellClick += dgvCategories_CellClick;
            gridCard.Controls.Add(dgvCategories);

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(rightPanel);
            Controls.Add(topGap);
            Controls.Add(topCard);
        }

        private static void StyleInlineButton(Button btn, string text, Color bg, int width)
        {
            btn.Text = text;
            btn.Size = new Size(width, 32);
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Margin = new Padding(0, 0, 8, 0);
            btn.Cursor = Cursors.Hand;
        }

        private static void StyleGridActionButton(Button btn, string text, Color bg)
        {
            btn.Text = text;
            btn.Dock = DockStyle.Fill;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private static void AddField(TableLayoutPanel table, string label, Control ctrl)
        {
            table.Controls.Add(UiTheme.MakeFieldLabel(label));
            ctrl.Dock = DockStyle.Fill;
            ctrl.Margin = new Padding(0, 0, 0, 2);
            table.Controls.Add(ctrl);
        }

        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa";
                btnDelete.BackColor = UiTheme.Neutral;
            }

            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories ?? new List<CategoryDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadDataAsync();
        }

        private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCategories.Rows[e.RowIndex];
            txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
            txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
            txtDescription.Text = row.Cells["Description"]?.Value?.ToString() ?? string.Empty;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("categories", new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                });

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại: " + await response.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await ApiClientService.Client.PutAsJsonAsync($"categories/{id}", new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                });

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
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

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var response = await ApiClientService.Client.DeleteAsync($"categories/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại (chỉ Admin có quyền xóa hoặc danh mục đang có sản phẩm).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await SearchCategoriesAsync();
        }

        private async Task SearchCategoriesAsync()
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                var result = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>(
                    $"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result ?? new List<CategoryDto>();
            }
            catch
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        private void txtId_TextChanged(object? sender, EventArgs e) { }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}