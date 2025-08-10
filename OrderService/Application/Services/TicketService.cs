

using Application.Interfaces;

namespace Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        public TicketService(ITicketRepository ticketRepository)
        {
            this._ticketRepository = ticketRepository;
        }

        public async Task<bool> ReservedAsync(string numeroPedido, int estadoCola, string userModifi)
        {
           // var isAvailable = await _ticketRepository.CheckAvailabilityAsync(eventId, tickets);
            //if (!isAvailable)
            //    return false;


            //numeroPedido
            await _ticketRepository.ReservedAsync(numeroPedido, estadoCola, userModifi);
            return true;
        }

    }
}
