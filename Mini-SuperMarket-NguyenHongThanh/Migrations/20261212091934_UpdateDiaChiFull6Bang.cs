using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_NguyenHongThanh.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDiaChiFull6Bang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CategoryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Barcode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProductName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Unit = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Origin = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    InvoiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InvoiceCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.InvoiceId);
                    table.ForeignKey(
                        name: "FK_Invoices_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                    table.ForeignKey(
                        name: "FK_Invoices_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InvoiceDetails",
                columns: table => new
                {
                    InvoiceDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceDetails", x => x.InvoiceDetailId);
                    table.ForeignKey(
                        name: "FK_InvoiceDetails_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "InvoiceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau ăn lá Hữu cơ", "Xà lách thủy canh, cải bó xôi, cải thìa, tần ô Đà Lạt" },
                    { 2, "Rau ăn củ & Quả tươi", "Khoai tây, cà rốt, củ dền, su hào, bí đỏ hạt đậu" },
                    { 3, "Trái cây đặc sản Đà Lạt", "Dâu tây Nhật, bơ booth, hồng giòn, chanh dây, phúc bồn tử" },
                    { 4, "Nấm tươi & Gia vị thảo mộc", "Nấm đùi gà, nấm kim châm, hương thảo, húng quế, tỏi cô đơn" },
                    { 5, "Nông sản chế biến & Trà", "Trà Atisô, nước cốt dâu tằm, khoai lang mật sấy dẻo" },
                    { 6, "Rau thủy canh công nghệ cao", "Rau trồng nhà kính chuẩn VietGAP / GlobalGAP không dư lượng" },
                    { 7, "Cà chua & Ớt chuông các loại", "Cà chua beef, cà chua bi socola, ớt chuông đỏ vàng" },
                    { 8, "Bắp cải & Bông cải Đà Lạt", "Bắp cải tím, bắp cải trái tim, súp lơ xanh, bông cải trắng" },
                    { 9, "Rau gia vị & Hành tỏi tươi", "Hành tây tím, hành baro, cần tây, ngò rí, thì là" },
                    { 10, "Khoai lang & Ngũ cốc nông sản", "Khoai lang mật Cam Ly, bắp nếp tím, đậu Hà Lan hạt" },
                    { 11, "Mứt & Trái cây sấy dẻo", "Hồng treo gió Xuân Trường, dâu tây sấy dẻo, mít sấy giòn" },
                    { 12, "Mật ong & Phấn hoa cao nguyên", "Mật ong hoa cà phê, phấn hoa rừng, sữa ong chúa Lâm Đồng" },
                    { 13, "Nước cốt & Siro trái cây", "Nước cốt chanh dây, siro atisô đỏ, nước ép dâu tằm nguyên chất" },
                    { 14, "Combo Rau củ đi chợ hằng ngày", "Set rau nấu canh, combo lẩu nấm, set salad trộn sẵn tiện lợi" },
                    { 15, "Hoa tươi & Cây gia vị chậu", "Chậu bạc hà, hương thảo mini, hoa cúc họa mi Đà Lạt" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Số 125 Đường Nguyễn Huệ, Phường Sài Gòn, TP. Hồ Chí Minh", "Nguyễn Văn An", "Vàng", "0901122334", 250 },
                    { 2, "Số 48 Đường Võ Văn Tần, Phường Xuân Hòa, TP. Hồ Chí Minh", "Trần Thị Bích", "Bạc", "0918877665", 120 },
                    { 3, "Số 214 Đường Đỗ Xuân Hợp, Phường Phước Long, TP. Hồ Chí Minh", "Lê Minh Cường", "Chuẩn", "0983344556", 30 },
                    { 4, "Số 82 Đường Nguyễn Thị Thập, Phường Tân Hưng, TP. Hồ Chí Minh", "Phạm Thu Dung", "Bạch Kim", "0909123456", 520 },
                    { 5, "Số 310 Đường Phan Đăng Lưu, Phường Gia Định, TP. Hồ Chí Minh", "Hoàng Quốc Đạt", "Bạc", "0912345678", 180 },
                    { 6, "Số 95 Đường Phan Xích Long, Phường Phú Nhuận, TP. Hồ Chí Minh", "Vũ Ngọc Hà", "Vàng", "0938765432", 310 },
                    { 7, "Số 168 Đường Cộng Hòa, Phường Tân Sơn Nhất, TP. Hồ Chí Minh", "Đặng Thanh Hải", "Chuẩn", "0977112233", 45 },
                    { 8, "Số 402 Đường Sư Vạn Hạnh, Phường Diên Hồng, TP. Hồ Chí Minh", "Bùi Thị Kim Hương", "Bạch Kim", "0903456789", 640 },
                    { 9, "Số 512 Đường Quang Trung, Phường Hạnh Thông, TP. Hồ Chí Minh", "Đỗ Gia Huy", "Chuẩn", "0919988776", 95 },
                    { 10, "Số 276 Đường Nguyễn Trãi, Phường Chợ Lớn, TP. Hồ Chí Minh", "Ngô Phương Lan", "Vàng", "0932111222", 220 },
                    { 11, "Số 134 Đường Tân Sơn Nhì, Phường Tân Sơn Nhì, TP. Hồ Chí Minh", "Dương Hoàng Long", "Bạc", "0988776655", 140 },
                    { 12, "Số 79 Đường Hoàng Diệu, Phường Khánh Hội, TP. Hồ Chí Minh", "Lý Thảo My", "Vàng", "0907654321", 380 },
                    { 13, "Số 355 Đường Phạm Hùng, Phường Chánh Hưng, TP. Hồ Chí Minh", "Trịnh Tấn Nam", "Chuẩn", "0915432109", 20 },
                    { 14, "Số 189 Đường Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", "Phan Quỳnh Như", "Bạch Kim", "0939876543", 490 },
                    { 15, "Số 620 Đường Tên Lửa, Phường Bình Tân, TP. Hồ Chí Minh", "Võ Đức Phúc", "Bạc", "0976543210", 160 }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "FullName", "PhoneNumber", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Hồng Thanh", "0901000001", "Admin", "admin" },
                    { 2, "Trần Minh Thư", "0901000002", "Cashier", "cashier" },
                    { 3, "Lê Hoàng Nam", "0901000003", "Cashier", "cashier02" },
                    { 4, "Phạm Ngọc Ánh", "0901000004", "Cashier", "cashier03" },
                    { 5, "Võ Tấn Phát", "0901000005", "Warehouse", "kho01" },
                    { 6, "Đặng Thùy Trang", "0901000006", "Cashier", "cashier04" },
                    { 7, "Bùi Quốc Bảo", "0901000007", "Warehouse", "kho02" },
                    { 8, "Hoàng Yến Nhi", "0901000008", "Cashier", "cashier05" },
                    { 9, "Đỗ Thành Công", "0901000009", "Admin", "manager01" },
                    { 10, "Ngô Bảo Trân", "0901000010", "Cashier", "cashier06" },
                    { 11, "Dương Gia Kiệt", "0901000011", "Warehouse", "kho03" },
                    { 12, "Lý Mỹ Duyên", "0901000012", "Cashier", "cashier07" },
                    { 13, "Trịnh Hữu Nghĩa", "0901000013", "Cashier", "cashier08" },
                    { 14, "Phan Thanh Trúc", "0901000014", "Cashier", "cashier09" },
                    { 15, "Vũ Đình Khôi", "0901000015", "Warehouse", "kho04" }
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "InvoiceId", "CreatedAt", "CustomerId", "EmployeeId", "InvoiceCode", "PaymentMethod", "TotalAmount" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 2, "HD20261201", "Tiền mặt", 56000m },
                    { 2, new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 2, "HD20261202", "Chuyển khoản QR", 84000m },
                    { 3, new DateTime(2026, 12, 2, 10, 5, 0, 0, DateTimeKind.Unspecified), 3, 3, "HD20261203", "Thẻ", 145000m },
                    { 4, new DateTime(2026, 12, 2, 14, 20, 0, 0, DateTimeKind.Unspecified), 4, 2, "HD20261204", "Chuyển khoản QR", 130000m },
                    { 5, new DateTime(2026, 12, 3, 16, 45, 0, 0, DateTimeKind.Unspecified), 5, 4, "HD20261205", "Tiền mặt", 50000m },
                    { 6, new DateTime(2026, 12, 4, 8, 50, 0, 0, DateTimeKind.Unspecified), 6, 2, "HD20261206", "Tiền mặt", 66000m },
                    { 7, new DateTime(2026, 12, 4, 11, 10, 0, 0, DateTimeKind.Unspecified), 7, 3, "HD20261207", "Chuyển khoản QR", 110000m },
                    { 8, new DateTime(2026, 12, 5, 15, 30, 0, 0, DateTimeKind.Unspecified), 8, 4, "HD20261208", "Tiền mặt", 64000m },
                    { 9, new DateTime(2026, 12, 6, 9, 40, 0, 0, DateTimeKind.Unspecified), 9, 2, "HD20261209", "Thẻ", 68000m },
                    { 10, new DateTime(2026, 12, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), 10, 3, "HD20261210", "Chuyển khoản QR", 68000m },
                    { 11, new DateTime(2026, 12, 8, 10, 25, 0, 0, DateTimeKind.Unspecified), 11, 2, "HD20261211", "Tiền mặt", 58000m },
                    { 12, new DateTime(2026, 12, 9, 16, 15, 0, 0, DateTimeKind.Unspecified), 12, 4, "HD20261212", "Chuyển khoản QR", 90000m },
                    { 13, new DateTime(2026, 12, 10, 8, 10, 0, 0, DateTimeKind.Unspecified), 13, 3, "HD20261213", "Thẻ", 185000m },
                    { 14, new DateTime(2026, 12, 11, 14, 50, 0, 0, DateTimeKind.Unspecified), 14, 2, "HD20261214", "Chuyển khoản QR", 120000m },
                    { 15, new DateTime(2026, 12, 12, 9, 5, 0, 0, DateTimeKind.Unspecified), 15, 4, "HD20261215", "Tiền mặt", 150000m }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Origin", "Price", "ProductName", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "8936001001", 6, "Số 18 Đường Lang Biang, Phường Lang Biang - Đà Lạt, Tỉnh Lâm Đồng", 28000m, "Xà lách Lolo Xanh thủy canh", 45, "Túi 500g" },
                    { 2, "8936001002", 7, "Số 45 Đường 2 Tháng 4, Xã Đơn Dương, Tỉnh Lâm Đồng", 42000m, "Cà chua Beef hữu cơ", 60, "Kg" },
                    { 3, "8936001003", 3, "Số 112 Đường Tự Phước, Phường Xuân Trường - Đà Lạt, Tỉnh Lâm Đồng", 145000m, "Dâu tây giống Nhật loại 1", 20, "Hộp 500g" },
                    { 4, "8936001004", 5, "Số 24 Đường Trần Quốc Toản, Phường Xuân Hương - Đà Lạt, Tỉnh Lâm Đồng", 65000m, "Trà túi lọc Atisô Đà Lạt", 35, "Hộp" },
                    { 5, "8936001005", 1, "Số 78 Đường Hùng Vương, Phường Xuân Trường - Đà Lạt, Tỉnh Lâm Đồng", 25000m, "Cải bó xôi (Rau bina) hữu cơ", 50, "Túi 300g" },
                    { 6, "8936001006", 2, "Số 156 Quốc lộ 20, Xã Đức Trọng, Tỉnh Lâm Đồng", 22000m, "Cà rốt baby Đà Lạt", 70, "Túi 500g" },
                    { 7, "8936001007", 3, "Số 89 Đường Trần Phú, Phường Bảo Lộc, Tỉnh Lâm Đồng", 55000m, "Bơ Booth 7 sáp dẻo", 40, "Kg" },
                    { 8, "8936001008", 4, "Số 34 Đường Hoàng Văn Thụ, Phường Cam Ly - Đà Lạt, Tỉnh Lâm Đồng", 32000m, "Nấm đùi gà tươi Đà Lạt", 38, "Khay 300g" },
                    { 9, "8936001009", 7, "Số 67 Đường Thống Nhất, Xã Đơn Dương, Tỉnh Lâm Đồng", 68000m, "Ớt chuông đỏ vàng hữu cơ", 30, "Kg" },
                    { 10, "8936001010", 8, "Số 92 Đường Xô Viết Nghệ Tĩnh, Phường Lang Biang - Đà Lạt, Tỉnh Lâm Đồng", 34000m, "Súp lơ xanh (Bông cải xanh)", 42, "Cái 500g" },
                    { 11, "8936001011", 9, "Số 51 Đường Phù Đổng Thiên Vương, Phường Lâm Viên - Đà Lạt, Tỉnh Lâm Đồng", 29000m, "Cần tây hữu cơ ép nước", 48, "Bó 500g" },
                    { 12, "8936001012", 10, "Số 19 Tỉnh lộ 725, Phường Cam Ly - Đà Lạt, Tỉnh Lâm Đồng", 30000m, "Khoai lang mật Tà Nung", 85, "Kg" },
                    { 13, "8936001013", 11, "Số 210 Đường Phát Chi, Phường Xuân Trường - Đà Lạt, Tỉnh Lâm Đồng", 185000m, "Hồng treo gió Cầu Đất", 25, "Hộp 500g" },
                    { 14, "8936001014", 12, "Số 105 Đường Hùng Vương, Xã Di Linh, Tỉnh Lâm Đồng", 120000m, "Mật ong hoa cà phê nguyên chất", 30, "Chai 500ml" },
                    { 15, "8936001015", 13, "Số 63 Đường Bùi Thị Xuân, Phường Xuân Hương - Đà Lạt, Tỉnh Lâm Đồng", 75000m, "Nước cốt dâu tằm Đà Lạt", 40, "Chai 500ml" }
                });

            migrationBuilder.InsertData(
                table: "InvoiceDetails",
                columns: new[] { "InvoiceDetailId", "InvoiceId", "ProductId", "Quantity", "SubTotal", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 2, 56000m, 28000m },
                    { 2, 2, 2, 2, 84000m, 42000m },
                    { 3, 3, 3, 1, 145000m, 145000m },
                    { 4, 4, 4, 2, 130000m, 65000m },
                    { 5, 5, 5, 2, 50000m, 25000m },
                    { 6, 6, 6, 3, 66000m, 22000m },
                    { 7, 7, 7, 2, 110000m, 55000m },
                    { 8, 8, 8, 2, 64000m, 32000m },
                    { 9, 9, 9, 1, 68000m, 68000m },
                    { 10, 10, 10, 2, 68000m, 34000m },
                    { 11, 11, 11, 2, 58000m, 29000m },
                    { 12, 12, 12, 3, 90000m, 30000m },
                    { 13, 13, 13, 1, 185000m, 185000m },
                    { 14, 14, 14, 1, 120000m, 120000m },
                    { 15, 15, 15, 2, 150000m, 75000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDetails_InvoiceId",
                table: "InvoiceDetails",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDetails_ProductId",
                table: "InvoiceDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_CustomerId",
                table: "Invoices",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_EmployeeId",
                table: "Invoices",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoiceDetails");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
