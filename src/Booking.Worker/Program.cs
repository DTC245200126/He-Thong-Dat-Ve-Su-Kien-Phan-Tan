
using Booking.Worker;
using Microsoft.EntityFrameworkCore;
using Ticket.Api.Data;

var builder = Host.CreateApplicationBuilder(args);

// Đọc chuỗi kết nối SQL Server
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

// Đăng ký Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Đăng ký Background Worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();
