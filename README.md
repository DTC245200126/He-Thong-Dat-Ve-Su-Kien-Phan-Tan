# HỆ THỐNG ĐẶT VÉ SỰ KIỆN PHÂN TÁN

## 1. Giới thiệu

Đồ án học phần Phát triển ứng dụng phân tán.

**Đề tài 03: Hệ thống đặt vé sự kiện phân tán.**

Hệ thống cho phép người dùng xem danh sách sự kiện, xem chi tiết sự kiện, gửi yêu cầu đặt vé và theo dõi trạng thái đặt vé.

Hệ thống sử dụng RabbitMQ và Booking Worker để xử lý yêu cầu đặt vé bất đồng bộ.

## 2. Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 10
- Backend: ASP.NET Core Minimal API
- Database: SQL Server
- ORM: Entity Framework Core
- Client: Console Application
- Message Broker: RabbitMQ
- Background Service: Booking Worker
- Container: Docker, Docker Compose
- Công cụ: Visual Studio Code, Git, GitHub, SSMS

## 3. Cấu trúc dự án

```text
He-Thong-Dat-Ve-Su-Kien-Phan-Tan/
├── TicketSystem.slnx
├── docker-compose.yml
├── README.md
├── .gitignore
└── src/
    ├── Ticket.Api/
    │   ├── Data/
    │   ├── DTOs/
    │   ├── Models/
    │   ├── Migrations/
    │   └── Program.cs
    ├── Booking.Worker/
    └── Ticket.Client/
```

## 4. Kiến trúc hệ thống

```text
Ticket Client
    |
    v
Ticket API
    |        \
    v         v
RabbitMQ   SQL Server
    |
    v
Booking Worker
    |
    v
SQL Server Database
```

**Quy trình hoạt động:**

1. Client gửi yêu cầu đặt vé đến Ticket API.
2. API lưu Booking với trạng thái `Pending` và gửi thông điệp vào RabbitMQ.
3. Booking Worker nhận thông điệp từ hàng đợi `booking.requests`.
4. Worker kiểm tra số lượng vé còn lại.
5. Nếu đủ vé, cập nhật `Confirmed` và giảm số vé còn lại.
6. Nếu không đủ vé, cập nhật `Rejected`.
7. Client truy vấn API để kiểm tra trạng thái đặt vé.

## 5. Các chức năng đã thực hiện

### 5.1. Event API

- `GET /events`: Lấy danh sách sự kiện.
- `GET /events/{id}`: Xem chi tiết sự kiện.

### 5.2. Booking API

- `POST /bookings`: Tạo yêu cầu đặt vé.
- `GET /bookings/{id}`: Xem chi tiết đơn đặt vé.
- `GET /users/{userId}/bookings`: Xem lịch sử đặt vé.

Đơn đặt vé mới được lưu với trạng thái `Pending`, sau đó được Booking Worker xử lý thành `Confirmed` hoặc `Rejected`.

### 5.3. Database

Sử dụng SQL Server với database `TicketBookingDB`.

Các bảng chính:

- Events
- Users
- Bookings

Sử dụng Entity Framework Core Code First và Migrations để quản lý cấu trúc dữ liệu.

### 5.4. RabbitMQ và Booking Worker

- Sử dụng hàng đợi `booking.requests`.
- Ticket API gửi thông điệp đặt vé vào RabbitMQ.
- Booking Worker nhận và xử lý thông điệp bất đồng bộ.
- Kiểm tra số vé còn lại trước khi xác nhận.
- Cập nhật trạng thái Booking và số vé còn lại trong SQL Server.

## 6. Hướng dẫn chạy dự án

### 6.1. Yêu cầu

- .NET 10 SDK
- SQL Server
- Docker Desktop
- Git

### 6.2. Cấu hình Database

Cập nhật `ConnectionStrings:DefaultConnection` trong:

- `src/Ticket.Api/appsettings.json`
- `src/Booking.Worker/appsettings.json`

Thay tên SQL Server instance cho phù hợp với máy đang sử dụng.

Áp dụng EF Core Migrations nếu database chưa được khởi tạo:

```powershell
dotnet ef database update --project src/Ticket.Api --startup-project src/Ticket.Api
```

### 6.3. Khởi động RabbitMQ

Mở Docker Desktop, sau đó chạy:

```powershell
docker compose up -d
```

Kiểm tra container:

```powershell
docker compose ps
```

Truy cập RabbitMQ Management:

http://localhost:15672

Tài khoản phát triển cục bộ: `guest / guest`.

**Lưu ý:** Nếu đã có container `ticket-rabbitmq` chạy riêng, cần xử lý xung đột tên container hoặc cổng trước khi dùng Docker Compose.

### 6.4. Build Solution

```powershell
dotnet build TicketSystem.slnx
```

### 6.5. Chạy Ticket API

Mở Terminal thứ nhất:

```powershell
dotnet run --project src/Ticket.Api --no-launch-profile --urls http://localhost:5100
```

