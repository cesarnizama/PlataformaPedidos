using Application.Dtos;

namespace Application.Interfaces
{
    public interface IProductService
    {
        public Task<ProductDto?> GetProductById(string ProductId);
    }
}
