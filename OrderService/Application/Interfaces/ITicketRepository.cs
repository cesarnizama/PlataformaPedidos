
namespace Application.Interfaces
{
    public interface ITicketRepository
    {
        Task ReservedAsync(string numeroPedido, int estadoCola, string userModifi);
    }
}