### 6.6. Chạy Booking Worker

Mở Terminal thứ hai:

```powershell
dotnet run --project src/Booking.Worker
```

### 6.7. Kiểm thử API

Mở Terminal PowerShell thứ ba.

**Lấy danh sách sự kiện:**

```powershell
Invoke-RestMethod http://localhost:5100/events
```

**Xem chi tiết sự kiện:**

```powershell
Invoke-RestMethod http://localhost:5100/events/1
```

**Tạo yêu cầu đặt vé:**

```powershell
$body = @{
    eventId = 1
    userId = 1
    quantity = 1
} | ConvertTo-Json

$result = Invoke-RestMethod `
    -Uri "http://localhost:5100/bookings" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body

$result
```

**Kiểm tra trạng thái đặt vé:**

```powershell
Invoke-RestMethod "http://localhost:5100/bookings/$($result.id)"
```

**Xem lịch sử đặt vé:**

```powershell
Invoke-RestMethod http://localhost:5100/users/1/bookings
```

**Lưu ý:** Database cần có dữ liệu sự kiện và người dùng để kiểm thử tạo Booking.

## 7. Tiến độ thực hiện

### Tuần 1 - Khởi tạo dự án

- Tạo solution .NET 10.
- Tạo Ticket.Api, Ticket.Client và Booking.Worker.
- Khởi tạo Git và GitHub repository.

### Tuần 2 - Database và Event API

- Kết nối SQL Server.
- Tạo các Models Event, User, Booking.
- Tạo AppDbContext và EF Core Migrations.
- Xây dựng `GET /events`.
- Xây dựng `GET /events/{id}`.
- Kiểm thử kết nối Database.

### Tuần 3 - Booking API

- Tạo CreateBookingRequest DTO.
- Xây dựng `POST /bookings`.
- Kiểm tra dữ liệu đầu vào.
- Lưu Booking với trạng thái `Pending`.
- Xây dựng `GET /bookings/{id}`.
- Xây dựng `GET /users/{userId}/bookings`.
- Kiểm thử tạo và truy vấn đơn đặt vé.

### Tuần 4 - Chuẩn bị môi trường RabbitMQ

- Kiểm tra và khởi động Docker Desktop.
- Khắc phục lỗi kết nối Docker Engine và WSL2.
- Tải Docker image `rabbitmq:3-management`.
- Tạo và khởi chạy container `ticket-rabbitmq`.
- Cấu hình cổng 5672 và 15672.
- Truy cập RabbitMQ Management thành công.
- Tìm hiểu vai trò của RabbitMQ trong hệ thống phân tán.

**Kết quả:** Hoàn thành chuẩn bị môi trường RabbitMQ.

### Tuần 5 - Tích hợp RabbitMQ và Booking Worker

- Tích hợp RabbitMQ vào Ticket API và Booking Worker.
- Tạo hàng đợi `booking.requests` để gửi và nhận thông điệp.
- API gửi yêu cầu đặt vé vào RabbitMQ.
- Worker xử lý yêu cầu đặt vé bất đồng bộ.
- Cập nhật trạng thái `Confirmed` hoặc `Rejected`.
- Cập nhật số vé còn lại trong SQL Server.
- Build thành công và đẩy mã nguồn lên GitHub.

**Kết quả:** Hoàn thành tích hợp RabbitMQ và Booking Worker, hệ thống xử lý đặt vé bất đồng bộ thành công.

### Tuần 6 - Kiểm thử và hoàn thiện hệ thống

- Kiểm thử thành công 5/5 API bắt buộc.
- Kiểm tra hoạt động của RabbitMQ và Booking Worker.
- Kiểm thử đặt vé thành công (`Confirmed`) và từ chối khi không đủ vé (`Rejected`).
- Xác nhận hệ thống cập nhật chính xác số vé còn lại.
- Tạo và kiểm tra file `docker-compose.yml`.
- Kiểm tra, sửa cấu hình `appsettings.json`.

**Kết quả:** Hệ thống hoạt động đúng trong các trường hợp đã kiểm thử, RabbitMQ và Worker xử lý đặt vé thành công.

### Các giai đoạn tiếp theo

- Hoàn thiện Console Client gọi các API.
- Bổ sung kiểm thử tự động.
- Kiểm thử xử lý đồng thời và các trường hợp lỗi.
- Hoàn thiện tài liệu và báo cáo đồ án.

## 8. Quản lý mã nguồn

Sử dụng GitHub để quản lý mã nguồn.

Repository:

https://github.com/DTC245200126/He-Thong-Dat-Ve-Su-Kien-Phan-Tan

Các nhánh chức năng:

- `main`
- `feature/database-events`
- `feature/booking`
- `feature/rabbitmq-worker`
- `feature/testing-week6`

Mỗi chức năng được phát triển trên nhánh riêng, sau đó tạo Pull Request để hợp nhất vào `main`.

Tiến độ đồ án được cập nhật và commit lên GitHub theo từng tuần.