using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Application.Interfaces;
using Infrastructure.Repositories;

namespace Payment.Infrastructure.Persistence
{
    public static class ConnectionFactory
    {
        public static void AddSqlServer(this IServiceCollection services, IConfiguration configuration)
        {
            // Usa la cadena de conexión para SQL Server
            var connectionString = configuration.GetConnectionString("EventConnectionString")!;

            // Registrar el repositorio usando Dapper
            services.AddSingleton<ICustomerRepository>(
                new CustomerRepositoryDapper(connectionString)
            );
        }
    }
}
