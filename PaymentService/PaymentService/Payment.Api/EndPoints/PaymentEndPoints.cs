using MediatR;
using Payment.Application.Handlers.Payments.Commands.CreatePayment;
using Payment.Application.Handlers.Payments.Commands.CreatePago;
using Payment.Application.Handlers.Payments.Queries.GetByEventIdPayment;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Payment.Api.EndPoints
{
    public static class PaymentEndPoints
    {
        public static IEndpointRouteBuilder MapPaymentEndPoints(this IEndpointRouteBuilder builder)
        {
            var group = builder.MapGroup("api/payments")
                    .WithTags("Payments");


            group.MapPost("/", async (CreatePaymentCommand command, IMediator mediator) =>
            {
                try
                {
                    var result = await mediator.Send(command);
                    return Results.Ok(new { paymentId = result.Item1, eventId = result.Item2 });

                }
                catch (Exception)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
           .WithName("CreatePayment")
           .Produces<Guid>(StatusCodes.Status200OK)
           .Produces(StatusCodes.Status500InternalServerError);


            group.MapPost("/Pagos", async (CreatePagoCommand command, IMediator mediator) =>
            {
                try
                {
                    var result = await mediator.Send(command);
                    return Results.Ok(new { PagoId = result.Item1, PedidoId = result.Item2 });

                }
                catch (Exception)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            })
           .WithName("CrearPagos")
           .Produces<Guid>(StatusCodes.Status200OK)
           .Produces(StatusCodes.Status500InternalServerError);




            group.MapGet("/{eventId}", async (Guid eventId, IMediator mediator) =>
            {
                return await mediator.Send(new GetPaymentByEventId(eventId));
            })
           .WithName("GetPaymentByEventId")
           .Produces<Guid>(StatusCodes.Status200OK)
           .Produces(StatusCodes.Status500InternalServerError);

            return builder;
        }
    }
}
