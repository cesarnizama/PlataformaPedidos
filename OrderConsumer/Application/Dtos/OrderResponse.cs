

namespace Application.Dtos
{
    public class OrderResponse
    {
        public Guid IdPedido { get; set; }
        public string NumeroPedido { get; set; }
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NomCliente { get; set; }
        public string EstPedido { get; set; }
        public DateTime Fecharegistro { get; set; }

        public List<OrderDetailResponse> Details { get; set; } = new();


    }
}
