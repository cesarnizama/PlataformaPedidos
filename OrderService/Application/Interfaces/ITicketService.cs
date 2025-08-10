

namespace Application.Interfaces
{
    public interface ITicketService
    {
        Task<bool> ReservedAsync(string numeroPedido, int estadoCola, string userModifi);
    }
}
