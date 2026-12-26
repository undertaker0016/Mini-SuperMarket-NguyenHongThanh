# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API và kết nối WinForms Client (CRUD)  
> **Mở rộng:**  
> - Buổi 2 – Bảo mật JWT, xác thực và phân quyền người dùng  
> - Buổi 3 – Tích hợp Cơ sở dữ liệu MySQL (Laragon) và Entity Framework Core (Code-First)  
> - Buổi 4 – Thiết kế kiến trúc WinForms Shell (`FormMainShell`), nhúng Form con động, giao diện đồng bộ `UiTheme` và phân quyền 3 vai trò (`Admin / Cashier / Warehouse`)  
> - Buổi 5 – ADO.NET nâng cao với MySQL (`MySqlConnector`), Stored Procedure, mô hình Connected/Disconnected và Giao dịch POS Checkout chuẩn ACID (`MySqlTransaction`)

---

## 🏗️ 1. Mô hình kiến trúc hệ thống (Client - Server)

Dự án được tổ chức theo mô hình Client - Server gồm 3 project trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (`GET`, `POST`, `PUT`, `DELETE`, `Search`, `Checkout`, `QuickReport`, `Reports`). Backend tích hợp JWT Authentication để xác thực và phân quyền người dùng, kết nối MySQL thông qua Entity Framework Core kết hợp ADO.NET thuần (`MySqlConnector`) cho các tác vụ hiệu năng cao và giao dịch đa bảng chuẩn ACID.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0), giao diện quản lý tại quầy theo kiến trúc Single-Form Shell (`FormMainShell`). Sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API, hiển thị dữ liệu lên `DataGridView`, đồng bộ bảng màu xanh lá/mint **Đà Lạt Farm** qua `UiTheme`, bố cục responsive bằng `Dock` + `TableLayoutPanel` và nhúng động các Form con nghiệp vụ theo vai trò.
- **`Lab05_Tiet1_AdoNet` (Console App – Buổi 5):** Ứng dụng Console độc lập thực hành trực tiếp các thành phần cốt lõi của ADO.NET trên MySQL (`ExecuteScalar`, `ExecuteNonQuery`, `MySqlParameter`, `MySqlDataReader`, `MySqlTransaction` Rollback).

---

