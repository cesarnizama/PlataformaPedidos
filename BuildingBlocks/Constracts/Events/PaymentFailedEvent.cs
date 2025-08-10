

namespace Constracts.Events
{
    public record PaymentFailedEvent(Guid OrderId, string error);
}
