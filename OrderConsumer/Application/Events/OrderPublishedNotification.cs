using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Events
{
    public class OrderPublishedNotification
    {
        public Guid OrderId { get; set; }
        public string NumeroPedido { get; set; }
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NomCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public List<ItemDetailPublished> Details { get; set; } = new();


    }

    public class ItemDetailPublished
    {
        public Guid IdProducto { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}