## 🛠️ 2. Công nghệ và công cụ sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0).
- **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core (Code-First & Migrations), ADO.NET thuần (`MySqlConnector`), LINQ, Async/Await.
- **Cơ sở dữ liệu:** MySQL chạy qua Laragon (Port `3306`, user `root`, mật khẩu trống, database `NguyenHongThanh_DaLatFarmDb`), `Pomelo.EntityFrameworkCore.MySql`, MySQL Stored Procedures.
- **Kỹ thuật ADO.NET:** `MySqlConnection`, `MySqlCommand`, `MySqlParameter` (chống SQL Injection), `MySqlDataReader` (Connected Mode), `MySqlDataAdapter` & `DataTable` (Disconnected Mode), `MySqlTransaction` (`BeginTransaction`, `Commit`, `Rollback`).
- **Frontend:** Windows Forms App (.NET 8.0), Single-Form Shell Architecture, `UiTheme`, `HttpClient`, `System.Net.Http.Json`.
- **Bảo mật:** JWT (JSON Web Token), JWT Bearer Authentication, Authorization (RBAC hai lớp: giao diện + action guard + API).
- **Kiểm tra dữ liệu:** Data Annotations, ModelState, kiểm tra trùng `Barcode`/`PhoneNumber` và ràng buộc tồn kho.
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`).
- **Môi trường phát triển:** Visual Studio 2022 / 2026, HeidiSQL / phpMyAdmin.
- **Quản lý mã nguồn:** GitHub.

---

## 📂 3. Cấu trúc Solution và các phân hệ

```text
MiniSupermarket/
│
├── Mini-SuperMarket-NguyenHongThanh/    # Backend Web API (MiniSupermarket.API)
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs            # Đăng nhập từ bảng Users và cấp phát JWT Token
│   │   ├── CategoriesController.cs      # API CRUD và tìm kiếm nhóm hàng (Admin, Warehouse)
│   │   ├── CustomersController.cs       # API CRUD và tìm kiếm khách hàng (Admin, Cashier)
│   │   ├── ProductsController.cs        # API CRUD, tìm kiếm, chặn trùng Barcode & tra cứu Barcode
│   │   ├── UsersController.cs           # API quản trị tài khoản, reset MK, khóa/mở khóa (Admin)
│   │   ├── OrdersController.cs          # API thanh toán POS (EF Core) & báo cáo nhanh
│   │   ├── AdoProductController.cs      # [Buổi 5] ADO.NET tra cứu Barcode, DataTable cache, lọc tồn kho, đếm theo nhóm
│   │   ├── ReportsController.cs         # [Buổi 5] Gọi MySQL Stored Procedures (Doanh thu thu ngân, theo ngày, Top 5 SP)
│   │   └── CheckoutController.cs        # [Buổi 5] Thanh toán POS & Hủy đơn hoàn kho bọc trong MySqlTransaction (ACID)
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs      # Cấu hình DbContext 6 bảng và dữ liệu mẫu (HasData)
│   │
│   ├── Migrations/                      # Lịch sử EF Core Migrations (InitialDaLatFarm6Tables)
│   │
│   ├── Models/
│   │   ├── category.cs                  # Thực thể Nhóm hàng hóa (Categories)
│   │   ├── Customer.cs                  # Thực thể Khách hàng thân thiết (Customers)
│   │   ├── Product.cs                   # Thực thể Sản phẩm nông sản (Products)
│   │   ├── User.cs                      # Thực thể Tài khoản & phân quyền (Users)
│   │   ├── Order.cs                     # Thực thể Hóa đơn bán hàng (Orders)
│   │   ├── OrderDetail.cs               # Thực thể Chi tiết hóa đơn (OrderDetails)
│   │   ├── CashierRevenueDto.cs         # [Buổi 5] DTO hứng dữ liệu báo cáo doanh thu thu ngân
│   │   └── PosCheckoutDtos.cs           # [Buổi 5] DTO giỏ hàng & yêu cầu thanh toán POS
│   │
│   ├── Program.cs                       # Cấu hình dịch vụ, MySQL, JWT và Swagger
│   └── appsettings.json                 # Cấu hình chuỗi kết nối MySQL và khóa JWT
│
├── MiniSupermarket.WinForms/            # Frontend WinForms
│   │
│   ├── UiTheme.cs                       # Bảng màu Đà Lạt Farm & style dùng chung (Grid, Button, Label)
│   ├── SessionManager.cs                # Quản lý Token, vai trò và ApiClientService
│   ├── FormLogin.cs                     # Giao diện đăng nhập
│   ├── FormMainShell.cs                 # Khung Shell chính (Sidebar, Header, Footer, nhúng Form động)
│   ├── FormPOS.cs                       # Quầy bán hàng POS (nối ADO.NET Barcode & Checkout ACID, tra cứu SĐT)
│   ├── FormCategoryManagement.cs        # Quản lý nhóm hàng
│   ├── FormProductManagement.cs         # Quản lý sản phẩm nông sản & tồn kho (phân quyền 3 role, cảnh báo tồn <= 20)
│   ├── FormCustomerManagement.cs        # Quản lý khách hàng thành viên
│   ├── FormUserManagement.cs            # Quản trị tài khoản & phân quyền
│   ├── FormQuickReport.cs               # Báo cáo doanh thu nhanh theo ngày (KPI) + bảng Stored Procedure
│   └── Program.cs                       # Khởi chạy ứng dụng
│
├── Lab05_Tiet1_AdoNet/                  # [Buổi 5] Console App thực hành ADO.NET thuần trên MySQL
│   ├── Program.cs                       # Menu điều hướng chạy 4 bài thực hành (Tiết 1 & Tiết 4)
│   └── Exercises/
│       ├── Bai1_DemSanPham_Scalar.cs    # Đếm tổng mặt hàng bằng ExecuteScalar()
│       ├── Bai2_CapNhatTonKho_NonQuery.cs # Cập nhật tồn kho an toàn bằng ExecuteNonQuery() + MySqlParameter
│       ├── Bai3_DocDanhSach_DataReader.cs # Đọc danh sách sản phẩm bằng MySqlDataReader
│       └── Bai4_DemoTransaction_Rollback.cs # Kiểm chứng Rollback với MySqlTransaction
│
└── README.md                            # Tài liệu mô tả dự án
```

---

## 📦 4. Các chức năng đã thực hiện

### 4.1. Buổi 1 – Xây dựng RESTful Web API và WinForms Client

**Phân hệ quản lý nhóm hàng (`Categories`):**
- Hiển thị danh sách nhóm hàng, xem chi tiết theo ID, thêm mới, cập nhật, xóa và tìm kiếm theo từ khóa.

**Phân hệ quản lý khách hàng (`Customers`):**
- Hiển thị danh sách khách hàng, xem chi tiết theo ID, thêm mới, cập nhật, xóa, tìm kiếm và kiểm tra trùng số điện thoại (`409 Conflict`).

**Công nghệ xử lý:**
- Giai đoạn đầu sử dụng In-Memory Data và LINQ, kết nối WinForms với Web API qua `HttpClient` và hiển thị bằng `DataGridView`.

### 4.2. Buổi 2 – Bảo mật JWT, xác thực và phân quyền

1. **Đăng nhập và cấp phát Token:** `AuthController` (`POST /api/auth/login`) xác thực tài khoản và cấp JWT Token (chứa `Name` và `Role`, thời hạn 2 giờ).
2. **Cấu hình JWT Authentication:** Cài đặt `Microsoft.AspNetCore.Authentication.JwtBearer`, cấu hình `UseAuthentication()` và `UseAuthorization()` trong `Program.cs`, bảo vệ endpoint bằng `[Authorize]`.
3. **Phân quyền Admin và Cashier:**

| Chức năng | Admin | Cashier |
|---|:---:|:---:|
| Truy cập API có yêu cầu đăng nhập | ✅ | ✅ |
| Truy cập Admin Dashboard | ✅ | ❌ |
| Truy cập Staff POS | ✅ | ✅ |
| Xem / Tìm kiếm / Thêm / Cập nhật khách hàng | ✅ | ✅ |
| Xóa khách hàng | ✅ | ❌ |

4. **Kiểm tra dữ liệu đầu vào (Data Annotations):** Áp dụng `[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]` trên Model `Customer` kết hợp `[ApiController]` để tự động trả về `400 Bad Request` khi dữ liệu không hợp lệ.
5. **Quản lý phiên trên WinForms:** Xây dựng `FormLogin`, `SessionManager`, `ApiClientService` để lưu Token và tự động đính kèm Bearer Token khi gọi API.

### 4.3. Buổi 3 – Tích hợp Cơ sở dữ liệu MySQL (Laragon) và Entity Framework Core (Code-First)

**1. Thiết kế lược đồ 6 bảng quan hệ cho Siêu thị Mini Rau sạch Đà Lạt Farm**

- **`Users`:** Tài khoản đăng nhập và phân quyền (`Id`, `Username`, `Password`, `FullName`, `Role`, `IsActive`) — nạp sẵn 15 tài khoản mẫu.
- **`Categories`:** Danh mục nhóm hàng nông sản (`CategoryId`, `CategoryName`, `Description`) — 15 nhóm hàng đặc trưng Đà Lạt Farm.
- **`Products`:** Mặt hàng nông sản (`ProductId`, `Barcode`, `ProductName`, `Price`, `StockQuantity`, `CategoryId`) — 15 sản phẩm mẫu (`8936001001` – `8936001015`).
- **`Customers`:** Khách hàng thân thiết, điểm tích lũy và hạng thẻ (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`) — 15 khách hàng mẫu.
- **`Orders`:** Hóa đơn bán hàng tại quầy POS (`OrderId`, `OrderCode`, `CreatedAt`, `TotalAmount`, `CashierUsername`, `CustomerId`).
- **`OrderDetails`:** Chi tiết từng dòng hàng trong hóa đơn (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `TotalPrice`).

