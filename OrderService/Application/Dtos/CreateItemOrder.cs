

namespace Application.Dtos
{
    public class CreateItemOrder
    {
        public Guid IdProducto { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

    }
}
