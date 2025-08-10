using Application.Dtos;
using Application.Interfaces;
using MediatR;
using AutoMapper;
using Application.Exceptions;

namespace Application.Handlers.Products.Commands.CreateProducts
{
    public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, ProductResponse>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        private readonly ICategoryRepository _categoryRepository;



        public CreateProductCommandHandler(IProductRepository productRepository, IMapper mapper,ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _categoryRepository = categoryRepository;

           
        }

        public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {         


            var productEntity = Producto.Create
                (
                 request.NombreProducto,
                 request.DescripcionProducto,
                 request.MarcaProducto,
                 request.Precio,
                 request.Stock,"1",
                 request.UsuarioReg, DateTime.UtcNow,request.UsuarioReg, DateTime.UtcNow,request.IdCategoria
                );


            var categoryEntity = await _categoryRepository.GetByIdAsync(request.IdCategoria);
            if (categoryEntity == null)
            {
                throw new NotFoundException($"La categoria con Id {request.IdCategoria} no ha sido encontrado ");
            }




            await _productRepository.CreateAsync(productEntity);
            await _productRepository.SaveChangeAsyncs();

            
            return _mapper.Map<ProductResponse>(productEntity);
        }
    }
}
