
using E = Payment.Domain.Entities;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;

namespace Payment.Application.Handlers.Payments.Commands.CreatePago;

public class CreatePagoCommandHandler : IRequestHandler<CreatePagoCommand, (int, bool)>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentProviderFactory _factory;

    public CreatePagoCommandHandler(IPaymentRepository paymentRepository, IPaymentProviderFactory factory)
    {
        this._paymentRepository = paymentRepository;
        this._factory = factory;
    }

    public async Task<(int, bool)> Handle(CreatePagoCommand request, CancellationToken cancellationToken)
    {

        
        var payment = E.Pago.Create(request.IdPedido, request.NroDocumento,
            request.TipoDocumento, request.TotalPago, request.TipoMoneda, request.UsuRegistro, request.Proveedor);

        var paymentId = await _paymentRepository.RegistrarPago(payment);

        var provider = _factory.GetProvider(request.Proveedor);

        var statusPaid = false;
        try
        {
            var externalId = await provider.ProccessPaymentAsync(request.TotalPago, request.TipoMoneda, request.UsuRegistro);

            await _paymentRepository.ActualizarPagoAsync(paymentId, "PAGADO", externalId, "OK", "UserPago", DateTime.UtcNow);

            statusPaid = true;
                
        }
        catch (Exception ex)
        {
            await _paymentRepository.ActualizarPagoAsync(paymentId, "CANCELADO", "", $"Error ... {ex.Message}", "UserPago", DateTime.UtcNow);
            //throw;
        }


        return (paymentId, statusPaid);
        
        

    }


}

