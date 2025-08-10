using System.Net.Sockets;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain.Entities
{
    public class Pedido
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NumeroPedido { get; set; } = null!;
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NomCliente { get; set; }
        public string EstPedido { get; set; }
        public string UsuRegistro { get; set; }
        public string? UsuModificacion { get; set; } = null!;
        public DateTime Fecharegistro { get; set; }
        public DateTime? FechaModificacion { get; set; } = null!;

        public List<PedidoDetalle> Pedidos { get; set; } = new();

        public int EstadoCola { get; set; }

        public static Pedido Create(string numeroPedido,string nroDocumento,
            string tipoDocumento,string nomCliente,
            string estPedido,string userReg,List<PedidoDetalle> pedidos,int estadoCola)
        {
            //Todo: Regla de negocio
            if (string.IsNullOrEmpty(nomCliente))
            {
                throw new ArgumentException("El cliente es obligatorioa");
            }
            return new Pedido
            {
                NumeroPedido = numeroPedido,
                NroDocumento = nroDocumento,
                TipoDocumento = tipoDocumento,
                NomCliente = nomCliente,
                EstPedido = estPedido,
                UsuRegistro = userReg,
                Fecharegistro = DateTime.UtcNow,
                UsuModificacion = null,
                FechaModificacion = null,
                Pedidos = pedidos,
                EstadoCola = estadoCola
            };
        }

    }
}
