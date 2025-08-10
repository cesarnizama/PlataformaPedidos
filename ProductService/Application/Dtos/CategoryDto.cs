

namespace Application.Dtos
{
    public class CategoryDto
    {
        public string NomCategoria { get; init; }
        public string DescCategoria { get; init; }
        public DateTime FechaRegistro { get; set; }
        public string UsuReg { get; init; }

        public string CategEstado { get; init; }

    }
}
