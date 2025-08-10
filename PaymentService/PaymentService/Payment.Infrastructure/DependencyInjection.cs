
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Infrastructure.Consumer;
using Payment.Infrastructure.Factory;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Providers;

namespace Payment.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddDbContext<PaymentDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddPostgres(configuration);

        services.AddScoped<IPaymentProviderFactory, PaymentProviderFactory>();

        services.AddScoped<MockPaypalProvider>();

        services.AddScoped<MockSafetypayProvider>();

        services.AddMassTransit(x =>
        {


            x.AddConsumers(typeof(ProcessPaymentConsumer).Assembly);



            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"], "/", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"]!);
                    h.Password(configuration["RabbitMQ:Password"]!);
                });

                // Escuchar los eventos
                cfg.ConfigureEndpoints(context);



                cfg.ReceiveEndpoint("pago.saga.service.queue", x =>
                {
                    x.ConfigureConsumer<ProcessPaymentConsumer>(context);
                });
            });

        });




        return services;
    }

}
