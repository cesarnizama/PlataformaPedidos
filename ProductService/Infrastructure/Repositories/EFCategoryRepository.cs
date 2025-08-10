
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly CategoryDbContext _eventDbContext;
        public EFCategoryRepository(CategoryDbContext eventDbContext)
        {
            _eventDbContext = eventDbContext;
        }
        public async Task<Guid> CreateAsync(Categoria categoria)
        {
            _eventDbContext.tbl_categoria.Add(categoria);
            await _eventDbContext.SaveChangesAsync();
            return categoria.IdCategoria;
        }

        //public async Task<List<Categoria>> GetAllAsync()
        //{
        //    return await _eventDbContext.tbl_categoria.Include(e => e.ListCategories).ToListAsync();
        //}

        public async Task<Categoria?> GetByIdAsync(Guid IdCategoria)
        {
            return await _eventDbContext.tbl_categoria.FirstOrDefaultAsync(e => e.IdCategoria == IdCategoria);
        }

        //public Task UpdateAsync(Categoria categoria)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
