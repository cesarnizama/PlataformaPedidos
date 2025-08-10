using Application.Interfaces;
using Infrastructure.Consumers;
using Infrastructure.Messaging;
using Infrastructure.Repositories;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoDbSettings>(configuration.GetSection("MongoDB"));

            services.AddSingleton<MongoDbContext>();
            services.AddScoped<IOrderRepository, OrderRepository>();


            //services.AddScoped<IEventInventoryRepository, EventInventoryRepository>();
            services.AddSingleton<OrderPublishedRabbitMqConsumer>();


            services.AddMassTransit(x =>
            {
                x.AddConsumer<OrderPublisherConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(configuration["RabbitMQ:Host"], "/", h =>
                    {
                        h.Username(configuration["RabbitMQ:Username"]!);
                        h.Password(configuration["RabbitMQ:Password"]!);
                    });

                    // Vinculo el exchange con el consumer
                    cfg.ReceiveEndpoint("pedido.creado.queue", x =>
                    {
                        // Desactiva el automatica basado en convenciones
                        x.ConfigureConsumeTopology = false;

                        x.Bind("pedido.creado.fanout", x => x.ExchangeType = ExchangeType.Fanout);
                        x.ConfigureConsumer<OrderPublisherConsumer>(context);
                    });

                    //// Vinculo el exchange con el consumer
                    //cfg.ReceiveEndpoint("suscribe1.event", x =>
                    //{
                    //    // Desactiva el automatica basado en convenciones
                    //    x.ConfigureConsumeTopology = false;

                    //    x.Bind("events.published.fanout", x => x.ExchangeType = ExchangeType.Fanout);
                    //    x.ConfigureConsumer<EventPublisherConsumer>(context);
                    //});
                });

            });



            return services;
        }


       

    }
}
