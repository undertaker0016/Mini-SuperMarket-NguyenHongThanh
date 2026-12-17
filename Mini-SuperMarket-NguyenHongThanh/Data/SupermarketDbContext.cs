using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =================================================================
            // 1. BẢNG CATEGORIES (15 NHÓM HÀNG ĐÀ LẠT FARM)
            // =================================================================
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau ăn lá Hữu cơ", Description = "Xà lách thủy canh, cải bó xôi, cải thìa, tần ô Đà Lạt" },
                new Category { CategoryId = 2, CategoryName = "Rau ăn củ & Quả tươi", Description = "Khoai tây, cà rốt, củ dền, su hào, bí đỏ hạt đậu" },
                new Category { CategoryId = 3, CategoryName = "Trái cây đặc sản Đà Lạt", Description = "Dâu tây Nhật, bơ booth, hồng giòn, chanh dây, phúc bồn tử" },
                new Category { CategoryId = 4, CategoryName = "Nấm tươi & Gia vị thảo mộc", Description = "Nấm đùi gà, nấm kim châm, hương thảo, húng quế, tỏi cô đơn" },
                new Category { CategoryId = 5, CategoryName = "Nông sản chế biến & Trà", Description = "Trà Atisô, nước cốt dâu tằm, khoai lang mật sấy dẻo" },
                new Category { CategoryId = 6, CategoryName = "Rau thủy canh công nghệ cao", Description = "Rau trồng nhà kính chuẩn VietGAP / GlobalGAP không dư lượng" },
                new Category { CategoryId = 7, CategoryName = "Cà chua & Ớt chuông các loại", Description = "Cà chua beef, cà chua bi socola, ớt chuông đỏ vàng" },
                new Category { CategoryId = 8, CategoryName = "Bắp cải & Bông cải Đà Lạt", Description = "Bắp cải tím, bắp cải trái tim, súp lơ xanh, bông cải trắng" },
                new Category { CategoryId = 9, CategoryName = "Rau gia vị & Hành tỏi tươi", Description = "Hành tây tím, hành baro, cần tây, ngò rí, thì là" },
                new Category { CategoryId = 10, CategoryName = "Khoai lang & Ngũ cốc nông sản", Description = "Khoai lang mật Cam Ly, bắp nếp tím, đậu Hà Lan hạt" },
                new Category { CategoryId = 11, CategoryName = "Mứt & Trái cây sấy dẻo", Description = "Hồng treo gió Xuân Trường, dâu tây sấy dẻo, mít sấy giòn" },
                new Category { CategoryId = 12, CategoryName = "Mật ong & Phấn hoa cao nguyên", Description = "Mật ong hoa cà phê, phấn hoa rừng, sữa ong chúa Lâm Đồng" },
                new Category { CategoryId = 13, CategoryName = "Nước cốt & Siro trái cây", Description = "Nước cốt chanh dây, siro atisô đỏ, nước ép dâu tằm nguyên chất" },
                new Category { CategoryId = 14, CategoryName = "Combo Rau củ đi chợ hằng ngày", Description = "Set rau nấu canh, combo lẩu nấm, set salad trộn sẵn tiện lợi" },
                new Category { CategoryId = 15, CategoryName = "Hoa tươi & Cây gia vị chậu", Description = "Chậu bạc hà, hương thảo mini, hoa cúc họa mi Đà Lạt" }
            );

            // =================================================================
            // 2. BẢNG PRODUCTS (15 MẶT HÀNG NÔNG SẢN - ĐỊA CHỈ NÔNG TRẠI CHI TIẾT)
            // =================================================================
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936001001", ProductName = "Xà lách Lolo Xanh thủy canh", Unit = "Túi 500g", Origin = "Số 18 Đường Lang Biang, Phường Lang Biang - Đà Lạt, Tỉnh Lâm Đồng", Price = 28000, StockQuantity = 45, CategoryId = 6 },
                new Product { ProductId = 2, Barcode = "8936001002", ProductName = "Cà chua Beef hữu cơ", Unit = "Kg", Origin = "Số 45 Đường 2 Tháng 4, Xã Đơn Dương, Tỉnh Lâm Đồng", Price = 42000, StockQuantity = 60, CategoryId = 7 },
                new Product { ProductId = 3, Barcode = "8936001003", ProductName = "Dâu tây giống Nhật loại 1", Unit = "Hộp 500g", Origin = "Số 112 Đường Tự Phước, Phường Xuân Trường - Đà Lạt, Tỉnh Lâm Đồng", Price = 145000, StockQuantity = 20, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8936001004", ProductName = "Trà túi lọc Atisô Đà Lạt", Unit = "Hộp", Origin = "Số 24 Đường Trần Quốc Toản, Phường Xuân Hương - Đà Lạt, Tỉnh Lâm Đồng", Price = 65000, StockQuantity = 35, CategoryId = 5 },
                new Product { ProductId = 5, Barcode = "8936001005", ProductName = "Cải bó xôi (Rau bina) hữu cơ", Unit = "Túi 300g", Origin = "Số 78 Đường Hùng Vương, Phường Xuân Trường - Đà Lạt, Tỉnh Lâm Đồng", Price = 25000, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 6, Barcode = "8936001006", ProductName = "Cà rốt baby Đà Lạt", Unit = "Túi 500g", Origin = "Số 156 Quốc lộ 20, Xã Đức Trọng, Tỉnh Lâm Đồng", Price = 22000, StockQuantity = 70, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8936001007", ProductName = "Bơ Booth 7 sáp dẻo", Unit = "Kg", Origin = "Số 89 Đường Trần Phú, Phường Bảo Lộc, Tỉnh Lâm Đồng", Price = 55000, StockQuantity = 40, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "8936001008", ProductName = "Nấm đùi gà tươi Đà Lạt", Unit = "Khay 300g", Origin = "Số 34 Đường Hoàng Văn Thụ, Phường Cam Ly - Đà Lạt, Tỉnh Lâm Đồng", Price = 32000, StockQuantity = 38, CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "8936001009", ProductName = "Ớt chuông đỏ vàng hữu cơ", Unit = "Kg", Origin = "Số 67 Đường Thống Nhất, Xã Đơn Dương, Tỉnh Lâm Đồng", Price = 68000, StockQuantity = 30, CategoryId = 7 },
                new Product { ProductId = 10, Barcode = "8936001010", ProductName = "Súp lơ xanh (Bông cải xanh)", Unit = "Cái 500g", Origin = "Số 92 Đường Xô Viết Nghệ Tĩnh, Phường Lang Biang - Đà Lạt, Tỉnh Lâm Đồng", Price = 34000, StockQuantity = 42, CategoryId = 8 },
                new Product { ProductId = 11, Barcode = "8936001011", ProductName = "Cần tây hữu cơ ép nước", Unit = "Bó 500g", Origin = "Số 51 Đường Phù Đổng Thiên Vương, Phường Lâm Viên - Đà Lạt, Tỉnh Lâm Đồng", Price = 29000, StockQuantity = 48, CategoryId = 9 },
                new Product { ProductId = 12, Barcode = "8936001012", ProductName = "Khoai lang mật Tà Nung", Unit = "Kg", Origin = "Số 19 Tỉnh lộ 725, Phường Cam Ly - Đà Lạt, Tỉnh Lâm Đồng", Price = 30000, StockQuantity = 85, CategoryId = 10 },
                new Product { ProductId = 13, Barcode = "8936001013", ProductName = "Hồng treo gió Cầu Đất", Unit = "Hộp 500g", Origin = "Số 210 Đường Phát Chi, Phường Xuân Trường - Đà Lạt, Tỉnh Lâm Đồng", Price = 185000, StockQuantity = 25, CategoryId = 11 },
                new Product { ProductId = 14, Barcode = "8936001014", ProductName = "Mật ong hoa cà phê nguyên chất", Unit = "Chai 500ml", Origin = "Số 105 Đường Hùng Vương, Xã Di Linh, Tỉnh Lâm Đồng", Price = 120000, StockQuantity = 30, CategoryId = 12 },
                new Product { ProductId = 15, Barcode = "8936001015", ProductName = "Nước cốt dâu tằm Đà Lạt", Unit = "Chai 500ml", Origin = "Số 63 Đường Bùi Thị Xuân, Phường Xuân Hương - Đà Lạt, Tỉnh Lâm Đồng", Price = 75000, StockQuantity = 40, CategoryId = 13 }
            );

            // =================================================================
            // 3. BẢNG CUSTOMERS (15 KHÁCH HÀNG - SỐ NHÀ, ĐƯỜNG, PHƯỜNG MỚI TP. HCM)
            // =================================================================
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "Số 125 Đường Nguyễn Huệ, Phường Sài Gòn, TP. Hồ Chí Minh", RewardPoints = 250, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0918877665", Address = "Số 48 Đường Võ Văn Tần, Phường Xuân Hòa, TP. Hồ Chí Minh", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Cường", PhoneNumber = "0983344556", Address = "Số 214 Đường Đỗ Xuân Hợp, Phường Phước Long, TP. Hồ Chí Minh", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thu Dung", PhoneNumber = "0909123456", Address = "Số 82 Đường Nguyễn Thị Thập, Phường Tân Hưng, TP. Hồ Chí Minh", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Quốc Đạt", PhoneNumber = "0912345678", Address = "Số 310 Đường Phan Đăng Lưu, Phường Gia Định, TP. Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Vũ Ngọc Hà", PhoneNumber = "0938765432", Address = "Số 95 Đường Phan Xích Long, Phường Phú Nhuận, TP. Hồ Chí Minh", RewardPoints = 310, MembershipRank = "Vàng" },
                new Customer { CustomerId = 7, CustomerName = "Đặng Thanh Hải", PhoneNumber = "0977112233", Address = "Số 168 Đường Cộng Hòa, Phường Tân Sơn Nhất, TP. Hồ Chí Minh", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Thị Kim Hương", PhoneNumber = "0903456789", Address = "Số 402 Đường Sư Vạn Hạnh, Phường Diên Hồng, TP. Hồ Chí Minh", RewardPoints = 640, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Gia Huy", PhoneNumber = "0919988776", Address = "Số 512 Đường Quang Trung, Phường Hạnh Thông, TP. Hồ Chí Minh", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Phương Lan", PhoneNumber = "0932111222", Address = "Số 276 Đường Nguyễn Trãi, Phường Chợ Lớn, TP. Hồ Chí Minh", RewardPoints = 220, MembershipRank = "Vàng" },
                new Customer { CustomerId = 11, CustomerName = "Dương Hoàng Long", PhoneNumber = "0988776655", Address = "Số 134 Đường Tân Sơn Nhì, Phường Tân Sơn Nhì, TP. Hồ Chí Minh", RewardPoints = 140, MembershipRank = "Bạc" },
                new Customer { CustomerId = 12, CustomerName = "Lý Thảo My", PhoneNumber = "0907654321", Address = "Số 79 Đường Hoàng Diệu, Phường Khánh Hội, TP. Hồ Chí Minh", RewardPoints = 380, MembershipRank = "Vàng" },
                new Customer { CustomerId = 13, CustomerName = "Trịnh Tấn Nam", PhoneNumber = "0915432109", Address = "Số 355 Đường Phạm Hùng, Phường Chánh Hưng, TP. Hồ Chí Minh", RewardPoints = 20, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 14, CustomerName = "Phan Quỳnh Như", PhoneNumber = "0939876543", Address = "Số 189 Đường Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", RewardPoints = 490, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 15, CustomerName = "Võ Đức Phúc", PhoneNumber = "0976543210", Address = "Số 620 Đường Tên Lửa, Phường Bình Tân, TP. Hồ Chí Minh", RewardPoints = 160, MembershipRank = "Bạc" }
            );

            // =================================================================
            // 4. BẢNG EMPLOYEES (15 NHÂN VIÊN CỬA HÀNG ĐÀ LẠT FARM)
            // =================================================================
            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeId = 1, FullName = "Nguyễn Hồng Thanh", Username = "admin", Role = "Admin", PhoneNumber = "0901000001" },
                new Employee { EmployeeId = 2, FullName = "Trần Minh Thư", Username = "cashier", Role = "Cashier", PhoneNumber = "0901000002" },
                new Employee { EmployeeId = 3, FullName = "Lê Hoàng Nam", Username = "cashier02", Role = "Cashier", PhoneNumber = "0901000003" },
                new Employee { EmployeeId = 4, FullName = "Phạm Ngọc Ánh", Username = "cashier03", Role = "Cashier", PhoneNumber = "0901000004" },
                new Employee { EmployeeId = 5, FullName = "Võ Tấn Phát", Username = "kho01", Role = "Warehouse", PhoneNumber = "0901000005" },
                new Employee { EmployeeId = 6, FullName = "Đặng Thùy Trang", Username = "cashier04", Role = "Cashier", PhoneNumber = "0901000006" },
                new Employee { EmployeeId = 7, FullName = "Bùi Quốc Bảo", Username = "kho02", Role = "Warehouse", PhoneNumber = "0901000007" },
                new Employee { EmployeeId = 8, FullName = "Hoàng Yến Nhi", Username = "cashier05", Role = "Cashier", PhoneNumber = "0901000008" },
                new Employee { EmployeeId = 9, FullName = "Đỗ Thành Công", Username = "manager01", Role = "Admin", PhoneNumber = "0901000009" },
                new Employee { EmployeeId = 10, FullName = "Ngô Bảo Trân", Username = "cashier06", Role = "Cashier", PhoneNumber = "0901000010" },
                new Employee { EmployeeId = 11, FullName = "Dương Gia Kiệt", Username = "kho03", Role = "Warehouse", PhoneNumber = "0901000011" },
                new Employee { EmployeeId = 12, FullName = "Lý Mỹ Duyên", Username = "cashier07", Role = "Cashier", PhoneNumber = "0901000012" },
                new Employee { EmployeeId = 13, FullName = "Trịnh Hữu Nghĩa", Username = "cashier08", Role = "Cashier", PhoneNumber = "0901000013" },
                new Employee { EmployeeId = 14, FullName = "Phan Thanh Trúc", Username = "cashier09", Role = "Cashier", PhoneNumber = "0901000014" },
                new Employee { EmployeeId = 15, FullName = "Vũ Đình Khôi", Username = "kho04", Role = "Warehouse", PhoneNumber = "0901000015" }
            );

            // =================================================================
            // 5. BẢNG INVOICES (15 HÓA ĐƠN BÁN HÀNG POS)
            // =================================================================
            modelBuilder.Entity<Invoice>().HasData(
                new Invoice { InvoiceId = 1, InvoiceCode = "HD20261201", CreatedAt = new DateTime(2026, 12, 1, 8, 30, 0), TotalAmount = 56000, PaymentMethod = "Tiền mặt", CustomerId = 1, EmployeeId = 2 },
                new Invoice { InvoiceId = 2, InvoiceCode = "HD20261202", CreatedAt = new DateTime(2026, 12, 1, 9, 15, 0), TotalAmount = 84000, PaymentMethod = "Chuyển khoản QR", CustomerId = 2, EmployeeId = 2 },
                new Invoice { InvoiceId = 3, InvoiceCode = "HD20261203", CreatedAt = new DateTime(2026, 12, 2, 10, 5, 0), TotalAmount = 145000, PaymentMethod = "Thẻ", CustomerId = 3, EmployeeId = 3 },
                new Invoice { InvoiceId = 4, InvoiceCode = "HD20261204", CreatedAt = new DateTime(2026, 12, 2, 14, 20, 0), TotalAmount = 130000, PaymentMethod = "Chuyển khoản QR", CustomerId = 4, EmployeeId = 2 },
                new Invoice { InvoiceId = 5, InvoiceCode = "HD20261205", CreatedAt = new DateTime(2026, 12, 3, 16, 45, 0), TotalAmount = 50000, PaymentMethod = "Tiền mặt", CustomerId = 5, EmployeeId = 4 },
                new Invoice { InvoiceId = 6, InvoiceCode = "HD20261206", CreatedAt = new DateTime(2026, 12, 4, 8, 50, 0), TotalAmount = 66000, PaymentMethod = "Tiền mặt", CustomerId = 6, EmployeeId = 2 },
                new Invoice { InvoiceId = 7, InvoiceCode = "HD20261207", CreatedAt = new DateTime(2026, 12, 4, 11, 10, 0), TotalAmount = 110000, PaymentMethod = "Chuyển khoản QR", CustomerId = 7, EmployeeId = 3 },
                new Invoice { InvoiceId = 8, InvoiceCode = "HD20261208", CreatedAt = new DateTime(2026, 12, 5, 15, 30, 0), TotalAmount = 64000, PaymentMethod = "Tiền mặt", CustomerId = 8, EmployeeId = 4 },
                new Invoice { InvoiceId = 9, InvoiceCode = "HD20261209", CreatedAt = new DateTime(2026, 12, 6, 9, 40, 0), TotalAmount = 68000, PaymentMethod = "Thẻ", CustomerId = 9, EmployeeId = 2 },
                new Invoice { InvoiceId = 10, InvoiceCode = "HD20261210", CreatedAt = new DateTime(2026, 12, 7, 17, 0, 0), TotalAmount = 68000, PaymentMethod = "Chuyển khoản QR", CustomerId = 10, EmployeeId = 3 },
                new Invoice { InvoiceId = 11, InvoiceCode = "HD20261211", CreatedAt = new DateTime(2026, 12, 8, 10, 25, 0), TotalAmount = 58000, PaymentMethod = "Tiền mặt", CustomerId = 11, EmployeeId = 2 },
                new Invoice { InvoiceId = 12, InvoiceCode = "HD20261212", CreatedAt = new DateTime(2026, 12, 9, 16, 15, 0), TotalAmount = 90000, PaymentMethod = "Chuyển khoản QR", CustomerId = 12, EmployeeId = 4 },
                new Invoice { InvoiceId = 13, InvoiceCode = "HD20261213", CreatedAt = new DateTime(2026, 12, 10, 8, 10, 0), TotalAmount = 185000, PaymentMethod = "Thẻ", CustomerId = 13, EmployeeId = 3 },
                new Invoice { InvoiceId = 14, InvoiceCode = "HD20261214", CreatedAt = new DateTime(2026, 12, 11, 14, 50, 0), TotalAmount = 120000, PaymentMethod = "Chuyển khoản QR", CustomerId = 14, EmployeeId = 2 },
                new Invoice { InvoiceId = 15, InvoiceCode = "HD20261215", CreatedAt = new DateTime(2026, 12, 12, 9, 5, 0), TotalAmount = 150000, PaymentMethod = "Tiền mặt", CustomerId = 15, EmployeeId = 4 }
            );

            // =================================================================
            // 6. BẢNG INVOICEDETAILS (15 CHI TIẾT HÓA ĐƠN POS)
            // =================================================================
            modelBuilder.Entity<InvoiceDetail>().HasData(
                new InvoiceDetail { InvoiceDetailId = 1, InvoiceId = 1, ProductId = 1, Quantity = 2, UnitPrice = 28000, SubTotal = 56000 },
                new InvoiceDetail { InvoiceDetailId = 2, InvoiceId = 2, ProductId = 2, Quantity = 2, UnitPrice = 42000, SubTotal = 84000 },
                new InvoiceDetail { InvoiceDetailId = 3, InvoiceId = 3, ProductId = 3, Quantity = 1, UnitPrice = 145000, SubTotal = 145000 },
                new InvoiceDetail { InvoiceDetailId = 4, InvoiceId = 4, ProductId = 4, Quantity = 2, UnitPrice = 65000, SubTotal = 130000 },
                new InvoiceDetail { InvoiceDetailId = 5, InvoiceId = 5, ProductId = 5, Quantity = 2, UnitPrice = 25000, SubTotal = 50000 },
                new InvoiceDetail { InvoiceDetailId = 6, InvoiceId = 6, ProductId = 6, Quantity = 3, UnitPrice = 22000, SubTotal = 66000 },
                new InvoiceDetail { InvoiceDetailId = 7, InvoiceId = 7, ProductId = 7, Quantity = 2, UnitPrice = 55000, SubTotal = 110000 },
                new InvoiceDetail { InvoiceDetailId = 8, InvoiceId = 8, ProductId = 8, Quantity = 2, UnitPrice = 32000, SubTotal = 64000 },
                new InvoiceDetail { InvoiceDetailId = 9, InvoiceId = 9, ProductId = 9, Quantity = 1, UnitPrice = 68000, SubTotal = 68000 },
                new InvoiceDetail { InvoiceDetailId = 10, InvoiceId = 10, ProductId = 10, Quantity = 2, UnitPrice = 34000, SubTotal = 68000 },
                new InvoiceDetail { InvoiceDetailId = 11, InvoiceId = 11, ProductId = 11, Quantity = 2, UnitPrice = 29000, SubTotal = 58000 },
                new InvoiceDetail { InvoiceDetailId = 12, InvoiceId = 12, ProductId = 12, Quantity = 3, UnitPrice = 30000, SubTotal = 90000 },
                new InvoiceDetail { InvoiceDetailId = 13, InvoiceId = 13, ProductId = 13, Quantity = 1, UnitPrice = 185000, SubTotal = 185000 },
                new InvoiceDetail { InvoiceDetailId = 14, InvoiceId = 14, ProductId = 14, Quantity = 1, UnitPrice = 120000, SubTotal = 120000 },
                new InvoiceDetail { InvoiceDetailId = 15, InvoiceId = 15, ProductId = 15, Quantity = 2, UnitPrice = 75000, SubTotal = 150000 }
            );
        }
    }
}