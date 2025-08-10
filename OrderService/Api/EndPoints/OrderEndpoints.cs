using Application.Dtos;
using Domain.Entities;
using Application.Exceptions;
using Application.Interfaces;
using Polly.CircuitBreaker;

using Microsoft.AspNetCore.Mvc.Diagnostics;
using MassTransit;
using Constracts.Commands;

namespace Api.EndPoints
{
    public static class OrderEndpoints
    {
        public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("api/orders")
                .WithTags("Orders");

            group.MapPost("/", async (CreateOrderRequest request, IOrderService service) =>
            {
                try
                {
                    var Pedidos = request.Orders.Select(t => new PedidoDetalle
                    {
                        IdProducto = t.IdProducto,
                        Precio = t.Precio,
                        Cantidad = t.Cantidad
                    }).ToList();

                    // TODO: Validar el estado de la evento y asientos disponibles
                    // Invocar de eventos


                    var orderId = await service.CreateAsync(request.NumeroPedido, request.NroDocumento,
                        request.TipoDocumento, request.NomCliente, request.UserRegistro, Pedidos);

                    return Results.Ok(orderId);
                    
                }
                catch (Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
               .WithName("CreateOrder")
               .Produces<Guid>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status500InternalServerError);


            group.MapPost("/saga", async (CreateOrderSagaRequest request,
                IOrderService service,
                IPublishEndpoint publish) =>
            {
                try
                {
                    /*Crear Pedido_Ini*/
                    var Pedidos = request.Orders.Select(t => new PedidoDetalle
                    {
                        IdProducto = t.IdProducto,
                        Precio = t.Precio,
                        Cantidad = t.Cantidad
                    }).ToList();
                    var orderId = await service.CreateAsync(request.NumeroPedido, request.NroDocumento,
                        request.TipoDocumento, request.NomCliente, request.UserRegistro, Pedidos);
                    /*Crear Pedido_Fin*/


                    var command = new CreateOrderCommand(
                        orderId,
                        request.NumeroPedido,
                        request.Orders.Select(t => new Constracts.Commands.OrderDetailDto(t.IdProducto, t.Precio)).ToList(),
                        request.NroDocumento,
                        request.TipoDocumento,
                        request.NomCliente
                    );

                    await publish.Publish(command);
                    return Results.Ok(orderId);




                    //var orderId = Guid.NewGuid();

                    //var command = new CreateOrderCommand(
                    //    orderId,
                    //    request.NumeroPedido,
                    //    request.Orders.Select(t => new Constracts.Commands.OrderDetailDto(t.IdProducto, t.Precio)).ToList(),
                    //    request.NroDocumento,
                    //    request.TipoDocumento,
                    //    request.NomCliente
                    //);

                    //await publish.Publish(command);
                    //return Results.Ok(orderId);


                }
                catch (Exception)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
              .WithName("CreateOrderSaga")
              .Produces<Guid>(StatusCodes.Status201Created)
              .Produces(StatusCodes.Status500InternalServerError);


            group.MapGet("/{pedidoId}", async (Guid pedidoId, IOrderService oderService) =>
            {

                try
                {
                    var eventInfo = await oderService.GetByIdAsync(pedidoId);

                    if (eventInfo is null)
                    {
                        return Results.NotFound();
                    }
                    return Results.Ok(eventInfo);

                }              
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
            .WithName("GetOrders")
                    .Produces<OrderResponse>(StatusCodes.Status200OK)
                    .Produces(StatusCodes.Status400BadRequest)
                    .Produces(StatusCodes.Status500InternalServerError)
                    .Produces(StatusCodes.Status503ServiceUnavailable);



            group.MapGet("/test-event/{productId}", async (string producttId, IProductService eventService) =>
            {

                try
                {
                    var eventInfo = await eventService.GetProductById(producttId);

                    if (eventInfo is null)
                    {
                        return Results.NotFound();
                    }
                    return Results.Ok(eventInfo);

                }
                catch (BrokenCircuitException)
                {
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }
                catch (NotFoundException)
                {
                    return Results.NotFound();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
            .WithName("ProductDto")
                    .Produces<ProductDto>(StatusCodes.Status200OK)
                    .Produces(StatusCodes.Status400BadRequest)
                    .Produces(StatusCodes.Status500InternalServerError)
                    .Produces(StatusCodes.Status503ServiceUnavailable);


            return app;
        }
    }
}
