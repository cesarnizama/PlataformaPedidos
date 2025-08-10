

namespace Application.Interfaces
{
    public interface ICategoryRepository
    {
        Task<Guid> CreateAsync(Categoria categoria);
        //Task UpdateAsync(Categoria categoria);
        Task<Categoria?> GetByIdAsync(Guid IdCategoria);
        //Task<List<Categoria>> GetAllAsync();
    }
}
