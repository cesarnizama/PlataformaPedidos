using Application.Interfaces;
using MediatR;

namespace Application.Handlers.Products.Commands.CreateProducts
{
    public class CreateProductCommand: IRequest<ProductResponse>
    {
        public string NombreProducto { get; set; } = default!;
        public string? DescripcionProducto { get; set; } = default!;
        public string MarcaProducto { get; set; } = default!;
        public string UsuarioReg { get; set; } = default!;
        public decimal Precio { get; set; } = default!;
        public int Stock { get; set; } = default!;

        public Guid IdCategoria { get; set; }


    }
}
