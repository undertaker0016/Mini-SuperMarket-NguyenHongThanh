using System;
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

        public FormQuickReport()
        {
            BuildUi();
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
                Height = 185,
                ColumnCount = 3,
                Padding = new Padding(0, 20, 0, 0)
            };
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            kpiGrid.Controls.Add(CreateKpiCard("🧾  TỔNG SỐ HÓA ĐƠN", lblTotalOrders, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216)), 0, 0);
            kpiGrid.Controls.Add(CreateKpiCard("💰  TỔNG DOANH THU", lblTotalRevenue, Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61)), 1, 0);
            kpiGrid.Controls.Add(CreateKpiCard("🏆  MẶT HÀNG BÁN CHẠY", lblBestSeller, Color.FromArgb(234, 88, 12), Color.FromArgb(194, 65, 12)), 2, 0);

            Controls.Add(kpiGrid);
            Controls.Add(topCard);
        }

        private static Panel CreateKpiCard(string title, Label valueLabel, Color bgColor, Color stripeColor)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = bgColor,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(20, 16, 16, 16)
            };

            var stripe = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = stripeColor };

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
            content.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(230, 245, 255),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 28
            });

            valueLabel.Text = "...";
            valueLabel.ForeColor = Color.White;
            valueLabel.Font = new Font("Segoe UI", 19, FontStyle.Bold);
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
}