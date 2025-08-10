using MediatR;
using Payment.Application.Dtos;
using Payment.Application.Handlers.Payments.Queries.GetByEventIdPayment;
using Payment.Application.Interfaces;

namespace Payment.Application.Handlers.Payments.Queries.GetByPaymentEventId
{
    public class GetPaymentByEventIdHandler : IRequestHandler<GetPaymentByEventId, PaymentResponse>
    {
        private readonly IPaymentRepository _paymentRepository;

        public GetPaymentByEventIdHandler(IPaymentRepository paymentRepository)
        {
            this._paymentRepository = paymentRepository;
        }

        public async Task<PaymentResponse> Handle(GetPaymentByEventId request, CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetByEventIdAsync(request.EventId);
            if (payment is null) return null;

            return new PaymentResponse
            {
                PaymentId = payment.PaymentId,
                EventId = payment.EventId,
                Amount = payment.Amount,
                CreatedDate = payment.CreatedDate,
                UserId = payment.UserId,
            };
        }
    }
}
