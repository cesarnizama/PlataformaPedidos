using MediatR;

namespace Payment.Application.Handlers.Payments.Commands.CreatePago;



public record CreatePagoCommand(Guid IdPedido, string NroDocumento, string TipoDocumento, decimal TotalPago,string TipoMoneda,string UsuRegistro,string Proveedor) : IRequest<(int, bool)>;




