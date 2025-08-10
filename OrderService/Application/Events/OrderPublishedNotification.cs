using Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.Events
{
    public class OrderPublishedNotification : INotification//(mediatr)
    {
        public Guid OrderId { get; set; }
        public string NumeroPedido { get; set; }
        public string NroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NomCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public List<ItemDetailPublishedDto> Details { get; set; } = new();
    }
}
