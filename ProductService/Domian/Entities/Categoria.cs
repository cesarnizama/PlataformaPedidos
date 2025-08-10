using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Entities
{
    public class Categoria : BaseAuditableEntity
    {
        public string NomCategoria { get; set; } = default!;
        public string DescCategoria { get; set; } = default!;
        public string CategEstado { get; set; } = default!; // "1" = Activo, "0" = Inactivo

        //public List<Categoria> ListCategories { get; set; } = new();

        public Categoria(string nomCategoria, string descCategoria,string categEstado)
        {           
            NomCategoria = nomCategoria;
            DescCategoria = descCategoria;
            CategEstado = categEstado;
        }
        public Categoria()
        {
            //if (string.IsNullOrWhiteSpace(NomCategoria))
            //    throw new ArgumentException("El nombre de la categoría es obligatorio", nameof(NomCategoria));

            //if (string.IsNullOrWhiteSpace(DescCategoria))
            //    throw new ArgumentException("La descripción de la categoría es obligatoria", nameof(DescCategoria));

            //if (string.IsNullOrWhiteSpace(CategEstado) || (CategEstado != "0" && CategEstado != "1"))
            //    throw new ArgumentException("El estado de la categoría debe ser '1' (Activo) o '0' (Inactivo)", nameof(CategEstado));
        }

    }
}
