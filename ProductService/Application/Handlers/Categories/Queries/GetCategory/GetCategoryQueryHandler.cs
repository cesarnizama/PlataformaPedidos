

using Application.Dtos;
using Application.Interfaces;
using MediatR;


namespace Application.Handlers.Categories.Queries.GetCategory
{
    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, CategoryDto?>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryDto?> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {

            var @categoria = await _categoryRepository.GetByIdAsync(request.Id);
            if (@categoria is null) return null;
            return new CategoryDto
            {
                NomCategoria = categoria.NomCategoria,
                DescCategoria = categoria.DescCategoria,
                UsuReg = categoria.UsuarioReg,
                FechaRegistro = categoria.FechaRegistro,
                //UsuarioMod=categoria.UsuarioMod,
                CategEstado = categoria.CategEstado

            };
        }
    }
}
