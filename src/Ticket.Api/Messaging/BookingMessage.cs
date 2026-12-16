
namespace Ticket.Api.Messaging;

public record BookingMessage(
    int BookingId,
    int EventId,
    int UserId,
    int Quantity
);
