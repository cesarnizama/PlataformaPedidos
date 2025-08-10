

using Application.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Handlers.Customers.Queries.GetByDocumento
{
    public class GetCustomerByDocHandler : IRequestHandler<GetCustomerByDoc, CustomerResponse>
    {
        private readonly ICustomerRepository _clienteRepository;

        public GetCustomerByDocHandler(ICustomerRepository customerRepository)
        {
            this._clienteRepository = customerRepository;
        }

        public async Task<CustomerResponse> Handle(GetCustomerByDoc request, CancellationToken cancellationToken)
        {
            var customer = await _clienteRepository.GetByDocumentoAsync(request.NroDocumento, request.TipoDocumento);
            if (customer is null) return null;

            return new CustomerResponse
            {
                IdCliente = customer.IdCliente,
                TipoDocumento = customer.TipoDocumento,
                NomCliente = customer.NomCliente,
                NroDocumento = customer.NroDocumento,
                FechaRegistro = customer.FechaRegistro

            };
        }

    }
}
