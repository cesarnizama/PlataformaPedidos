

namespace Constracts.Commands
{
    public record CompletedOrderCommand(Guid Order, string User)
    {
    }
}
