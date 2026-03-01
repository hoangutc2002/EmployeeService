# 🚀 Employee Service API

Hệ thống API quản lý cán bộ được xây dựng bằng **.NET 9**, áp dụng
**Clean Architecture** và các nguyên tắc thiết kế phần mềm hiện đại, phù
hợp triển khai trong môi trường doanh nghiệp.

------------------------------------------------------------------------

# 📌 Tổng quan

Employee Service API cung cấp đầy đủ các chức năng quản lý cán bộ
(CRUD), xác thực bằng JWT, ghi log thay đổi dữ liệu, tối ưu hiệu năng
bằng Redis Cache và triển khai bằng Docker.

Dự án được thiết kế theo hướng dễ mở rộng, dễ bảo trì và sẵn sàng triển
khai thực tế.

------------------------------------------------------------------------

# ✨ Chức năng chính

## 🔹 1. Quản lý cán bộ

-   Thêm mới cán bộ
-   Cập nhật thông tin cán bộ
-   Xóa cán bộ
-   Lấy danh sách cán bộ (có phân trang & tìm kiếm)
-   Xem chi tiết cán bộ theo ID

## 🔐 2. Xác thực & phân quyền

-   Đăng ký tài khoản
-   Đăng nhập
-   Cấp JWT Access Token
-   Bảo vệ API bằng Bearer Token

## 📊 3. Audit Logging (Theo dõi thay đổi dữ liệu)

Ghi lại toàn bộ thao tác: - Thêm - Sửa - Xóa

Thông tin lưu lại: - UserId - Loại thao tác - Tên bảng/Entity - Dữ liệu
trước khi thay đổi - Dữ liệu sau khi thay đổi - Thời gian thực hiện

## ⚡ 4. Tối ưu hiệu năng

-   Sử dụng Redis Cache cho API danh sách
-   Tự động xóa cache khi dữ liệu thay đổi

------------------------------------------------------------------------

# 🏗 Kiến trúc hệ thống

Dự án áp dụng:

-   Clean Architecture
-   Dependency Injection
-   Repository Pattern
-   Separation of Concerns

## 📁 Cấu trúc project

```
EmployeeService
│
├── EmployeeService.Api
│   ├── Controllers
│   ├── Extensions
│   ├── Middlewares
│   ├── logs
│
├── EmployeeService.Application
│   ├── Common
│   ├── DTOs
│   ├── Interfaces
│   └── Services
│
├── EmployeeService.Domain
│   ├── Entities
│   ├── Enums
│   └── ValueObjects
│
└── EmployeeService.Infrastructure
    ├── Extensions
    ├── Identity
    ├── Persistence
    ├── Repositories
    ├── Seed
    └── Services
```

## 🔁 Luồng xử lý

Controller\
→ Application Layer\
→ Repository Interface\
→ Infrastructure Implementation\
→ PostgreSQL Database

### 🎯 Lợi ích

-   Dễ mở rộng
-   Dễ test
-   Tách biệt business logic
-   Phù hợp hệ thống doanh nghiệp

------------------------------------------------------------------------

# 🛠 Công nghệ sử dụng

-   .NET 9
-   ASP.NET Core Web API
-   Entity Framework Core (Code First)
-   ASP.NET Core Identity
-   JWT Authentication
-   PostgreSQL
-   Redis
-   Serilog (Structured Logging)
-   Swagger / OpenAPI
-   Docker & Docker Compose

------------------------------------------------------------------------

# 🔒 Bảo mật

Sau khi đăng nhập thành công, hệ thống trả về JWT Access Token.

Khi gọi API cần gửi Header:

Authorization: Bearer {access_token}

Hệ thống sẽ: - Kiểm tra chữ ký token - Kiểm tra thời hạn token - Kiểm
tra quyền truy cập

------------------------------------------------------------------------

# 🗄 Database

-   Sử dụng PostgreSQL
-   Áp dụng Code First Migration
-   Tự động migrate khi chạy Docker

------------------------------------------------------------------------

# 🧠 Chiến lược Cache

-   Cache danh sách cán bộ bằng Redis
-   Khi có thao tác thêm/sửa/xóa → tự động xóa cache liên quan

Giúp: - Giảm tải Database - Tăng tốc độ phản hồi - Đảm bảo dữ liệu luôn
nhất quán

------------------------------------------------------------------------

# 📦 Hướng dẫn chạy hệ thống

## 1️⃣ Clone source code
```

git clone https://github.com/hoangutc2002/EmployeeService.git

```
## 2️⃣ Di chuyển vào thư mục dự án
```

cd EmployeeService

```
## 3️⃣ Chạy Docker
```

docker-compose up -d --build

```
Hệ thống sẽ tự động: - Build API - Khởi động PostgreSQL - Khởi động
Redis - Tạo database - Apply migration

------------------------------------------------------------------------

# 🌐 Truy cập Swagger

Sau khi chạy thành công:
```

http://localhost:8080/swagger/index.html

```

------------------------------------------------------------------------

# 👨‍💻 Tác giả

Nguyễn Huy Hoàng\
Backend Developer (.NET)

------------------------------------------------------------------------

# 📄 Ghi chú

Dự án được xây dựng nhằm mục đích học tập và trình diễn kiến trúc hệ
thống backend theo chuẩn doanh nghiệp.
