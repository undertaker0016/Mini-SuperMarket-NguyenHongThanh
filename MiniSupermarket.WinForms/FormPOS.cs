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

        private readonly TextBox txtBarcode = new();
        private readonly DataGridView dgvCart = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();
        private readonly Button btnCheckout = new();
        private readonly Button btnClearCart = new();

        public FormPOS()
        {
            BuildUi();
            SetupCartGrid();
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.F9) btnCheckout.PerformClick(); };
        }

        private void BuildUi()
        {
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(14);

            // Thanh quét mã vạch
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

            txtBarcode.Width = 300;
            txtBarcode.PlaceholderText = "VD: 8936001001";
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            topFlow.Controls.Add(txtBarcode);
            topCard.Controls.Add(topFlow);

            var topGap = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = UiTheme.PageBg };

            // Panel thanh toán bên phải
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
                Text = "THANH TOÁN HÓA ĐƠN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UiTheme.Primary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            formTable.Controls.Add(UiTheme.MakeFieldLabel("SĐT Khách hàng thành viên:"));
            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.PlaceholderText = "Nhập SĐT để tích điểm...";
            formTable.Controls.Add(txtCustomerPhone);

            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.ForeColor = UiTheme.Info;
            lblCustomerName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblCustomerName.AutoSize = true;
            lblCustomerName.Margin = new Padding(0, 4, 0, 12);
            formTable.Controls.Add(lblCustomerName);

            // Hộp tổng tiền nổi bật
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

            rightPanel.Controls.Add(formTable);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.PageBg };

            var gridCard = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardBg, Padding = new Padding(1) };
            UiTheme.StyleGrid(dgvCart);
            dgvCart.Dock = DockStyle.Fill;
            gridCard.Controls.Add(dgvCart);

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(rightPanel);
            Controls.Add(topGap);
            Controls.Add(topCard);
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", FillWeight = 12 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Nông Sản", FillWeight = 42 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", FillWeight = 17, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", FillWeight = 10 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", FillWeight = 19, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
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
                var product = await ApiClientService.Client.GetFromJsonAsync<ProductDto>($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy nông sản có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null) existingItem.Quantity++;
                else _cart.Add(new CartItemDto { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });

                UpdateCartDisplay();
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

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
                });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thanh toán thành công, đã trừ tồn kho và lưu hóa đơn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    lblCustomerName.Text = "Khách vãng lai";
                }
                else MessageBox.Show("Thanh toán thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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
}