**2. Chuyển đổi sang MySQL và EF Core Migrations**

- Cấu hình chuỗi kết nối MySQL (Laragon – cổng `3306`) trong `appsettings.json` và đăng ký `SupermarketDbContext` với `Pomelo.EntityFrameworkCore.MySql` trong `Program.cs`.
- Khởi tạo migration (`InitialDaLatFarm6Tables`) và cập nhật database `NguyenHongThanh_DaLatFarmDb` trên MySQL bằng `Add-Migration` / `Update-Database`.
- Sử dụng truy vấn bất đồng bộ (`async/await`, `AsNoTracking()`) trên toàn bộ Controllers.

### 4.4. Buổi 4 – Kiến trúc WinForms Shell (`FormMainShell`), Giao diện `UiTheme` & Phân quyền 3 vai trò

**1. Kiến trúc Single-Form Shell (`FormMainShell.cs`)**

- Bố cục chuẩn `1280 x 720`:
  - `panelSidebar` (bên trái, rộng `230px`): Logo **Đà Lạt Farm**, 6 nút chức năng nghiệp vụ và nút **Đăng xuất**.
  - `panelTopHeader` (phía trên, cao `60px`): Tiêu đề màn hình đang mở (`lblTitle`) và thông tin tài khoản/vai trò (`lblUserInfo`).
  - `panelUserFooter` (đáy sidebar, cao `60px`): Nút **Đăng xuất**.
  - `panelMainContent` (`Dock = Fill`): Vùng nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), tự động đóng Form cũ và làm nổi bật nút menu đang chọn.

