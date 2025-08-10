using Application.Interfaces;
using Infrastructure.Consumer;
using Infrastructure.Messaging;
using Infrastructure.Repositories;
using Infrastructure.Servicios;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Saga;

//using Microsoft.Extensions.Diagnostics.HealthChecks;
using Polly;
using Polly.Extensions.Http;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoDbSettings>(configuration.GetSection("MongoDB"));

            services.AddSingleton<MongoDbContext>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();

            /*Rabbit_Ini*/

            services.AddSingleton<IMessageBus, RabbitMqMessageBus>();
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblyContaining<OrderPublishedHandler>();
            });

            services.AddHttpClient<IProductService, ProductService>(
                client => client.BaseAddress = new Uri(configuration["Services:EventServiceUrl"])
            );
            /*Rabbit_Fin*/


            // Configuracion de RabbitMQ con Masstransit
            services.AddMassTransit(x =>
            {
                x.AddConsumer<ReserveTicketConsumer>(); // ← REGISTRO NECESARIO
                x.AddConsumer<CompletedOrderConsumer>(); // ← REGISTRO NECESARIO
                x.AddConsumer<CancelledOrderConsumer>(); // ← REGISTRO NECESARIO

                // Configuracion de Saga
                x.AddSagaStateMachine<OrderStateMachine, OrderState>()
                    .InMemoryRepository();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(configuration["RabbitMQ:Host"], "/", h =>
                    {
                        h.Username(configuration["RabbitMQ:Username"]!);
                        h.Password(configuration["RabbitMQ:Password"]!);
                    });

                    // Escuchar los eventos
                    cfg.ConfigureEndpoints(context);


                    cfg.ReceiveEndpoint("pedido.saga.service.queue", x =>
                    {
                        x.ConfigureConsumer<ReserveTicketConsumer>(context);
                    });

                    cfg.ReceiveEndpoint("pedido.saga.completado.service.queue", x =>
                    {
                        x.ConfigureConsumer<CompletedOrderConsumer>(context);
                    });

                    cfg.ReceiveEndpoint("pedido.saga.cancelado.service.queue", x =>
                    {
                        x.ConfigureConsumer<CancelledOrderConsumer>(context);
                    });

                });
            });




            var retryPolicy = GetRetryPolicy();
            var circuitBreakerPolicy = GetCircuitBreakerPolicy();
            services.AddHttpClient<IProductService, ProductService>(
                client => client.BaseAddress = new Uri(configuration["Services:EventServiceUrl"])
            )
                .AddPolicyHandler(retryPolicy)
                .AddPolicyHandler(circuitBreakerPolicy);
            //.AddPolicyHandler(Policy.TimeoutAsync<HttpResponseMessage>(3));


            //// HealthChecks generales
            //services.AddHealthChecks()
            //    .AddCheck("self", () => HealthCheckResult.Healthy())
            //    //.AddSystemMemoryHealthCheck()
            //    .AddUrlGroup(new Uri($"{configuration["Services:EventServiceUrl"]}/health"), "EventService-Api");

            //services.AddHealthChecksUI(options =>
            //{
            //    options.SetEvaluationTimeInSeconds(20);
            //    options.MaximumHistoryEntriesPerEndpoint(60);
            //    options.AddHealthCheckEndpoint("TicketService API", "http://localhost:5187/health");
            //})
            //   .AddInMemoryStorage();




            return services;
        }


        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
                .WaitAndRetryAsync(3, retryAttemp => TimeSpan.FromSeconds(Math.Pow(2, retryAttemp)),
                    onRetry: (outcome, timespan, retryAttemp, context) =>
                    {
                        Console.WriteLine($"Retry {retryAttemp} after {timespan.TotalSeconds} seconds due to {outcome.Exception?.Message}");
                    });
        }

        private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(3, TimeSpan.FromSeconds(60));
        }

    }
}
