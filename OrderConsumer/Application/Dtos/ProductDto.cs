

namespace Application.Dtos
{
    public class ProductDto
    {
        public Guid IdProducto { get; set; }
        public string NombreProducto { get; init; }
        public string DescripcionProducto { get; init; }
        public string MarcaProducto { get; init; }
        public decimal Precio { get; init; }
        public int Stock { get; init; }
        public string ProductEstado { get; init; }
    }
}
