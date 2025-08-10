

using Application.Interfaces;
using Constracts.Commands;
using Constracts.Events;
using MassTransit;

namespace Infrastructure.Consumer
{
    public class CancelledOrderConsumer : IConsumer<CancelledOrderComand>
    {
        private readonly IOrderService _orderService;
        public CancelledOrderConsumer(IOrderService orderService)
        {
            _orderService = orderService;
        }
        public async Task Consume(ConsumeContext<CancelledOrderComand> context)
        {
            await _orderService.UpdateEstPedidoAsync(context.Message.OrderId, "ANU", "UserSaga");

            await context.Publish(new OrderCancelledEvent(context.Message.OrderId));
        }
    }
}
