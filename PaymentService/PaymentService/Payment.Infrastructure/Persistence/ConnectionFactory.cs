
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Infrastructure.Respositories;

namespace Payment.Infrastructure.Persistence
{
    public static class ConnectionFactory
    {

        public static void AddPostgres(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")!;
            services.AddSingleton<IPaymentRepository>(new PaymentRepositoryDapper(connectionString));
        }
    }
}
