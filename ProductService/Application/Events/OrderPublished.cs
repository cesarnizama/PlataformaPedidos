using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Events
{
    public class OrderPublished
    {
        public Guid OrderId { get; set; }
        public string NumeroPedido { get; set; }
        public string NroDocumento { get; set; }
    }
}
