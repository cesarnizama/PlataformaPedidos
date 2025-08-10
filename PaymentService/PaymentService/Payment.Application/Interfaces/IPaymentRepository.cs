using Payment.Application.Dtos;
using Payment.Domain.Enums;
using E = Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

public interface IPaymentRepository
{
    Task<int> CreateAsync(E.Payment payment);
    Task<int> RegistrarPago(E.Pago payment);

    Task ActualizarPagoAsync(int paymentId, string Estado, string externalPaymentId, string descripPago, string userIdModified, DateTime modifiedDate);
    Task UpdateStatusAsync(int paymentId, PaymentStatus status, string externalPaymentId, string extra, string userIdModified, DateTime modifiedDate);
    Task<PaymentResponse> GetByEventIdAsync(Guid eventId);
    
}

