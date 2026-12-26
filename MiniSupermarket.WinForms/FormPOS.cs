using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _allProducts = new();
        private int? _selectedCustomerId;

        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtProductSearch = new();
        private readonly DataGridView dgvProducts = new();
        private readonly DataGridView dgvCart = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly Label lblRewardPreview = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();
        private readonly Button btnCheckout = new();
        private readonly Button btnClearCart = new();

        public FormPOS()
        {
            BuildUi();
            SetupProductGrid();
            SetupCartGrid();
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.F9) btnCheckout.PerformClick(); else if (e.KeyCode == Keys.F2) txtBarcode.Focus(); };
            Load += async (_, _) => { await LoadProductsAsync(); txtBarcode.Focus(); };
        }

        private void BuildUi()
        {
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(14);

            // 1. Thanh quét mã vạch trên cùng
            var topCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(14, 12, 14, 10)
            };

            var topFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            topFlow.Controls.Add(new Label
            {
                Text = "📷 Quét mã vạch (Enter):",
                AutoSize = true,
                ForeColor = UiTheme.SidebarBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0, 4, 10, 0)
            });

            txtBarcode.Width = 220;
            txtBarcode.PlaceholderText = "VD: 8936001001";
            txtBarcode.Margin = new Padding(0, 1, 18, 0);
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            topFlow.Controls.Add(txtBarcode);

            topFlow.Controls.Add(new Label
            {
                Text = "🔍 Tìm SP:",
                AutoSize = true,
                ForeColor = UiTheme.SidebarBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0, 4, 8, 0)
            });

            txtProductSearch.Width = 220;
            txtProductSearch.PlaceholderText = "Tên hoặc mã vạch...";
            txtProductSearch.Margin = new Padding(0, 1, 8, 0);
            txtProductSearch.TextChanged += (_, _) => ApplyProductFilter();
            topFlow.Controls.Add(txtProductSearch);

            var btnReload = UiTheme.MakeButton("Tải lại", UiTheme.Neutral, 30);
            btnReload.Width = 80;
            btnReload.Margin = new Padding(0, 0, 0, 0);
            btnReload.Click += async (_, _) => await LoadProductsAsync();
            topFlow.Controls.Add(btnReload);

            topCard.Controls.Add(topFlow);

            var topGap = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = UiTheme.PageBg };

            // 2. Panel thanh toán bên phải
            var rightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 330,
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
                Text = "THANH TOÁN HÓA ĐƠN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            formTable.Controls.Add(UiTheme.MakeFieldLabel("SĐT Khách hàng thành viên:"));
            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.PlaceholderText = "Nhập SĐT để tích điểm...";
            txtCustomerPhone.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await LookupCustomerAsync(); } };
            txtCustomerPhone.Leave += async (_, _) => await LookupCustomerAsync();
            formTable.Controls.Add(txtCustomerPhone);

            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.ForeColor = UiTheme.Info;
            lblCustomerName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblCustomerName.AutoSize = true;
            lblCustomerName.Margin = new Padding(0, 4, 0, 12);
            formTable.Controls.Add(lblCustomerName);
            lblRewardPreview.Text = "Điểm thưởng dự kiến: +0 điểm";
            lblRewardPreview.AutoSize = true;
            lblRewardPreview.ForeColor = UiTheme.Primary;
            formTable.Controls.Add(lblRewardPreview);

            var totalBox = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.FromArgb(254, 242, 242),
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 0, 0, 10)
            };
            totalBox.Controls.Add(new Label
            {
                Text = "TỔNG TIỀN THANH TOÁN",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(153, 27, 27),
                Dock = DockStyle.Top,
                Height = 20
            });
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            lblTotalAmount.ForeColor = UiTheme.Danger;
            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.TextAlign = ContentAlignment.MiddleLeft;
            totalBox.Controls.Add(lblTotalAmount);
            formTable.Controls.Add(totalBox);

            formTable.Controls.Add(UiTheme.MakeFieldLabel("Tiền khách đưa (đ):"));
            txtCashReceived.Dock = DockStyle.Fill;
            txtCashReceived.TextChanged += (_, _) => CalculateChange();
            formTable.Controls.Add(txtCashReceived);

            formTable.Controls.Add(UiTheme.MakeFieldLabel("Tiền thừa trả khách:"));
            lblChange.Text = "0 đ";
            lblChange.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblChange.ForeColor = UiTheme.SidebarBg;
            lblChange.AutoSize = true;
            lblChange.Margin = new Padding(0, 2, 0, 14);
            formTable.Controls.Add(lblChange);

            btnCheckout.Text = "✓  THANH TOÁN (F9)";
            btnCheckout.Dock = DockStyle.Top;
            btnCheckout.Height = 46;
            btnCheckout.BackColor = UiTheme.Primary;
            btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCheckout.Margin = new Padding(0, 4, 0, 8);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Click += btnCheckout_Click;
            formTable.Controls.Add(btnCheckout);

            btnClearCart.Text = "✕  HỦY GIỎ HÀNG";
            btnClearCart.Dock = DockStyle.Top;
            btnClearCart.Height = 38;
            btnClearCart.BackColor = UiTheme.Danger;
            btnClearCart.ForeColor = Color.White;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Click += (_, _) => { _cart.Clear(); UpdateCartDisplay(); };
            formTable.Controls.Add(btnClearCart);

            var cartActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, WrapContents = false, Margin = new Padding(0, 4, 0, 0) };
            var btnIncrease = UiTheme.MakeButton("+ SL", UiTheme.Primary, 32);
            var btnDecrease = UiTheme.MakeButton("- SL", UiTheme.Neutral, 32);
            var btnRemove = UiTheme.MakeButton("Xóa món", UiTheme.Danger, 32);
            btnIncrease.Width = 82;
            btnDecrease.Width = 82;
            btnRemove.Width = 96;
            btnIncrease.Click += (_, _) => ChangeSelectedCartItem(1);
            btnDecrease.Click += (_, _) => ChangeSelectedCartItem(-1);
            btnRemove.Click += (_, _) =>
            {
                if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
                {
                    _cart.Remove(item);
                    UpdateCartDisplay();
                }
            };
            cartActions.Controls.AddRange(new Control[] { btnIncrease, btnDecrease, btnRemove });
            formTable.Controls.Add(cartActions);

            rightPanel.Controls.Add(formTable);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.PageBg };

            // 3. Khu vực giữa: Trên = Danh sách sản phẩm | Dưới = Giỏ hàng
            var splitTables = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            splitTables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            splitTables.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            splitTables.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            // Card Danh sách sản phẩm
            var productCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(1),
                Margin = new Padding(0, 0, 0, 10)
            };
            var lblProductHeader = new Label
            {
                Text = "  DANH SÁCH SẢN PHẨM (Click đúp để thêm vào giỏ)",
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(232, 245, 236),
                ForeColor = UiTheme.SidebarBg,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            UiTheme.StyleGrid(dgvProducts, Color.FromArgb(20, 83, 45));
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
            productCard.Controls.Add(dgvProducts);
            productCard.Controls.Add(lblProductHeader);

            // Card Giỏ hàng
            var cartCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(1),
                Margin = new Padding(0)
            };
            var lblCartHeader = new Label
            {
                Text = "  GIỎ HÀNG HIỆN TẠI (Click đúp dòng để xóa bớt 1)",
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(232, 245, 236),
                ForeColor = UiTheme.SidebarBg,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            UiTheme.StyleGrid(dgvCart);
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.CellDoubleClick += dgvCart_CellDoubleClick;
            cartCard.Controls.Add(dgvCart);
            cartCard.Controls.Add(lblCartHeader);

            splitTables.Controls.Add(productCard, 0, 0);
            splitTables.Controls.Add(cartCard, 0, 1);

            Controls.Add(splitTables);
            Controls.Add(spacer);
            Controls.Add(rightPanel);
            Controls.Add(topGap);
            Controls.Add(topCard);
        }

        private void SetupProductGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 20, MinimumWidth = 95 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Nông Sản", FillWeight = 46 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn Giá", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "Tồn", FillWeight = 16, MinimumWidth = 50 });
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", FillWeight = 15, MinimumWidth = 65 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Nông Sản", FillWeight = 41 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", FillWeight = 16, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", FillWeight = 10, MinimumWidth = 42 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _allProducts = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products") ?? new();
                ApplyProductFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyProductFilter()
        {
            string kw = txtProductSearch.Text.Trim();
            if (string.IsNullOrEmpty(kw))
            {
                dgvProducts.DataSource = _allProducts;
            }
            else
            {
                dgvProducts.DataSource = _allProducts
                    .Where(p => p.ProductName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                             || p.Barcode.Contains(kw, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        private void dgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto product)
            {
                AddProductToCart(product);
            }
        }

        private void dgvCart_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCart.Rows[e.RowIndex].DataBoundItem is CartItemDto item)
            {
                if (item.Quantity > 1) item.Quantity--;
                else _cart.Remove(item);
                UpdateCartDisplay();
            }
        }

        private void ChangeSelectedCartItem(int delta)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not CartItemDto item) return;
            if (delta > 0)
            {
                var product = _allProducts.FirstOrDefault(p => p.ProductId == item.ProductId);
                if (product == null || item.Quantity >= product.StockQuantity)
                {
                    MessageBox.Show("Số lượng trong giỏ đã đạt tồn kho hiện tại.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                item.Quantity++;
            }
            else if (item.Quantity > 1) item.Quantity--;
            else _cart.Remove(item);
            UpdateCartDisplay();
        }

        private void AddProductToCart(ProductDto product)
        {
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("Sản phẩm đã hết hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            if (existingItem != null)
            {
                if (existingItem.Quantity >= product.StockQuantity)
                {
                    MessageBox.Show($"Không thể thêm quá tồn kho ({product.StockQuantity}).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existingItem.Quantity++;
            }
            else _cart.Add(new CartItemDto { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });

            UpdateCartDisplay();
        }

        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var product = await ApiClientService.Client.GetFromJsonAsync<ProductDto>($"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy nông sản có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AddProductToCart(product);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tìm thấy hoặc lỗi kết nối: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;
            lblTotalAmount.Text = $"{_cart.Sum(x => x.TotalPrice):N0} đ";
            lblRewardPreview.Text = $"Điểm thưởng dự kiến: +{(int)(_cart.Sum(x => x.TotalPrice) / 10000):N0} điểm";
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? UiTheme.Primary : UiTheme.Danger;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = UiTheme.SidebarBg;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            if (!decimal.TryParse(txtCashReceived.Text, out decimal cash) || cash < total)
            {
                MessageBox.Show("Vui lòng nhập số tiền khách đưa lớn hơn hoặc bằng tổng thanh toán.", "Thiếu tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("checkout", new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerId = _selectedCustomerId,
                    Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
                });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thanh toán thành công, đã trừ tồn kho và lưu hóa đơn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    _selectedCustomerId = null;
                    lblCustomerName.Text = "Khách vãng lai";
                    await LoadProductsAsync(); // Cập nhật lại số lượng tồn ngay trên POS
                }
                else MessageBox.Show("Thanh toán thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                _selectedCustomerId = null;
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }
            try
            {
                var customers = await ApiClientService.Client.GetFromJsonAsync<List<CustomerLookupDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}") ?? new();
                var customer = customers.FirstOrDefault(c => c.PhoneNumber == phone);
                if (customer == null)
                {
                    _selectedCustomerId = null;
                    lblCustomerName.Text = "Không tìm thấy khách hàng";
                    return;
                }
                _selectedCustomerId = customer.CustomerId;
                lblCustomerName.Text = $"{customer.CustomerName} · {customer.RewardPoints} điểm · {customer.MembershipRank}";
            }
            catch (Exception ex)
            {
                _selectedCustomerId = null;
                lblCustomerName.Text = "Lỗi tra cứu khách hàng";
                MessageBox.Show("Không thể tra cứu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }

    public class CustomerLookupDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = string.Empty;
    }
}
