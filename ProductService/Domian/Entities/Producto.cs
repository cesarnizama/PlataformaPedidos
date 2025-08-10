using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Domain.Entities
{
    public class Producto
    {
        public Guid IdProducto { get; private set; } = Guid.NewGuid();
        public string NombreProducto { get; private set; } = default!;
        public string DescripcionProducto { get; private set; } = default!;
        public string MarcaProducto { get; private set; } = default!;
        public decimal Precio { get; private set; } = default!;
        public int Stock { get; private set; } = default!;
        public string ProductEstado { get; private set; } = default!;
        public string UsuarioReg { get; private set; } = default!;
        public string UsuarioMod { get; private set; } = default!;
        public DateTime FechaRegistro { get; private set; } = default!;
        public DateTime FechaModificacion { get; private set; } = default!;
        public Guid IdCategoria { get; private set; } = default!;



        
        public static Producto Create(string nombreProducto, string? descripcionProducto, 
                                    string marcaProducto,decimal precio,int stock,string estado,
                                    string userReg,DateTime fechaReg,string userMod,DateTime fechaMod,Guid codCategoria)
        {
            if (string.IsNullOrEmpty(nombreProducto)) { throw new ArgumentException("El nombre del producto es obligatorio.", nameof(nombreProducto)); }
            if (string.IsNullOrEmpty(descripcionProducto)) { throw new ArgumentException("La descripcion del producto es obligatorio.", nameof(nombreProducto)); }
            if (precio <=0) { throw new ArgumentException("El precio del producto debe ser mayor cero.", nameof(nombreProducto)); }
            if (stock <= 0) { throw new ArgumentException("El Stock del producto debe ser mayor cero.", nameof(nombreProducto)); }


            return new Producto {
                NombreProducto = nombreProducto,
                DescripcionProducto = descripcionProducto,
                MarcaProducto = marcaProducto,
                Precio = precio,
                Stock = stock,
                ProductEstado= estado,
                UsuarioReg=userReg,
                FechaRegistro=fechaReg,
                UsuarioMod=userMod,
                FechaModificacion=fechaMod,
                IdCategoria=codCategoria
            };
        }
        public Producto()
        {

        }


    }
}
