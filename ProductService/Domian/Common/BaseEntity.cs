using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid IdCategoria { get; set; } = Guid.NewGuid();
        //public bool Deleted { get; set; } = false;
    }
}
