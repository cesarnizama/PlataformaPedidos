using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class BaseEntity2
    {
        public Guid IdProducto { get; set; } = Guid.NewGuid();
    }
}
