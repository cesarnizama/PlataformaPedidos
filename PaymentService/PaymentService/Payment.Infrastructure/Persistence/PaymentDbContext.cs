
using Microsoft.EntityFrameworkCore;
using E = Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence;

public class PaymentDbContext : DbContext
{

    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

    public DbSet<E.Payment> Payments => Set<E.Payment>();

}

