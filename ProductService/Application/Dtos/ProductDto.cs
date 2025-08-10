
namespace Application.Dtos
{
    public class ProductDto
    {
        public string NombreProducto { get; init; }
        public string DescripcionProducto { get; init; }
        public string MarcaProducto { get; init; }
        public decimal Precio { get; init; }
        public int Stock { get; init; }
        public string ProductEstado { get; init; }
        public string UsuReg { get; init; }

        public Guid IdCategoria { get; set; }

    }
}
