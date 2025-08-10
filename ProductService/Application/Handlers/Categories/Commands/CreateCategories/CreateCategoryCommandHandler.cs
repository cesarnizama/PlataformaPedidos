
using Application.Interfaces;
using MediatR;

namespace Application.Handlers.Categories.Commands.CreateCategories
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
    {
        private readonly ICategoryRepository _categoryRepository;

        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {

            // TODO: Cambiar con Automapper
            var categoria = new Categoria()
            {
                NomCategoria = request.NomCategoria,
                DescCategoria = request.DescCategoria,
                UsuarioReg = request.UsuarioReg,
                FechaRegistro = DateTime.UtcNow,
                UsuarioMod = request.UsuarioReg,
                CategEstado = request.CategEstado,
                FechaModificacion= DateTime.UtcNow

            };

            await _categoryRepository.CreateAsync(categoria);

            return categoria.IdCategoria;
        }


    }
}
