using Application.Dtos;

using E = Domain.Entities;
namespace Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<int> CreateAsync(E.Cliente customer);
        Task<CustomerResponse?> GetByDocumentoAsync(string nroDocumento, string tipoDoc);
        Task<int> UpdateAsync(E.Cliente cliente);
    }
}
