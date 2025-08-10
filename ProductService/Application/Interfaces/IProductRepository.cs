
namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Guid> CreateAsync(Producto producto);
        Task<Producto?> GetByIdAsync(Guid productId);
        Task SaveChangeAsyncs();
        
    }
}
