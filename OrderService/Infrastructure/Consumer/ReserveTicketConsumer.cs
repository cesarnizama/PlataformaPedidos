using Application.Interfaces;
using Constracts.Commands;
using Constracts.Events;
using MassTransit;

namespace Infrastructure.Consumer
{
    public class ReserveTicketConsumer : IConsumer<ReservedTicketCommand>
    {
        private readonly ITicketService _ticketService;
        public ReserveTicketConsumer(ITicketService ticketService)
        {
            this._ticketService = ticketService;
        }

        public async Task Consume(ConsumeContext<ReservedTicketCommand> context)
        {
            try
            {
                //Ojo
                //var tickets = message.Tickets.Select(t => new Application.Dtos.TicketDto { Price = t.Price, ZoneId = t.ZoneId }).ToList();
                //var isReserved = await _ticketService.ReservedAsync(message.EventId, tickets);

                var message = context.Message;

                var pedidos = message.Orders.Select(t => new Application.Dtos.OrderDetailResponse { Precio = t.Precio, IdProducto = t.IdProducto }).ToList();
                

                var isReserved = await _ticketService.ReservedAsync(message.NroPedido, 5, "UserTest");


                if (!isReserved)
                {
                    // Llamar a una compensación

                    //await context.Publish(new TicketFailedEvent(message.OrderId, DateTime.UtcNow));
                }

                Console.WriteLine($"Reserva procesada Pedido {message.NroPedido}");

                await context.Publish(new TicketReservedEvent(message.OrderId, DateTime.UtcNow));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al procesar el mensaje {ex.Message}");
                throw;
            }
        }
    }
}
