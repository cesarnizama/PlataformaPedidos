using Application.Dtos;
using Domain.Entities;
//using Application.Exceptions;
using Application.Interfaces;


using Microsoft.AspNetCore.Mvc.Diagnostics;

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


            group.MapPost("/orders2", async (OrderUpdateRequest request, IOrderService service) =>
            {
                try
                {


                    // TODO: Validar el estado de la evento y asientos disponibles
                    // Invocar de eventos


                    var orderId = await service.UpdateEstAsync(request.IdPedido, Convert.ToInt32(request.EstadoPedido), request.UsuarioReg);

                    return Results.Ok(orderId);

                }
                catch (Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
              .WithName("CreateOrderV2")
              .WithSummary("Crea un pedido (versión 2)")
              .Produces<Guid>(StatusCodes.Status200OK)
              .Produces(StatusCodes.Status500InternalServerError);







            group.MapGet("api/orders/{pedidoId}", async (Guid ordertId, IOrderService oderService) =>
            {

                try
                {
                    var eventInfo = await oderService.GetByIdAsync(ordertId);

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




            return app;
        }
    }
}
