# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API và kết nối WinForms Client (CRUD)  
> **Mở rộng:**  
> - Buổi 2 – Bảo mật JWT, xác thực và phân quyền người dùng  
> - Buổi 3 – Tích hợp Cơ sở dữ liệu MySQL (Laragon) và Entity Framework Core (Code-First)  
> - Buổi 4 – Thiết kế kiến trúc WinForms Shell (`FormMainShell`), nhúng Form con động, giao diện đồng bộ `UiTheme` và phân quyền 3 vai trò (`Admin / Cashier / Warehouse`)

---

## 🏗️ 1. Mô hình kiến trúc hệ thống (Client - Server)

Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (`GET`, `POST`, `PUT`, `DELETE`, `Search`, `Checkout`, `QuickReport`). Backend tích hợp JWT Authentication để xác thực và phân quyền người dùng, kết nối MySQL thông qua Entity Framework Core.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0), giao diện quản lý tại quầy theo kiến trúc Single-Form Shell (`FormMainShell`). Sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API, hiển thị dữ liệu lên `DataGridView`, đồng bộ bảng màu xanh lá/mint **Đà Lạt Farm** qua `UiTheme`, bố cục responsive bằng `Dock` + `TableLayoutPanel` và nhúng động các Form con nghiệp vụ theo vai trò.

---

