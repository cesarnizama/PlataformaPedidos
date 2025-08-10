

using MediatR;
using Payment.Application.Dtos;

namespace Payment.Application.Handlers.Payments.Queries.GetByEventIdPayment
{
    public class GetPaymentByEventId(Guid eventId) : IRequest<PaymentResponse>
    {
        public Guid EventId { get; } = eventId;
    }
}
