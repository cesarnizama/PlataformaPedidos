using Application.Handlers.Products.Commands.CreateProducts;
using Application.Handlers.Products.Queries.GetProduct;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly ISender _sender;
        public ProductController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateProductCommand command)
        {
            var result = await _sender.Send(command);
            return CreatedAtAction(nameof(GetById), new { productId = result.IdProducto }, new
            {
                result.IdProducto,
                result.NombreProducto,
                result.DescripcionProducto,
                result.MarcaProducto,
                result.Precio                
            });

        }
        [HttpGet("{productId}")]
        public async Task<ActionResult> GetById(Guid productId)
        {
            var result = await _sender.Send(new GetProductQuery(productId));
            return result is null ? NotFound() : Ok(result);
        }
    }
}