**2. Các Form con nghiệp vụ (đồng bộ tông màu Đà Lạt Farm qua `UiTheme`)**

- **`FormPOS`:** Quầy bán hàng thu ngân — quét mã vạch bằng `F2` / `Enter` (`GET /api/ado-products/barcode/{barcode}`), cộng dồn giỏ hàng có kiểm tra tồn kho, tăng/giảm/xóa món, tra cứu SĐT khách hàng thành viên, kiểm tra tiền khách đưa và tính tiền thừa trả khách, thanh toán phím tắt `F9` (`POST /api/checkout`) tự động trừ tồn kho và cộng điểm khách hàng thành viên.
- **`FormCategoryManagement`:** Quản lý danh mục 15 nhóm hàng nông sản Đà Lạt Farm.
- **`FormProductManagement`:** Quản lý sản phẩm nông sản, lọc theo nhóm hàng (`cboFilterCategory`), tìm kiếm theo tên/mã vạch, nút sao chép mã vạch, cảnh báo đỏ hàng sắp hết (`StockQuantity <= 20`) và phân quyền 3 vai trò (`Cashier` chỉ xem, `Warehouse` khóa Xóa, `Admin` toàn quyền).
- **`FormCustomerManagement`:** Quản lý khách hàng thành viên, hạng thẻ và điểm tích lũy.
- **`FormUserManagement`:** Quản trị tài khoản (`GET/POST /api/users`), đặt lại mật khẩu về `123456` (`PUT /api/users/{id}/reset-password`) và khóa/mở khóa tài khoản (`PUT /api/users/{id}/toggle-lock`).
- **`FormQuickReport`:** Báo cáo doanh thu nhanh theo ngày chọn trên `DateTimePicker`, hiển thị 3 thẻ KPI (**Tổng số hóa đơn**, **Tổng doanh thu**, **Mặt hàng bán chạy**) qua `GET /api/orders/quick-report` kèm 2 bảng Stored Procedure (**Doanh thu theo Thu ngân** và **Top 5 Nông sản bán chạy**).

**3. Bảng phân quyền 3 vai trò (RBAC hai lớp: Giao diện + Action Guard + JWT API)**

