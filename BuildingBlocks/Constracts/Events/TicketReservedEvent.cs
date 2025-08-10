

namespace Constracts.Events
{
    public record TicketReservedEvent(Guid OrderId, DateTime ReserveAt);
}
