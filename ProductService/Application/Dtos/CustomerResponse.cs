
namespace Application.Dtos
{
    public class CustomerResponse
    {
        public int IdCliente { get;  set; } 
        public string TipoDocumento { get;  set; } 
        public string NomCliente { get;  set; } 
        public string NroDocumento { get;  set; }
        public string UsuarioReg { get;  set; } 
        public DateTime FechaRegistro { get;  set; }
    }
}
