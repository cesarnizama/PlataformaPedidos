

using MediatR;

namespace Application.Handlers.Categories.Commands.CreateCategories
{
    public class CreateCategoryCommand: IRequest<Guid>
    {
        public string NomCategoria { get; set; } = default!;
        public string DescCategoria { get; set; } = default!;
        public string CategEstado { get; set; } = default!;
        public string UsuarioReg { get; set; } = default!;
    }
}