## 🛠️ 2. Công nghệ và công cụ sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0).
- **Backend:** ASP.NET Core Web API, Controllers, Entity Framework Core (Code-First & Migrations), LINQ, Async/Await.
- **Cơ sở dữ liệu:** MySQL chạy qua Laragon (Port `3306`, user `root`, mật khẩu trống, database `NguyenHongThanh_DaLatFarmDb`), `Pomelo.EntityFrameworkCore.MySql`.
- **Frontend:** Windows Forms App (.NET 8.0), Single-Form Shell Architecture, `UiTheme`, `HttpClient`, `System.Net.Http.Json`.
- **Bảo mật:** JWT (JSON Web Token), JWT Bearer Authentication, Authorization (RBAC hai lớp: giao diện + action guard + API).
- **Kiểm tra dữ liệu:** Data Annotations, ModelState.
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`).
- **Môi trường phát triển:** Visual Studio 2022 / 2026.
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
│   │   ├── CategoriesController.cs      # API CRUD và tìm kiếm nhóm hàng
│   │   ├── CustomersController.cs       # API CRUD và tìm kiếm khách hàng
│   │   ├── ProductsController.cs        # API CRUD, tìm kiếm và tra cứu theo Barcode
│   │   ├── UsersController.cs           # API quản trị tài khoản, reset MK, khóa/mở khóa
│   │   └── OrdersController.cs          # API thanh toán POS (checkout) & báo cáo nhanh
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
│   │   └── OrderDetail.cs               # Thực thể Chi tiết hóa đơn (OrderDetails)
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
│   ├── FormPOS.cs                       # Màn hình bán hàng tại quầy (POS)
│   ├── FormCategoryManagement.cs        # Quản lý nhóm hàng
│   ├── FormProductManagement.cs         # Quản lý sản phẩm nông sản & tồn kho
│   ├── FormCustomerManagement.cs        # Quản lý khách hàng thành viên
│   ├── FormUserManagement.cs            # Quản trị tài khoản & phân quyền
│   ├── FormQuickReport.cs               # Báo cáo doanh thu nhanh theo ngày (KPI)
│   └── Program.cs                       # Khởi chạy ứng dụng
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

- **`FormPOS`:** Quầy bán hàng thu ngân — quét mã vạch bằng `Enter` (`GET /api/products/barcode/{barcode}`), cộng dồn giỏ hàng, tính tiền thừa trả khách, thanh toán phím tắt `F9` (`POST /api/orders/checkout`) tự động trừ tồn kho và cộng điểm khách hàng thành viên.
- **`FormCategoryManagement`:** Quản lý danh mục 15 nhóm hàng nông sản Đà Lạt Farm.
- **`FormProductManagement`:** Quản lý sản phẩm nông sản, lọc theo nhóm hàng (`cboFilterCategory`) và tìm kiếm theo tên/mã vạch.
- **`FormCustomerManagement`:** Quản lý khách hàng thành viên, hạng thẻ và điểm tích lũy.
- **`FormUserManagement`:** Quản trị tài khoản (`GET/POST /api/users`), đặt lại mật khẩu về `123456` (`PUT /api/users/{id}/reset-password`) và khóa/mở khóa tài khoản (`PUT /api/users/{id}/toggle-lock`).
- **`FormQuickReport`:** Báo cáo doanh thu nhanh theo ngày chọn trên `DateTimePicker`, hiển thị 3 thẻ KPI (**Tổng số hóa đơn**, **Tổng doanh thu**, **Mặt hàng bán chạy**) qua `GET /api/orders/quick-report`.

**3. Bảng phân quyền 3 vai trò (RBAC hai lớp: Giao diện + Action Guard + JWT API)**

| Vai trò (Role) | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn |
|---|---|---|---|
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Danh mục, sản phẩm/kho, báo cáo doanh thu, quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, khách hàng, báo cáo doanh thu, quản trị tài khoản |

---

## 🔐 5. Tài khoản đăng nhập và kiểm thử

### 5.1. Tài khoản mẫu (15 tài khoản trong bảng `Users` – mật khẩu chung: `123456`)

| Username | Password | Role | Phạm vi chức năng |
|---|---|---|---|
| `admin01`, `admin02`, `admin_backup`, `supervisor` | 123456 | Admin | Toàn quyền 6 phân hệ & Báo cáo doanh thu |
| `cashier01` – `cashier06` | 123456 | Cashier | Màn hình POS, Khách hàng thành viên |
| `ware01` – `ware05` | 123456 | Warehouse | Danh mục nhóm hàng, Sản phẩm & Tồn kho |

**Mã vạch mẫu để test `FormPOS`:** từ `8936001001` đến `8936001015`.

### 5.2. Kiểm thử JWT trên Swagger

**Địa chỉ Swagger:**

```text
https://localhost:7123/swagger
```

1. Chạy project `MiniSupermarket.API`.
2. Gọi `POST /api/auth/login` với tài khoản mẫu (ví dụ `admin01` / `123456`).
3. Sao chép `token` trong Response Body.
4. Nhấn **Authorize** trên Swagger, nhập `Bearer <JWT_Token>` rồi nhấn **Authorize**.
5. Kiểm thử các API được bảo vệ (`categories`, `products`, `customers`, `orders`, `users`).

### 5.3. Kết quả kiểm thử phân quyền

| Tình huống kiểm thử | Kết quả |
|---|---|
| Gọi API bảo vệ khi chưa đăng nhập | `401 Unauthorized` |
| Cashier truy cập Staff POS / `orders/checkout` | `200 OK` |
| Cashier / Warehouse truy cập `orders/quick-report` hoặc `users` | `403 Forbidden` |
| Admin truy cập `orders/quick-report` và `users` | `200 OK` |
| Cashier xóa khách hàng / sản phẩm | `403 Forbidden` |
| Admin xóa khách hàng thành công | `204 No Content` |
| Gửi dữ liệu khách hàng không hợp lệ | `400 Bad Request` |
| Đăng nhập `cashier01` trên WinForms | Chỉ hiện POS & Khách hàng, mở mặc định `FormPOS` |
| Đăng nhập `ware01` trên WinForms | Chỉ hiện Danh mục & Sản phẩm, mở mặc định `FormProductManagement` |
| Đăng nhập `admin01` trên WinForms | Hiện đủ 6 nút, mở mặc định `FormCategoryManagement` |
| Nhấn Đăng xuất trên `FormMainShell` | Xóa sạch `SessionManager` và quay về `FormLogin` |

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

**Bước 4:** Chạy project `MiniSupermarket.API` (profile `https`, cổng `7123`).

**Bước 5:** Kiểm tra API và JWT trên Swagger tại `https://localhost:7123/swagger`.

**Bước 6:** Chạy project `MiniSupermarket.WinForms`.

**Bước 7:** Đăng nhập lần lượt bằng `admin01`, `cashier01` hoặc `ware01` (mật khẩu `123456`) để kiểm thử giao diện `FormMainShell`, quầy POS (mã `8936001001`), báo cáo nhanh và phân quyền 3 vai trò.

---

## 👨‍🎓 8. Thông tin sinh viên

- **Họ và tên:** Nguyễn Hồng Thanh
- **Mã sinh viên: 2124110220
- **Lớp học phần: CCQ2411G
- **Môn học:** Lập trình Ứng dụng .NET Core (229162)
- **Đề tài:** Hệ thống Quản lý Siêu thị Mini Rau sạch Đà Lạt Farm