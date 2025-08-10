
using E = Payment.Domain.Entities;
using MediatR;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;

namespace Payment.Application.Handlers.Payments.Commands.CreatePayment;

public class CreatePagoCommandHandler : IRequestHandler<CreatePaymentCommand, (int, Guid)>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentProviderFactory _factory;

    public CreatePagoCommandHandler(IPaymentRepository paymentRepository, IPaymentProviderFactory factory)
    {
        this._paymentRepository = paymentRepository;
        this._factory = factory;
    }

    public async Task<(int, Guid)> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {

        try
        {
            var payment = E.Payment.Create(request.Provider, request.Currency, request.Amount, request.EventId, request.UserId);

            var paymentId = await _paymentRepository.CreateAsync(payment);

            var provider = _factory.GetProvider(request.Provider);


            try
            {
                var externalId = await provider.ProccessPaymentAsync(request.Amount, request.Currency, request.UserId);

                await _paymentRepository.UpdateStatusAsync(paymentId, Domain.Enums.PaymentStatus.Succeeded, externalId, "OK", request.UserId, DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                await _paymentRepository.UpdateStatusAsync(paymentId, Domain.Enums.PaymentStatus.Failed, "", $"Error ... {ex.Message}", request.UserId, DateTime.UtcNow);
                throw;
            }
            

            return (paymentId, request.EventId);
        }
        catch (Exception ex)
        {

            throw;
        }
   
    }



  

}

