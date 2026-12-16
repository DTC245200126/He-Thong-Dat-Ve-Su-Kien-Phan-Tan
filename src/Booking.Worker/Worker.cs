
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Ticket.Api.Data;
using Ticket.Api.Messaging;

namespace Booking.Worker;

public class Worker(
    ILogger<Worker> logger,
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: "booking.requests",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        // Chỉ xử lý một message tại một thời điểm
        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var message = JsonSerializer.Deserialize<BookingMessage>(
                    ea.Body.Span);

                if (message == null)
                    throw new InvalidOperationException(
                        "BookingMessage không hợp lệ.");

                await ProcessBookingAsync(message, stoppingToken);

                await channel.BasicAckAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    cancellationToken: stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Lỗi xử lý message đặt vé.");

                // Giữ message để kiểm tra, không tự động lặp vô hạn
                await channel.BasicNackAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "booking.requests",
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        logger.LogInformation(
            "Booking Worker đang chờ message từ RabbitMQ.");

        await Task.Delay(
            Timeout.InfiniteTimeSpan,
            stoppingToken);
    }

    private async Task ProcessBookingAsync(
        BookingMessage message,
        CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        var booking = await db.Bookings
            .FirstOrDefaultAsync(
                b => b.Id == message.BookingId,
                cancellationToken);

        if (booking == null)
            throw new InvalidOperationException(
                $"Không tìm thấy Booking ID {message.BookingId}.");

        // Tránh xử lý lại Booking đã hoàn tất
        if (booking.Status != "Pending")
        {
            logger.LogInformation(
                "Booking {Id} đã xử lý, bỏ qua.",
                booking.Id);
            return;
        }

        // Trừ vé có điều kiện ngay tại SQL Server
        var updated = await db.Events
            .Where(e =>
                e.Id == booking.EventId &&
                e.AvailableTickets >= booking.Quantity)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    e => e.AvailableTickets,
                    e => e.AvailableTickets - booking.Quantity),
                cancellationToken);

        booking.Status = updated == 1
            ? "Confirmed"
            : "Rejected";

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation(
            "Booking {Id}: {Status}",
            booking.Id,
            booking.Status);
    }
}
