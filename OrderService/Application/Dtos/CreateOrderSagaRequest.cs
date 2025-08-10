

namespace Application.Dtos
{
    public class CreateOrderSagaRequest
    {
        public string NumeroPedido { get; set; }
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NomCliente { get; set; }
        public string UserRegistro { get; set; }

        public List<CreateItemOrder> Orders { get; set; } = new();
    }
}
