# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API và kết nối WinForms Client (CRUD)  
> **Mở rộng:** Buổi 2 – Bảo mật JWT, xác thực và phân quyền người dùng

---

## 🏗️ 1. Mô hình kiến trúc hệ thống (Client - Server)

Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search). Ngoài ra, Backend tích hợp JWT Authentication để xác thực và phân quyền người dùng.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0), đóng vai trò giao diện quản lý tại quầy. Sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API, hiển thị dữ liệu lên `DataGridView` và hỗ trợ đăng nhập, quản lý phiên làm việc.

---

## 🛠️ 2. Công nghệ và công cụ sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0).
- **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ.
**Cơ sở dữ liệu:** MySQL chạy qua Laragon (Port `3306`, user `root`, mật khẩu trống), `Pomelo.EntityFrameworkCore.MySql`.
- **Frontend:** Windows Forms App (.NET 8.0), HttpClient, System.Net.Http.Json.
- **Bảo mật:** JWT (JSON Web Token), JWT Bearer Authentication, Authorization.
- **Kiểm tra dữ liệu:** Data Annotations, ModelState.
- **Kiểm thử API:** Swagger UI (Swashbuckle.AspNetCore).
- **Môi trường phát triển:** Visual Studio 2022 / 2026.
- **Quản lý mã nguồn:** GitHub.

---

## 📂 3. Cấu trúc Solution và các phân hệ

```text
MiniSupermarket/
│
├── MiniSupermarket.API/                 # Backend Web API
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs            # Đăng nhập và cấp phát JWT Token
│   │   ├── CategoriesController.cs      # API CRUD và tìm kiếm nhóm hàng
│   │   └── CustomersController.cs       # API CRUD và tìm kiếm khách hàng
│   │
│   ├── Models/
│   │   ├── Category.cs                  # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                  # Thực thể Khách hàng thân thiết
│   │
│   ├── Program.cs                       # Cấu hình dịch vụ, JWT và Middleware
│   └── appsettings.json                 # Cấu hình ứng dụng và khóa JWT
│
├── MiniSupermarket.WinForms/            # Frontend WinForms
│   │
│   ├── FormLogin.cs                     # Giao diện đăng nhập
│   ├── FormCategoryManagement.cs        # Quản lý nhóm hàng
│   ├── FormCustomerManagement.cs        # Quản lý khách hàng
│   ├── SessionManager.cs                # Quản lý Token và vai trò
│   └── Program.cs                       # Khởi chạy ứng dụng
│
└── README.md                            # Tài liệu mô tả dự án
```

---

## 📦 4. Các chức năng đã thực hiện

### 4.1. Buổi 1 – Xây dựng RESTful Web API và WinForms Client

**Phân hệ quản lý nhóm hàng (Categories):**

- Hiển thị danh sách nhóm hàng.
- Xem thông tin nhóm hàng theo ID.
- Thêm nhóm hàng mới.
- Cập nhật thông tin nhóm hàng.
- Xóa nhóm hàng.
- Tìm kiếm nhóm hàng.

**Phân hệ quản lý khách hàng (Customers):**

- Hiển thị danh sách khách hàng.
- Xem thông tin khách hàng theo ID.
- Thêm khách hàng mới.
- Cập nhật thông tin khách hàng.
- Xóa khách hàng.
- Tìm kiếm khách hàng.
- Kiểm tra số điện thoại bị trùng khi thêm khách hàng.

**Công nghệ xử lý:**

- Sử dụng In-Memory Data để lưu trữ dữ liệu tạm thời.
- Sử dụng LINQ để truy vấn và xử lý dữ liệu.
- Sử dụng HttpClient để WinForms giao tiếp với Web API.
- Hiển thị dữ liệu bằng DataGridView.

### 4.2. Buổi 2 – Bảo mật JWT, xác thực và phân quyền

**1. Xây dựng chức năng đăng nhập và cấp phát Token**

- Xây dựng `AuthController` với API `POST /api/auth/login`.
- Kiểm tra thông tin tài khoản đăng nhập.
- Cấp JWT Token khi đăng nhập thành công.
- Token chứa thông tin Username và Role.
- Thời hạn sử dụng Token là 2 giờ.

**2. Cấu hình JWT Authentication**

- Cài đặt thư viện `System.IdentityModel.Tokens.Jwt`.
- Cài đặt thư viện `Microsoft.AspNetCore.Authentication.JwtBearer`.
- Cấu hình JWT Bearer trong `Program.cs`.
- Sử dụng `UseAuthentication()` và `UseAuthorization()` để xử lý xác thực và phân quyền.
- Sử dụng `[Authorize]` để bảo vệ API.

**3. Phân quyền Admin và Cashier**

| Chức năng | Admin | Cashier |
|---|:---:|:---:|
| Truy cập API có yêu cầu đăng nhập | ✅ | ✅ |
| Truy cập Admin Dashboard | ✅ | ❌ |
| Truy cập Staff POS | ✅ | ✅ |
| Xem khách hàng | ✅ | ✅ |
| Tìm kiếm khách hàng | ✅ | ✅ |
| Thêm khách hàng | ✅ | ✅ |
| Cập nhật khách hàng | ✅ | ✅ |
| Xóa khách hàng | ✅ | ❌ |

**4. Kiểm tra dữ liệu đầu vào (Data Annotations)**

Áp dụng các thuộc tính kiểm tra dữ liệu trên Model `Customer`:

- `[Required]`: Bắt buộc nhập dữ liệu.
- `[StringLength]`: Giới hạn độ dài chuỗi.
- `[RegularExpression]`: Kiểm tra định dạng số điện thoại.
- `[Range]`: Giới hạn giá trị điểm tích lũy.


