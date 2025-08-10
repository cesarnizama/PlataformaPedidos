

using Application.Interfaces;
using Constracts.Commands;
using Constracts.Events;
using MassTransit;

namespace Infrastructure.Consumer
{
    public class CompletedOrderConsumer: IConsumer<CompletedOrderCommand>
    {
        private readonly IOrderService _orderService;
        public CompletedOrderConsumer(IOrderService orderService)
        {
            _orderService = orderService;
        }
        public async Task Consume(ConsumeContext<CompletedOrderCommand> context)
        {
            var orderId = await _orderService.UpdateEstPedidoAsync(context.Message.Order, "PAG", context.Message.User);

            await context.Publish(new OrderCompletedEvent(context.Message.Order));
        }
    }
}