| Vai trò (Role) | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn |
|---|---|---|---|
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement`, `FormProductManagement` *(chỉ xem & copy mã vạch)* | Thêm/Sửa/Xóa sản phẩm, xóa khách hàng, danh mục, báo cáo doanh thu, quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement` *(khóa nút Xóa)*, `FormCategoryManagement` *(khóa nút Xóa)* | Xóa dữ liệu, bán hàng POS, khách hàng, báo cáo doanh thu, quản trị tài khoản |

### 4.5. Buổi 5 – ADO.NET Nâng cao (`MySqlConnector`), Stored Procedure & Giao dịch POS Checkout (ACID)

Toàn bộ nội dung Buổi 5 được triển khai trên **MySQL (`NguyenHongThanh_DaLatFarmDb`)** bằng gói `MySqlConnector`, giữ đúng tên cột thực tế của đề tài **Đà Lạt Farm**:

**1. Tiết 1 & Tiết 4 – Console App thực hành ADO.NET thuần (`Lab05_Tiet1_AdoNet`)**
- **`Bai1_DemSanPham_Scalar.cs`:** Mở/đóng `MySqlConnection` an toàn trong khối `using`, đếm tổng số sản phẩm bằng `ExecuteScalar()`.
- **`Bai2_CapNhatTonKho_NonQuery.cs`:** Cập nhật `StockQuantity` bằng `ExecuteNonQuery()` kết hợp `MySqlParameter` (`@Stock`, `@Id`) chống SQL Injection, kiểm tra `rowsAffected`.
- **`Bai3_DocDanhSach_DataReader.cs`:** Đọc danh sách nông sản tuần tự một chiều (Connected Mode) bằng `MySqlDataReader` và xử lý an toàn `DBNull.Value`.
- **`Bai4_DemoTransaction_Rollback.cs`:** Mô phỏng trừ tồn kho SP 1 rồi phát sinh lỗi ở bước 2 để kiểm chứng `MySqlTransaction.Rollback()` hoàn tác sạch dữ liệu trên MySQL.

**2. Tiết 2 – API Tra cứu Barcode siêu tốc & Mô hình Ngắt kết nối (`AdoProductController`)**
- `GET /api/ado-products/barcode/{barcode}`: Tra cứu sản phẩm theo mã vạch bằng `MySqlDataReader` (Connected Mode, tối ưu cho quầy POS).
- `GET /api/ado-products/disconnected-cache`: Nạp toàn bộ sản phẩm vào bảng ảo `DataTable` trên RAM thông qua `MySqlDataAdapter.Fill()` (Disconnected Mode).
- `GET /api/ado-products/filter-stock?minStock=50` *(Bài tập 2.1)*: Lọc các mặt hàng sắp hết kho cần nhập thêm.
- `GET /api/ado-products/category-counts` *(Bài tập 2.2)*: Đếm số lượng sản phẩm theo từng nhóm hàng bằng `DataTable`.

**3. Tiết 3 – MySQL Stored Procedures & API Báo cáo (`ReportsController`)**
- Tạo 3 Stored Procedures trên MySQL (`NguyenHongThanh_DaLatFarmDb`):
  - `sp_GetRevenueByCashier()`: Gom nhóm theo `CashierUsername`, tính tổng đơn, tổng doanh thu và điểm thưởng (`FLOOR(TotalAmount / 10000)`).
  - `sp_GetRevenueByDateRange(p_FromDate, p_ToDate)` *(Bài tập 3.1)*: Thống kê doanh thu thu ngân theo khoảng ngày.
  - `sp_GetTop5SellingProducts()` *(Bài tập 3.2)*: Kết nối `OrderDetails` và `Products` lấy Top 5 nông sản bán chạy nhất.
- Xây dựng `ReportsController` đặt `CommandType.StoredProcedure` kết hợp `MySqlDataReader`:
  - `GET /api/reports/revenue-by-cashier`
  - `GET /api/reports/revenue-by-date?from=...&to=...`
  - `GET /api/reports/top-5-products`

