

using MediatR;

namespace Application.Handlers.Customers.Queries.GetByDocumento
{
    public class GetCustomerByDoc(string nroDocumento,string tipoDocumento) : IRequest<CustomerResponse>
    {
        public string NroDocumento { get; } = nroDocumento;
        public string TipoDocumento { get; } = tipoDocumento;
    }
}
