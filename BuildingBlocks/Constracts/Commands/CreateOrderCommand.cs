

namespace Constracts.Commands
{
    public record CreateOrderCommand(Guid OrderId, string NumeroPedido, List<OrderDetailDto> Tickets, string NroDocumento, string TipoDocumento, string NomCliente);
    public record OrderDetailDto(Guid IdProducto, decimal Precio);
}
