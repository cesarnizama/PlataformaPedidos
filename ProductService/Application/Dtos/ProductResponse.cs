

namespace Application.Dtos
{
    public class ProductResponse
    {
        public Guid IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public string MarcaProducto { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string ProductEstado { get; set; }


    }
}
