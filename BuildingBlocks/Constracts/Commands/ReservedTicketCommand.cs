

namespace Constracts.Commands
{
    public record ReservedTicketCommand(Guid OrderId, string NroPedido, List<OrderDetailDto> Orders, int Quantity);
}
