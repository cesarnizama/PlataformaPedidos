using Payment.Domain.Common;
using Payment.Domain.Enums;
using System.Runtime.InteropServices;

namespace Payment.Domain.Entities;

public class Payment : BaseAuditableEntity
{

    public int PaymentId { get; set; }
    public string Provider { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid EventId { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public string? ExternalPaymentId { get; set; } 

    private Payment()
    {

    }

    public static Payment Create(string provider, string currency, decimal amount, Guid eventId, string userId)
    {
        // Validaciones - Reglas de negocio



        return new Payment
        {
            Provider = provider,
            Currency = currency,
            Amount = amount,
            UserId = userId,
            EventId = eventId,
            Status = PaymentStatus.Pending,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = userId,
            ModifiedDate = DateTime.UtcNow,
            ModifiedBy = userId
        };
    }
}
