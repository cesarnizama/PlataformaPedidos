using Constracts.Commands;
using Constracts.Events;
using MassTransit;

namespace Order.Saga
{
    public  class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        public State TicketReserved { get; private set; }
        public State PaymentProcessed { get; private set; }
        public State PaymentFailed { get; private set; }
        public State OrderCompleted { get; private set; }
        public State OrderCancelled { get; private set; }

        public Event<CreateOrderCommand> CreateOrder { get; private set; }
        public Event<TicketReservedEvent> TicketReservedEvent { get; private set; }
        public Event<PaymentProccessEvent> PaymentProccessEvent { get; private set; }

        public Event<PaymentFailedEvent> PaymentFailetEvent { get; private set; }
        public Event<OrderCompletedEvent> OrderCompletedEvent { get; private set; }
        public Event<OrderCancelledEvent> OrderCancelledEvent { get; private set; }

        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            Event(() => CreateOrder, x => x.CorrelateById(ctx => ctx.Message.OrderId));
            Event(() => TicketReservedEvent, x => x.CorrelateById(ctx => ctx.Message.OrderId));
            Event(() => PaymentProccessEvent, x => x.CorrelateById(ctx => ctx.Message.OrderId));
            Event(() => PaymentFailetEvent, x => x.CorrelateById(ctx => ctx.Message.OrderId));
            Event(() => PaymentProccessEvent, x => x.CorrelateById(ctx => ctx.Message.OrderId));
            Event(() => OrderCompletedEvent, x => x.CorrelateById(ctx => ctx.Message.OrderId));
            Event(() => OrderCancelledEvent, x => x.CorrelateById(ctx => ctx.Message.OrderId));

            Initially(
                When(CreateOrder)
                .Then(ctx =>
                {
                    Console.WriteLine($"Saga inicializada {ctx.Message.ToString()}");
                    ctx.Saga.NroDocumento = ctx.Message.NroDocumento;
                    ctx.Saga.NumeroPedido = ctx.Message.NumeroPedido;
                    ctx.Saga.TipoDocumento = ctx.Message.TipoDocumento;
                    ctx.Saga.NomCliente = ctx.Message.NomCliente;                    
                    ctx.Saga.Total = ctx.Message.Tickets.Sum(s => s.Precio);
                    ctx.Saga.CreatedDate = DateTime.UtcNow;
                    ctx.Saga.Orders = ctx.Message.Tickets;
                })
                .Send(new Uri("queue:pedido.saga.service.queue"), ctx =>
                    new ReservedTicketCommand(
                        ctx.Saga.CorrelationId,
                        ctx.Saga.NumeroPedido,                         
                        ctx.Saga.Orders,
                        ctx.Saga.Orders.Count
                    )
                )
                 .TransitionTo(TicketReserved)
            );

            During(TicketReserved,
               When(TicketReservedEvent)
               //Procesar el pago
               .Send(new Uri("queue:pago.saga.service.queue"), ctx =>
               new ProcessPaymentCommand(
                   ctx.Saga.CorrelationId,
                   ctx.Saga.NroDocumento,
                   ctx.Saga.TipoDocumento,
                   "Soles",
                   ctx.Saga.Total,
                   "Safetypay"
               ))
               .TransitionTo(PaymentProcessed)
           );

            During(PaymentProcessed,
                //Confirmar la orden
                When(PaymentProccessEvent)
                    .Send(new Uri("queue:pedido.saga.completado.service.queue"), ctx =>
                    new CompletedOrderCommand(
                        ctx.Saga.CorrelationId,
                        "SYSTEM"
                    ))
                .TransitionTo(OrderCompleted),
                //Cancelar la orden
                When(PaymentFailetEvent)
                .Send(new Uri("queue:pedido.saga.cancelado.service.queue"), ctx =>
                    new CancelledOrderComand(
                        ctx.Saga.CorrelationId,
                        "Error en el pago", "SYSTEM"
                    ))
                .TransitionTo(OrderCancelled)
            );

            During(OrderCompleted,
                   When(OrderCompletedEvent)
                   .Then(ctx =>
                   {
                       Console.WriteLine($"Order Finalizada");
                       TestCompletedOrderSaga(ctx.Saga.CorrelationId);
                   })
                   .Finalize()
               );

            During(OrderCancelled,
                   When(OrderCancelledEvent)
                   .Then(ctx =>
                   {
                       Console.WriteLine($"Order Cancelada");
                       TestCancelOrderSaga(ctx.Saga.CorrelationId);
                   })
                   .Finalize()
               );

            SetCompletedWhenFinalized();

        }
        private void TestCompletedOrderSaga(Guid orderId)
        {
            Console.WriteLine($"Saga Completada {orderId}");
        }
        private void TestCancelOrderSaga(Guid orderId)
        {
            Console.WriteLine($"Saga cancelada {orderId}");
        }
    }
}
