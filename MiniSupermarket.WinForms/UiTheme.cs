using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public static class UiTheme
    {
        // Bảng màu tươi sáng chủ đề Siêu thị Rau sạch Đà Lạt Farm
        public static readonly Color SidebarBg = Color.FromArgb(20, 54, 42);     // Xanh lá rừng đậm
        public static readonly Color SidebarLogoBg = Color.FromArgb(14, 40, 31);     // Xanh đậm hơn cho logo
        public static readonly Color SidebarActive = Color.FromArgb(22, 163, 74);    // Xanh ngọc nổi bật
        public static readonly Color SidebarHover = Color.FromArgb(30, 74, 58);     // Hover nhẹ

        public static readonly Color PageBg = Color.FromArgb(240, 247, 242);  // Nền xanh mint cực nhạt
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(212, 228, 217);
        public static readonly Color TextDark = Color.FromArgb(24, 42, 34);
        public static readonly Color TextMuted = Color.FromArgb(95, 118, 105);

        public static readonly Color Primary = Color.FromArgb(22, 163, 74);    // Xanh lá (Thêm / Thanh toán)
        public static readonly Color Info = Color.FromArgb(37, 99, 235);    // Xanh dương (Sửa / Tìm)
        public static readonly Color Warning = Color.FromArgb(234, 88, 12);    // Cam (Reset MK)
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);    // Đỏ (Xóa / Hủy / Đăng xuất)
        public static readonly Color Neutral = Color.FromArgb(75, 85, 99);     // Xám (Khóa / Tải lại)

        public static void StyleGrid(DataGridView dgv, Color? headerColor = null)
        {
            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 236, 229);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Header
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = headerColor ?? Color.FromArgb(21, 128, 61);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            // Dòng dữ liệu xen kẽ màu
            dgv.RowTemplate.Height = 34;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 247, 208);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 54, 42);
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 251, 247);
        }

        public static Button MakeButton(string text, Color bgColor, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                Height = height,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Label MakeFieldLabel(string text) => new()
        {
            Text = text,
            AutoSize = true,
            ForeColor = TextDark,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Margin = new Padding(0, 8, 0, 3)
        };
    }
}