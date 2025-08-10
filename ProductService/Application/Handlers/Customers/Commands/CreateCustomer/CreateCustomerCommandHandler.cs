
using E = Domain.Entities;
using Application.Interfaces;
using MediatR;

namespace Application.Handlers.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, (int, string)>
    {
        private readonly ICustomerRepository _customerRepository;

        public CreateCustomerCommandHandler(ICustomerRepository clienteRepository)
        {
            this._customerRepository = clienteRepository;            
        }

        public async Task<(int, string)> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var payment = E.Cliente.Create(request.TipoDocumento, request.NomCliente, request.Nro_Documento, request.UsuarioReg);

                var customerId = await _customerRepository.CreateAsync(payment);

                return (customerId, request.Nro_Documento);
            }
            catch (Exception ex)
            {
                throw;
            }

        }


    }
}
