
using MediatR;

namespace Application.Handlers.Customers.Commands.UpdateCustomer
{
    public record UpdateCustomerCommand(
        int IdCliente,
        string TipoDocumento,string nroDocumento,string NomCliente,
        string UsuarioMod
    ) : IRequest<int>;
}
