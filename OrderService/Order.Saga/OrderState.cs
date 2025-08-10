using Constracts.Commands;
using MassTransit;

namespace Order.Saga
{
    public class OrderState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        // Estado de la saga
        public string CurrentState { get; set; } = string.Empty;

        // Datos de la orden
        public string NumeroPedido { get; set; }
        
        public List<OrderDetailDto> Orders { get; set; }
        public decimal Total { get; set; }
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NomCliente { get; set; }

        
        public DateTime CreatedDate { get; set; }
    }
}
