
using Application.Dtos;
using MediatR;

namespace Application.Handlers.Products.Queries.GetProduct
{
    public class GetProductQuery(Guid productId) : IRequest<ProductResponse?>
    {
        public Guid IdProducto { get; } = productId;
    }
}
