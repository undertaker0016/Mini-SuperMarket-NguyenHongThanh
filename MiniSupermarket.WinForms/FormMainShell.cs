using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        private Form? _activeForm = null;
        private Button? _currentActiveButton = null;

        private readonly Panel panelSidebar = new();
        private readonly Panel panelTopHeader = new();
        private readonly Panel panelMainContent = new();
        private readonly Panel panelUserFooter = new();

        private readonly Label lblTitle = new();
        private readonly Label lblUserInfo = new();

        private readonly Button btnPOS = new();
        private readonly Button btnCategory = new();
        private readonly Button btnProduct = new();
        private readonly Button btnCustomer = new();
        private readonly Button btnReports = new();
        private readonly Button btnUserManage = new();
        private readonly Button btnLogout = new();

        public FormMainShell()
        {
            InitializeShellLayout();
            Load += FormMainShell_Load;
        }

        private void InitializeShellLayout()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini - Đà Lạt Farm";
            Size = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            // 1. Main Content (Dock = Fill)
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.BackColor = UiTheme.PageBg;

            // 2. Top Header (Height = 60 theo đúng đề)
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Padding = new Padding(20, 0, 20, 0);

            var headerLine = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 2,
                BackColor = UiTheme.BorderColor
            };

            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.SidebarBg;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.AutoSize = true;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblUserInfo.ForeColor = UiTheme.Primary;
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.AutoSize = true;
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(headerLine);

            // 3. Left Sidebar (Width = 230 theo đúng đề)
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = UiTheme.SidebarBg;

            var lblLogo = new Label
            {
                Text = "🌿 Đà Lạt Farm",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = UiTheme.SidebarLogoBg
            };

            var logoAccent = new Panel
            {
                Dock = DockStyle.Top,
                Height = 3,
                BackColor = UiTheme.SidebarActive
            };

            ConfigureMenuButton(btnPOS, "🛒   Bán hàng (POS)", btnPOS_Click);
            ConfigureMenuButton(btnCategory, "📁   Quản lý Danh mục", btnCategory_Click);
            ConfigureMenuButton(btnProduct, "📦   Quản lý Sản phẩm", btnProduct_Click);
            ConfigureMenuButton(btnCustomer, "👥   Quản lý Khách hàng", btnCustomer_Click);
            ConfigureMenuButton(btnReports, "📊   Báo cáo Doanh thu", btnReports_Click);
            ConfigureMenuButton(btnUserManage, "🛡   Quản trị Tài khoản", btnUserManage_Click);

            // Footer (Height = 60 theo đúng đề)
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            panelUserFooter.BackColor = UiTheme.SidebarLogoBg;
            panelUserFooter.Padding = new Padding(12, 10, 12, 10);

            btnLogout.Text = "🚪   Đăng xuất";
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = UiTheme.Danger;
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += btnLogout_Click;
            panelUserFooter.Controls.Add(btnLogout);

            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(logoAccent);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);

            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
        }

        private void ConfigureMenuButton(Button btn, string text, EventHandler handler)
        {
            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 46;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = UiTheme.SidebarBg;
            btn.ForeColor = Color.White;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(16, 0, 0, 0);
            btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (_, _) => { if (btn != _currentActiveButton) btn.BackColor = UiTheme.SidebarHover; };
            btn.MouseLeave += (_, _) => { if (btn != _currentActiveButton) btn.BackColor = UiTheme.SidebarBg; };
            btn.Click += handler;
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            lblUserInfo.Text = $"👤 {SessionManager.CurrentFullName} ({SessionManager.CurrentUsername})  |  [{SessionManager.CurrentRole}]";
            ApplyRolePermissions(SessionManager.CurrentRole);
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            if (_activeForm != null)
                _activeForm.Close();

            HighlightActiveButton(senderButton);
            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightActiveButton(Button activeButton)
        {
            _currentActiveButton = activeButton;
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = UiTheme.SidebarBg;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }
            }
            activeButton.BackColor = UiTheme.SidebarActive;
            activeButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;
                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = true;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;
                case "WAREHOUSE":
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;
                default:
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    break;
            }
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NÔNG SẢN ĐÀ LẠT FARM", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ NÔNG SẢN & TỒN KHO", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập Quầy POS!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền quản lý danh mục!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NÔNG SẢN ĐÀ LẠT FARM", btnCategory);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Warehouse" or "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền xem sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            string title = SessionManager.CurrentRole == "Cashier"
                ? "TRA CỨU NÔNG SẢN & MÃ VẠCH (CHỈ XEM)"
                : "QUẢN LÝ NÔNG SẢN & TỒN KHO";
            OpenChildForm(new FormProductManagement(), title, btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole is not ("Admin" or "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền quản lý khách hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của Đà Lạt Farm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Quản trị viên mới được phép quản trị tài khoản!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                Hide();
                using var login = new FormLogin();
                login.ShowDialog();
                Close();
            }
        }
    }
}
