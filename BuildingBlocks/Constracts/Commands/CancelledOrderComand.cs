

namespace Constracts.Commands
{
    public record CancelledOrderComand(Guid OrderId, string Error, string User)
    {

    }
}
