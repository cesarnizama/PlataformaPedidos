using MediatR;

namespace Payment.Application.Handlers.Payments.Commands.CreatePayment;

public record CreatePaymentCommand(string Provider, string Currency, decimal Amount, Guid EventId,  string UserId) : IRequest<(int, Guid)>;






