

namespace Application.Dtos
{
    public class OrderDetailResponse
    {
        public Guid IdProducto { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}
