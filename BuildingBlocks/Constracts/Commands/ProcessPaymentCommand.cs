
namespace Constracts.Commands
{
    public record ProcessPaymentCommand(Guid OrderId, string nroDocumento, string tipoDocumento, string tipoMoneda, decimal totalPago, string proveedor);
}