**4. Tiết 5 – API Thanh toán POS & Hủy đơn chuẩn ACID (`CheckoutController`)**
- `POST /api/checkout`: Bọc kín 4 bước liên hoàn trong `MySqlTransaction`:
  1. `INSERT INTO Orders` và lấy khóa chính vừa sinh bằng `SELECT LAST_INSERT_ID()`.
  2. Kiểm tra tồn kho thực tế (`StockQuantity >= Quantity`); nếu vượt tồn kho lập tức ném `InvalidOperationException`.
  3. `INSERT INTO OrderDetails` và `UPDATE Products` trừ tồn kho.
  4. `UPDATE Customers` cộng điểm tích lũy (`10.000đ = 1 điểm`).
  - Thành công toàn bộ mới gọi `transaction.Commit()`; gặp lỗi sẽ gọi `transaction.Rollback()` và trả `400 Bad Request` (không sinh hóa đơn rác, không trừ nhầm tồn kho).
- `DELETE /api/checkout/cancel/{orderId}` *(Bài tập mở rộng)*: Hủy hóa đơn trong `MySqlTransaction` — hoàn trả tồn kho cho từng sản phẩm trong `Products`, trừ lại điểm thưởng trong `Customers`, sau đó xóa `OrderDetails` rồi xóa `Orders`.

---

## 🔐 5. Tài khoản đăng nhập và kiểm thử

### 5.1. Tài khoản mẫu (15 tài khoản trong bảng `Users` – mật khẩu chung: `123456`)

| Username | Password | Role | Phạm vi chức năng |
|---|---|---|---|
| `admin01`, `admin02`, `admin_backup`, `supervisor` | 123456 | Admin | Toàn quyền 6 phân hệ & Báo cáo doanh thu |
| `cashier01` – `cashier06` | 123456 | Cashier | Màn hình POS, Khách hàng thành viên, Tra cứu Sản phẩm (chỉ xem) |
| `ware01` – `ware05` | 123456 | Warehouse | Danh mục nhóm hàng, Sản phẩm & Tồn kho (khóa Xóa) |

**Mã vạch mẫu để test `FormPOS` và `AdoProductController`:** từ `8936001001` đến `8936001015`.

### 5.2. Kiểm thử JWT và ADO.NET trên Swagger

**Địa chỉ Swagger:**

```text
https://localhost:7123/swagger
```

1. Chạy project `MiniSupermarket.API`.
2. Gọi `POST /api/auth/login` với tài khoản mẫu (ví dụ `admin01` / `123456`).
3. Sao chép `token` trong Response Body.
4. Nhấn **Authorize** trên Swagger, nhập `Bearer <JWT_Token>` rồi nhấn **Authorize**.
5. Kiểm thử các API được bảo vệ (`categories`, `products`, `customers`, `orders`, `users`) và 3 nhóm API Buổi 5 (`ado-products`, `reports`, `checkout`).

### 5.3. Kết quả kiểm thử phân quyền & ACID Buổi 5