Sử dụng `[ApiController]` để tự động kiểm tra ModelState và trả về `400 BadRequest` khi dữ liệu không hợp lệ.

**5. Tích hợp đăng nhập và quản lý phiên trên WinForms**

- Xây dựng `FormLogin` làm màn hình đăng nhập đầu tiên khi khởi chạy ứng dụng.
- Xây dựng `SessionManager` để lưu trữ JWT Token và Role.
- Xây dựng `ApiClientService` hỗ trợ gọi API đăng nhập và gửi yêu cầu có Bearer Token.
- Cập nhật `FormCategoryManagement` và `FormCustomerManagement` để đính kèm Token khi gọi API.
- Phân quyền giao diện: Tài khoản Cashier không được thao tác nút Xóa khách hàng.

---

### 4.3. Buổi 3 – Tích hợp Cơ sở dữ liệu MySQL (Laragon) và Entity Framework Core (Code-First)

**1. Thiết kế lược đồ 6 bảng quan hệ cho Siêu thị Mini Rau sạch Đà Lạt Farm**

- `Categories`: Danh mục nhóm hàng nông sản (15 nhóm hàng đặc trưng Đà Lạt).
- `Products`: Danh sách mặt hàng rau củ, trái cây, đặc sản Đà Lạt liên kết khóa ngoại `CategoryId` (15 sản phẩm mẫu).
- `Customers`: Khách hàng thân thiết, điểm tích lũy và hạng thẻ (15 khách hàng mẫu).
- `Employees`: Nhân viên thu ngân, quản lý và kho (15 nhân viên mẫu).
- `Invoices`: Hóa đơn bán hàng tại quầy POS liên kết `CustomerId` và `EmployeeId` (15 hóa đơn mẫu).
- `InvoiceDetails`: Chi tiết từng dòng hàng hóa trong hóa đơn POS liên kết `InvoiceId` và `ProductId` (15 chi tiết hóa đơn mẫu).

**2. Chuyển đổi từ In-Memory sang MySQL và EF Core Migrations**

- Cấu hình chuỗi kết nối MySQL (Laragon – cổng `3306`) trong `appsettings.json` và đăng ký `SupermarketDbContext` với `Pomelo.EntityFrameworkCore.MySql` trong `Program.cs`.
- Nạp sẵn dữ liệu mẫu (`HasData`) 15 bản ghi cho mỗi bảng trong `SupermarketDbContext.cs`.
- Khởi tạo migration (`Add-Migration`) và tạo database `NguyenHongThanh_DaLatFarmDb` trên MySQL (`Update-Database`).
- Chuyển đổi `CategoriesController` và `CustomersController` sang truy vấn bất đồng bộ (`async/await`, `AsNoTracking()`) và kiểm thử CRUD, tìm kiếm, lưu trữ bền vững qua Swagger UI và WinForms.

## 🔐 5. Tài khoản đăng nhập và kiểm thử

### 5.1. Tài khoản mẫu

| Username | Password | Role |
|---|---|---|
| admin | 123456 | Admin |
| cashier | 123456 | Cashier |

*Lưu ý: Đây là tài khoản mẫu phục vụ bài thực hành.*

### 5.2. Kiểm thử JWT trên Swagger

**Địa chỉ Swagger:**

```text
https://localhost:7123/swagger
```

**Quy trình kiểm thử:**

1. Chạy project `MiniSupermarket.API`.
2. Truy cập endpoint `POST /api/auth/login`.
3. Nhập Username và Password.
4. Nhấn Execute để nhận JWT Token.
5. Sao chép Token trong Response Body.
6. Nhấn nút Authorize trên Swagger.
7. Nhập Token theo định dạng:

```text
Bearer <JWT_Token>
```

8. Nhấn Authorize để xác thực.
9. Thực hiện kiểm thử các API được bảo vệ.

### 5.3. Kết quả kiểm thử phân quyền

| Tình huống kiểm thử | Kết quả |
|---|---|
| Gọi API bảo vệ khi chưa đăng nhập | 401 Unauthorized |
| Cashier truy cập Staff POS | 200 OK |
| Cashier truy cập Admin Dashboard | 403 Forbidden |
| Admin truy cập Admin Dashboard | 200 OK |
| Cashier xóa khách hàng | 403 Forbidden |
| Admin xóa khách hàng thành công | 204 No Content |
| Gửi dữ liệu khách hàng không hợp lệ | 400 Bad Request |

---

## 🌐 6. Cấu hình kết nối API và CSDL

API sử dụng địa chỉ:

```text
https://localhost:7123/api/
```

Các Form WinForms sử dụng địa chỉ trên làm `BaseAddress` khi giao tiếp với Backend.

**Lưu ý:** Port `7123` phải thống nhất giữa cấu hình chạy Backend và các địa chỉ `BaseAddress` trong WinForms.

---

## 🚀 7. Hướng dẫn chạy chương trình

**Bước 1:** Mở Solution `MiniSupermarket` bằng Visual Studio.

**Bước 2:** Chạy project `MiniSupermarket.API` để khởi động Backend.

**Bước 3:** Truy cập Swagger tại:

```text
https://localhost:7123/swagger
```

**Bước 4:** Kiểm tra chức năng đăng nhập, lấy Token và phân quyền trên Swagger.

**Bước 5:** Chạy project `MiniSupermarket.WinForms`.

**Bước 6:** Đăng nhập bằng tài khoản Admin hoặc Cashier để sử dụng các chức năng quản lý.

---

## 👨‍🎓 8. Thông tin sinh viên

- **Họ và tên:** Nguyễn Hồng Thanh
- **Mã sinh viên:** 2124110220
- **Lớp học phần:** CCQ2411G
