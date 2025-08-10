

namespace Application.Exceptions
{
    public class NotFoundException : Exception
    {

        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string name, object key)
            : base($"No se encontro al entidad '{name}' en el indentificador {key}")
        {

        }
    }
}
