
# HỆ THỐNG ĐẶT VÉ SỰ KIỆN PHÂN TÁN

## 1. Giới thiệu

**Đề tài 03 – Hệ thống đặt vé sự kiện phân tán**

 Học phần Phát triển ứng dụng phân tán.

Hệ thống cho phép người dùng xem sự kiện, đặt vé, kiểm tra trạng thái và xem lịch sử đặt vé. Yêu cầu đặt vé được xử lý bất đồng bộ thông qua RabbitMQ và Booking Worker.

## 2. Công nghệ sử dụng

- C#, .NET 10, ASP.NET Core Minimal API
- SQL Server, Entity Framework Core
- RabbitMQ, Booking Worker
- Console Client, HttpClient
- Docker Compose, Git, GitHub, VS Code

## 3. Cấu trúc và kiến trúc

Các thành phần chính:

- `Ticket.Api`: Cung cấp REST API.
- `Booking.Worker`: Xử lý yêu cầu đặt vé.
- `Ticket.Client`: Giao diện Console.
- `SQL Server`: Lưu dữ liệu.
- `RabbitMQ`: Truyền thông điệp bất đồng bộ.

Quy trình:

Client → Ticket API → RabbitMQ → Booking Worker → SQL Server.

API lưu đơn đặt vé với trạng thái `Pending`. Worker kiểm tra số vé và cập nhật `Confirmed` hoặc `Rejected`.

## 4. Các chức năng

### REST API

- `GET /events`: Danh sách sự kiện.
- `GET /events/{id}`: Chi tiết sự kiện.
- `POST /bookings`: Đặt vé.
- `GET /bookings/{id}`: Trạng thái đặt vé.
- `GET /users/{userId}/bookings`: Lịch sử đặt vé.

### Console Client

1. Xem danh sách sự kiện.
2. Xem chi tiết sự kiện.
3. Đặt vé.
4. Kiểm tra trạng thái đặt vé.
5. Xem lịch sử đặt vé.

## 5. Hướng dẫn chạy

Yêu cầu: .NET 10 SDK, SQL Server, Docker Desktop.

Cấu hình `DefaultConnection` trong `appsettings.json` của API và Worker.

Khởi động RabbitMQ:

```powershell
docker compose up -d
```

Nếu đã chạy RabbitMQ bằng container riêng, không cần tạo thêm container trùng tên hoặc cổng.

Build dự án:

```powershell
dotnet build TicketSystem.slnx
```

**Terminal 1 – Ticket API:**

```powershell
dotnet run --project src/Ticket.Api --no-launch-profile --urls http://localhost:5100
```

**Terminal 2 – Booking Worker:**

```powershell
dotnet run --project src/Booking.Worker
```

**Terminal 3 – Console Client:**

```powershell
dotnet run --project src/Ticket.Client
```

RabbitMQ Management: http://localhost:15672

## 6. Tiến độ thực hiện

### Tuần 1 – Khởi tạo
- Tạo solution .NET 10 và ba project.
- Khởi tạo GitHub repository.

### Tuần 2 – Database và Event API
- Kết nối SQL Server, tạo Models và Migrations.
- Hoàn thành API danh sách và chi tiết sự kiện.

### Tuần 3 – Booking API
- Xây dựng API đặt vé, kiểm tra trạng thái và lịch sử.
- Lưu đơn đặt vé với trạng thái `Pending`.

### Tuần 4 – RabbitMQ
- Cài đặt Docker và RabbitMQ.
- Cấu hình cổng 5672, 15672 và kiểm tra kết nối.

### Tuần 5 – RabbitMQ và Worker
- Tích hợp RabbitMQ vào API.
- Worker xử lý đặt vé bất đồng bộ.
- Cập nhật trạng thái `Confirmed` hoặc `Rejected`.

### Tuần 6 – Kiểm thử hệ thống
- Kiểm thử thành công 5/5 API.
- Kiểm tra Worker, RabbitMQ và số vé còn lại.
- Bổ sung Docker Compose và hoàn thiện cấu hình.

### Tuần 7 – Console Client
- Hoàn thiện Console Client với 5 chức năng.
- Kết nối API bằng HttpClient.
- Xử lý lỗi và hiển thị tiếng Việt.
- Build và kiểm thử thành công 5/5 chức năng.
- Đơn đặt vé ID 12 chuyển từ `Pending` sang `Confirmed`.
- Số vé còn lại giảm từ 495 xuống 494.

### Kế hoạch tiếp theo
- **Tuần 8:** Kiểm thử tự động, xử lý đồng thời và lỗi.
- **Tuần 9:** Hoàn thiện hệ thống, tài liệu và báo cáo.

## 7. Quản lý mã nguồn

Repository:

https://github.com/DTC245200126/He-Thong-Dat-Ve-Su-Kien-Phan-Tan

Các nhánh chính:

- `main`
- `feature/database-events`
- `feature/booking`
- `feature/rabbitmq-worker`
- `feature/testing-week6`
- `feature/console-client-week7`

Mã nguồn được cập nhật qua GitHub và Pull Request theo từng tuần.
