

using Application.Dtos;
using MediatR;

namespace Application.Handlers.Categories.Queries.GetCategory
{
    public class GetCategoryQuery(Guid id) : IRequest<CategoryDto?>
    {
        public Guid Id { get; } = id;
    }
}
