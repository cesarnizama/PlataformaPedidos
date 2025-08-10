using Application.Events;

namespace Application.Interfaces
{
    public interface IEventInventoryService
    {
        Task<bool> UpdateEstAsync(OrderPublishedNotification orderPublished);
    }
}