| Tình huống kiểm thử | Kết quả |
|---|---|
| Gọi API bảo vệ khi chưa đăng nhập | `401 Unauthorized` |
| Cashier truy cập Staff POS / `orders/checkout` | `200 OK` |
| Cashier / Warehouse truy cập `orders/quick-report` hoặc `users` | `403 Forbidden` |
| Cashier gọi `POST/PUT/DELETE` trên `products` hoặc `categories` | `403 Forbidden` |
| Admin truy cập `orders/quick-report` và `users` | `200 OK` |
| Cashier xóa khách hàng / sản phẩm | `403 Forbidden` |
| Admin xóa khách hàng thành công | `204 No Content` |
| Gửi dữ liệu khách hàng không hợp lệ | `400 Bad Request` |
| Thêm sản phẩm trùng `Barcode` hoặc khách hàng trùng `PhoneNumber` | `409 Conflict` |
| Đăng nhập `cashier01` trên WinForms | Hiện POS, Khách hàng & Sản phẩm (chỉ xem), mở mặc định `FormPOS` |
| Đăng nhập `ware01` trên WinForms | Chỉ hiện Danh mục & Sản phẩm (khóa Xóa), mở mặc định `FormProductManagement` |
| Đăng nhập `admin01` trên WinForms | Hiện đủ 6 nút, mở mặc định `FormCategoryManagement` |
| Nhấn Đăng xuất trên `FormMainShell` | Xóa sạch `SessionManager` và quay về `FormLogin` |
| `GET /api/ado-products/barcode/8936001001` | `200 OK` – trả về *Xà lách Lolo Xanh thủy canh (Túi 500g)* |
| `GET /api/ado-products/barcode/999999` | `404 Not Found` |
| `GET /api/ado-products/disconnected-cache` | `200 OK` – trả danh sách sản phẩm lưu đệm qua `DataTable` |
| `POST /api/checkout` với số lượng hợp lệ | `200 OK` – `Commit()`, tạo đơn, trừ tồn kho và cộng điểm khách |
| `POST /api/checkout` mua vượt tồn kho (VD: `quantity: 9999`) | `400 Bad Request` – `Rollback()`, không sinh đơn rác, không trừ nhầm tồn |
| `GET /api/reports/revenue-by-cashier` & `top-5-products` | `200 OK` – trả đúng dữ liệu thống kê từ MySQL Stored Procedures |
| `DELETE /api/checkout/cancel/{orderId}` | `200 OK` – hủy đơn, cộng trả tồn kho và trừ lại điểm thưởng |

---

## 🌐 6. Cấu hình kết nối API và CSDL

- **BaseAddress API (Backend & WinForms):** `https://localhost:7123/api/`
- **MySQL (Laragon):** Port `3306`, database `NguyenHongThanh_DaLatFarmDb`.
- **Lưu ý SSL máy dev:** Nếu WinForms báo lỗi chứng chỉ SSL khi gọi `https://localhost:7123`, chạy lệnh:

```powershell
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

---

## 🚀 7. Hướng dẫn chạy chương trình

**Bước 1:** Khởi động Laragon và đảm bảo MySQL (Port `3306`) đang chạy.

**Bước 2:** Mở Solution `Mini-SuperMarket-NguyenHongThanh.sln` bằng Visual Studio.

**Bước 3:** Chạy `Update-Database` trong **Package Manager Console** (Default project: `MiniSupermarket.API`) nếu máy chưa có database `NguyenHongThanh_DaLatFarmDb`.

**Bước 4:** Mở HeidiSQL / phpMyAdmin, chọn database `NguyenHongThanh_DaLatFarmDb` và chạy script tạo 3 Stored Procedures (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`).

**Bước 5:** Chạy project Console `Lab05_Tiet1_AdoNet` và chọn lần lượt `1 → 4` để kiểm thử Tiết 1 & Tiết 4 (`ExecuteScalar`, `ExecuteNonQuery`, `MySqlDataReader`, `MySqlTransaction` Rollback).

**Bước 6:** Chạy project `MiniSupermarket.API` (profile `https`, cổng `7123`).

**Bước 7:** Kiểm tra API, JWT và các endpoint Buổi 5 trên Swagger tại `https://localhost:7123/swagger`.

**Bước 8:** Chạy project `MiniSupermarket.WinForms`.

**Bước 9:** Đăng nhập lần lượt bằng `admin01`, `cashier01` hoặc `ware01` (mật khẩu `123456`) để kiểm thử giao diện `FormMainShell`, quầy POS (mã `8936001001`, tra cứu SĐT khách, thanh toán ACID), tra cứu sản phẩm, báo cáo nhanh + bảng Stored Procedure và phân quyền 3 vai trò.

---

## 👨‍🎓 8. Thông tin sinh viên

- **Họ và tên:** Nguyễn Hồng Thanh
- **Mã sinh viên: 2124110220
- **Lớp học phần: CCQ2411G
- **Môn học:** Lập trình Ứng dụng .NET Core (229162)
- **Đề tài:** Hệ thống Quản lý Siêu thị Mini Rau sạch Đà Lạt Farm