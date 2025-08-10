

using MediatR;

namespace Application.Handlers.Customers.Commands.CreateCustomer
{
    public record CreateCustomerCommand(string TipoDocumento, string NomCliente, string Nro_Documento, string UsuarioReg) : IRequest<(int, string)>;
}
