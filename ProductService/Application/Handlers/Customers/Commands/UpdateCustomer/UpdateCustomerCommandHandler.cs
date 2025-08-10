

using Application.Interfaces;
using MediatR;
using E = Domain.Entities;

namespace Application.Handlers.Customers.Commands.UpdateCustomer
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, int>
    {
        private readonly ICustomerRepository _customerRepository;
        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public async Task<int> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            // Crear la entidad con los datos actualizados
            var cliente = E.Cliente.Update(
                request.IdCliente,
                request.TipoDocumento,
                request.NomCliente, request.nroDocumento,
                request.UsuarioMod
            );

            // Actualiza y devuelve cuántas filas fueron afectadas
            return await _customerRepository.UpdateAsync(cliente);
        }
    }
}
