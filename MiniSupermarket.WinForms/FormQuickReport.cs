using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpReportDate = new();
        private readonly Label lblTotalOrders = new();
        private readonly Label lblTotalRevenue = new();
        private readonly Label lblBestSeller = new();

        private readonly DataGridView dgvCashierRevenue = new();
        private readonly DataGridView dgvTopProducts = new();

        public FormQuickReport()
        {
            BuildUi();
            SetupGrids();
            Load += async (_, _) =>
            {
                if (SessionManager.CurrentRole != "Admin")
                {
                    MessageBox.Show("Chỉ Quản trị viên mới được xem báo cáo tài chính!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Close();
                    return;
                }
                await LoadReportAsync();
            };
        }

        private void BuildUi()
        {
            BackColor = UiTheme.PageBg;
            Font = new Font("Segoe UI", 10);
            Padding = new Padding(18);

            var topCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(16, 13, 16, 10)
            };

            var topFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            topFlow.Controls.Add(new Label
            {
                Text = "📅 Chọn ngày xem báo cáo:",
                AutoSize = true,
                ForeColor = UiTheme.SidebarBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0, 5, 12, 0)
            });

            dtpReportDate.Width = 200;
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Margin = new Padding(0, 3, 12, 0);
            topFlow.Controls.Add(dtpReportDate);

            var btnRunReport = UiTheme.MakeButton("Xem báo cáo", UiTheme.Info, 32);
            btnRunReport.Width = 135;
            btnRunReport.Click += async (_, _) => await LoadReportAsync();
            topFlow.Controls.Add(btnRunReport);
            topCard.Controls.Add(topFlow);

            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 155,
                ColumnCount = 3,
                Padding = new Padding(0, 14, 0, 0)
            };
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            kpiGrid.Controls.Add(CreateKpiCard("🧾  TỔNG SỐ HÓA ĐƠN (NGÀY)", lblTotalOrders, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216)), 0, 0);
            kpiGrid.Controls.Add(CreateKpiCard("💰  TỔNG DOANH THU (NGÀY)", lblTotalRevenue, Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61)), 1, 0);
            kpiGrid.Controls.Add(CreateKpiCard("🏆  BÁN CHẠY TRONG NGÀY", lblBestSeller, Color.FromArgb(234, 88, 12), Color.FromArgb(194, 65, 12)), 2, 0);

            // Khu vực 2 bảng Stored Procedure (Tiết 3 + BT 3.2)
            var bottomGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 16, 0, 0)
            };
            bottomGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bottomGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // Card trái: Doanh thu theo thu ngân
            var leftCard = CreateGridCard("📊 DOANH THU THEO THU NGÂN (SP Tiết 3)", dgvCashierRevenue, new Padding(0, 0, 10, 0));
            // Card phải: Top 5 sản phẩm bán chạy
            var rightCard = CreateGridCard("🌟 TOP 5 NÔNG SẢN BÁN CHẠY (SP BT 3.2)", dgvTopProducts, new Padding(10, 0, 0, 0));

            bottomGrid.Controls.Add(leftCard, 0, 0);
            bottomGrid.Controls.Add(rightCard, 1, 0);

            Controls.Add(bottomGrid);
            Controls.Add(kpiGrid);
            Controls.Add(topCard);
        }

        private static Panel CreateGridCard(string title, DataGridView dgv, Padding margin)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(1),
                Margin = margin
            };

            var header = new Label
            {
                Text = "  " + title,
                Dock = DockStyle.Top,
                Height = 34,
                BackColor = Color.FromArgb(232, 245, 236),
                ForeColor = UiTheme.SidebarBg,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            UiTheme.StyleGrid(dgv);
            dgv.Dock = DockStyle.Fill;

            card.Controls.Add(dgv);
            card.Controls.Add(header);
            return card;
        }

        private void SetupGrids()
        {
            dgvCashierRevenue.AutoGenerateColumns = false;
            dgvCashierRevenue.Columns.Clear();
            dgvCashierRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CashierUsername", HeaderText = "Thu ngân", FillWeight = 28 });
            dgvCashierRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalOrders", HeaderText = "Số đơn", FillWeight = 18 });
            dgvCashierRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalRevenue", HeaderText = "Doanh thu (đ)", FillWeight = 32, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvCashierRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPointsAwarded", HeaderText = "Điểm tặng", FillWeight = 22 });

            dgvTopProducts.AutoGenerateColumns = false;
            dgvTopProducts.Columns.Clear();
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 24 });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Nông Sản", FillWeight = 40 });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalQuantitySold", HeaderText = "SL bán", FillWeight = 14 });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalRevenue", HeaderText = "Doanh thu (đ)", FillWeight = 22, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        }

        private static Panel CreateKpiCard(string title, Label valueLabel, Color bgColor, Color stripeColor)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = bgColor,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(20, 14, 16, 14)
            };

            var stripe = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = stripeColor };
            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
            content.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(230, 245, 255),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            });

            valueLabel.Text = "...";
            valueLabel.ForeColor = Color.White;
            valueLabel.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            content.Controls.Add(valueLabel);

            card.Controls.Add(content);
            card.Controls.Add(stripe);
            return card;
        }

        private async Task LoadReportAsync()
        {
            try
            {
                string dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>($"orders/quick-report?date={dateParam}");
                if (report != null)
                {
                    lblTotalOrders.Text = $"{report.TotalOrders} hóa đơn";
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                }

                var cashierRes = await ApiClientService.Client.GetFromJsonAsync<CashierReportResponse>("reports/revenue-by-cashier");
                dgvCashierRevenue.DataSource = cashierRes?.Data ?? new List<CashierRevenueRowDto>();

                var topRes = await ApiClientService.Client.GetFromJsonAsync<TopProductReportResponse>("reports/top-5-products");
                dgvTopProducts.DataSource = topRes?.Data ?? new List<TopProductRowDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
    }

    public class CashierReportResponse
    {
        public bool Success { get; set; }
        public List<CashierRevenueRowDto> Data { get; set; } = new();
    }

    public class CashierRevenueRowDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    public class TopProductReportResponse
    {
        public bool Success { get; set; }
        public List<TopProductRowDto> Data { get; set; } = new();
    }

    public class TopProductRowDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}