

using Payment.Domain.Enums;

namespace Payment.Domain.Entities
{
    public class Pago
    {
        public int IdPago { get; set; }
        public Guid IdPedido { get; set; }
        public string NroDocumento { get; set; } = null!;
        public string TipoDocumento { get; set; } = null!;
        public decimal TotalPago { get; set; }
        public string TipoMoneda { get; set; } = null!;
        public string ProveedorPago { get; set; } = null!;
        public string IdPagoExterno { get; set; } = "0";
        public string EstadoPagoExt { get; set; } = null!;
        public string UsuRegistro { get; set; } = null!;
        public string DescripPagoExt { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public DateTime FechaModificacion { get; set; } = DateTime.UtcNow;
        public string UsuModificacion { get; set; } = null!;

        private Pago()
        {

        }

        public static Pago Create(Guid idPedido, string nroDocumento, string tipoDocumento,
            decimal totalPago,string tipoMoneda,string usuRegistro,string proveedor)
        {
            // Validaciones - Reglas de negocio



            return new Pago
            {
                IdPedido = idPedido,
                NroDocumento = nroDocumento,
                TipoDocumento = tipoDocumento,
                TotalPago = totalPago,
                TipoMoneda = tipoMoneda,
                UsuRegistro = usuRegistro,
                FechaRegistro = DateTime.UtcNow,
                EstadoPagoExt = "PENDIENTE",
                ProveedorPago= proveedor
            };
        }

    }
}
