

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            

            services.AddDbContext<CategoryDbContext>(option => option.UseSqlServer(configuration.GetConnectionString("EventConnectionString")));

            // Registrar repositorio Dapper para SQL Server
            var sqlConnection = configuration.GetConnectionString("EventConnectionString")!;
            services.AddSingleton<ICustomerRepository>(new CustomerRepositoryDapper(sqlConnection));


            services.AddScoped<ICategoryRepository, EFCategoryRepository>();
            services.AddScoped<IProductRepository, EFProductRepository>();

            


            return services;
        }
    }
}
