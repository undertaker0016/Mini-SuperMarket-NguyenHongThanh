using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_NguyenHongThanh.Migrations
{
    /// <inheritdoc />
    public partial class InitialDaLatFarm6Tables : Migration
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
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Password = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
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
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CashierUsername = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CustomerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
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
                table: "Users",
                columns: new[] { "Id", "FullName", "IsActive", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "123456", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "123456", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "123456", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "123456", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "123456", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "123456", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "123456", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "123456", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "123456", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "123456", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "123456", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "123456", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "123456", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "123456", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "123456", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8936001001", 6, 28000m, "Xà lách Lolo Xanh thủy canh (Túi 500g)", 45 },
                    { 2, "8936001002", 7, 42000m, "Cà chua Beef hữu cơ (Kg)", 60 },
                    { 3, "8936001003", 3, 145000m, "Dâu tây giống Nhật loại 1 (Hộp 500g)", 20 },
                    { 4, "8936001004", 5, 65000m, "Trà túi lọc Atisô Đà Lạt (Hộp)", 35 },
                    { 5, "8936001005", 1, 25000m, "Cải bó xôi (Rau bina) hữu cơ (Túi 300g)", 50 },
                    { 6, "8936001006", 2, 22000m, "Cà rốt baby Đà Lạt (Túi 500g)", 70 },
                    { 7, "8936001007", 3, 55000m, "Bơ Booth 7 sáp dẻo (Kg)", 40 },
                    { 8, "8936001008", 4, 32000m, "Nấm đùi gà tươi Đà Lạt (Khay 300g)", 38 },
                    { 9, "8936001009", 7, 68000m, "Ớt chuông đỏ vàng hữu cơ (Kg)", 30 },
                    { 10, "8936001010", 8, 34000m, "Súp lơ xanh (Cái 500g)", 42 },
                    { 11, "8936001011", 9, 29000m, "Cần tây hữu cơ ép nước (Bó 500g)", 48 },
                    { 12, "8936001012", 10, 30000m, "Khoai lang mật Tà Nung (Kg)", 85 },
                    { 13, "8936001013", 11, 185000m, "Hồng treo gió Cầu Đất (Hộp 500g)", 25 },
                    { 14, "8936001014", 12, 120000m, "Mật ong hoa cà phê nguyên chất (Chai 500ml)", 30 },
                    { 15, "8936001015", 13, 75000m, "Nước cốt dâu tằm Đà Lạt (Chai 500ml)", 40 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
