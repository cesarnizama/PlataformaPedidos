
namespace Application.Dtos
{
    public class OrderUpdateRequest
    {
        public Guid IdPedido { get; set; }
        public string EstadoPedido { get; set; }
        public string UsuarioReg { get; set; }


    }
}
