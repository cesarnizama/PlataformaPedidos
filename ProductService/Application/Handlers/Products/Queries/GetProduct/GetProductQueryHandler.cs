
using Application.Dtos;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Handlers.Products.Queries.GetProduct
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductResponse?>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public GetProductQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
        public async Task<ProductResponse?> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var @event = await _productRepository.GetByIdAsync(request.IdProducto);
            if (@event is null) return null;

            return _mapper.Map<ProductResponse>(@event);

        }
    }
}