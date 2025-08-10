
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories
{
    public class EFProductRepository: IProductRepository
    {
        private readonly CategoryDbContext _eventDbContext;
        public EFProductRepository(CategoryDbContext eventDbContext)
        {
            _eventDbContext = eventDbContext;
        }
        public async Task<Guid> CreateAsync(Producto producto)
        {
            _eventDbContext.tbl_producto.Add(producto);
            
            return producto.IdProducto;
        }
        public async Task<Producto?> GetByIdAsync(Guid productId)
        {
            return await _eventDbContext.tbl_producto.FirstOrDefaultAsync(e => e.IdProducto == productId);
        }

        public async Task SaveChangeAsyncs()
        {
            await _eventDbContext.SaveChangesAsync();
        }
    }
}
