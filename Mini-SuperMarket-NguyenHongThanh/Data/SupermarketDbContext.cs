using Microsoft.EntityFrameworkCore;
using Mini_SuperMarket_NguyenHongThanh.Models;
using MiniSupermarket.API.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. 15 tài khoản phân quyền (Admin / Cashier / Warehouse)
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin01", Password = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { Id = 2, Username = "admin02", Password = "123456", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
                new User { Id = 3, Username = "cashier01", Password = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { Id = 4, Username = "cashier02", Password = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { Id = 5, Username = "cashier03", Password = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { Id = 6, Username = "cashier04", Password = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { Id = 7, Username = "cashier05", Password = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { Id = 8, Username = "ware01", Password = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
                new User { Id = 9, Username = "ware02", Password = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { Id = 10, Username = "ware03", Password = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
                new User { Id = 11, Username = "ware04", Password = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { Id = 12, Username = "admin_backup", Password = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
                new User { Id = 13, Username = "cashier06", Password = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { Id = 14, Username = "ware05", Password = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { Id = 15, Username = "supervisor", Password = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
            );

            // 2. 15 nhóm hàng Đà Lạt Farm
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

            // 3. 15 sản phẩm nông sản Đà Lạt Farm
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936001001", ProductName = "Xà lách Lolo Xanh thủy canh (Túi 500g)", Price = 28000, StockQuantity = 45, CategoryId = 6 },
                new Product { ProductId = 2, Barcode = "8936001002", ProductName = "Cà chua Beef hữu cơ (Kg)", Price = 42000, StockQuantity = 60, CategoryId = 7 },
                new Product { ProductId = 3, Barcode = "8936001003", ProductName = "Dâu tây giống Nhật loại 1 (Hộp 500g)", Price = 145000, StockQuantity = 20, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8936001004", ProductName = "Trà túi lọc Atisô Đà Lạt (Hộp)", Price = 65000, StockQuantity = 35, CategoryId = 5 },
                new Product { ProductId = 5, Barcode = "8936001005", ProductName = "Cải bó xôi (Rau bina) hữu cơ (Túi 300g)", Price = 25000, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 6, Barcode = "8936001006", ProductName = "Cà rốt baby Đà Lạt (Túi 500g)", Price = 22000, StockQuantity = 70, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8936001007", ProductName = "Bơ Booth 7 sáp dẻo (Kg)", Price = 55000, StockQuantity = 40, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "8936001008", ProductName = "Nấm đùi gà tươi Đà Lạt (Khay 300g)", Price = 32000, StockQuantity = 38, CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "8936001009", ProductName = "Ớt chuông đỏ vàng hữu cơ (Kg)", Price = 68000, StockQuantity = 30, CategoryId = 7 },
                new Product { ProductId = 10, Barcode = "8936001010", ProductName = "Súp lơ xanh (Cái 500g)", Price = 34000, StockQuantity = 42, CategoryId = 8 },
                new Product { ProductId = 11, Barcode = "8936001011", ProductName = "Cần tây hữu cơ ép nước (Bó 500g)", Price = 29000, StockQuantity = 48, CategoryId = 9 },
                new Product { ProductId = 12, Barcode = "8936001012", ProductName = "Khoai lang mật Tà Nung (Kg)", Price = 30000, StockQuantity = 85, CategoryId = 10 },
                new Product { ProductId = 13, Barcode = "8936001013", ProductName = "Hồng treo gió Cầu Đất (Hộp 500g)", Price = 185000, StockQuantity = 25, CategoryId = 11 },
                new Product { ProductId = 14, Barcode = "8936001014", ProductName = "Mật ong hoa cà phê nguyên chất (Chai 500ml)", Price = 120000, StockQuantity = 30, CategoryId = 12 },
                new Product { ProductId = 15, Barcode = "8936001015", ProductName = "Nước cốt dâu tằm Đà Lạt (Chai 500ml)", Price = 75000, StockQuantity = 40, CategoryId = 13 }
            );

            // 4. 15 khách hàng thành viên Đà Lạt Farm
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
        }
    }
}