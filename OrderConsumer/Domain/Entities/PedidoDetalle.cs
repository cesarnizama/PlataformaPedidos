
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain.Entities
{
    public class PedidoDetalle
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid IdDetail { get; set; } = Guid.NewGuid();


        [BsonRepresentation(MongoDB.Bson.BsonType.String)]
        public Guid IdProducto { get; set; }
        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        //public string EstPedido { get; set; }
        //public string UsuRegistro { get; set; }
        //public string? UsuModificacion { get; set; } = null!;
        //public DateTime Fecharegistro { get; set; }
        //public DateTime? FechaModificacion { get; set; } = null!;




        
    }
}
