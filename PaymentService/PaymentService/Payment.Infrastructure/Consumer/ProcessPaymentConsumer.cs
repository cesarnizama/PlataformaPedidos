

using Constracts.Commands;
using Constracts.Events;

using MassTransit;
using MediatR;
using Payment.Application.Handlers.Payments.Commands.CreatePago;
using Payment.Application.Handlers.Payments.Commands.CreatePayment;

namespace Payment.Infrastructure.Consumer
{
    public class ProcessPaymentConsumer : IConsumer<ProcessPaymentCommand>
    {
        private readonly ISender _sender;

        public ProcessPaymentConsumer(ISender sender)
        {
            this._sender = sender;
        }
        public async Task Consume(ConsumeContext<ProcessPaymentCommand> context)
        {
            var message = context.Message;


            var result = await _sender.Send(new CreatePagoCommand(
                message.OrderId,
                message.nroDocumento,
                message.tipoDocumento, message.totalPago, message.tipoMoneda, "user", message.proveedor));
            

            var paymentSuccess = result.Item2;

            if (paymentSuccess)
            {
                await context.Publish(new PaymentProccessEvent(context.Message.OrderId));
            }
            else
            {
                await context.Publish(new PaymentFailedEvent(context.Message.OrderId, "Error al procesar el pago"));
            }
        }
    }
}
