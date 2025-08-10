
using Microsoft.EntityFrameworkCore;
using E = Domain.Entities;

namespace Payment.Infrastructure.Persistence;

public class PaymentDbContext : DbContext
{

    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

    public DbSet<E.Cliente> Payments => Set<E.Cliente>();

}