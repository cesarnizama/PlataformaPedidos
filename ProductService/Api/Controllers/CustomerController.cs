using Application.Handlers.Customers.Commands.CreateCustomer;
using Application.Handlers.Customers.Commands.UpdateCustomer;
using Application.Handlers.Customers.Queries.GetByDocumento;
using Application.Handlers.Products.Commands.CreateProducts;
using Application.Handlers.Products.Queries.GetProduct;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : Controller
    {
        private readonly ISender _sender;
        public CustomerController(ISender sender)
        {
            _sender = sender;
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateCustomerCommand command)
        {
            var result = await _sender.Send(command);
            return Ok(new { IdCliente = result.Item1, NroDocumento = result.Item2 });
            //return CreatedAtAction(nameof(GetById), new { productId = result.IdProducto }, new
            //{
            //    result.IdProducto,
            //    result.NombreProducto,
            //    result.DescripcionProducto,
            //    result.MarcaProducto,
            //    result.Precio
            //});

        }
        [HttpGet("{tipoDoc}/{nroDocumento}")]
        public async Task<ActionResult> GetById(string tipoDoc,string nroDocumento)
        {
            var result = await _sender.Send(new GetCustomerByDoc(nroDocumento, tipoDoc));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerCommand command)
        {
            if (id != command.IdCliente)
                return BadRequest("El Id de la ruta no coincide con el del body");

            var rowsAffected = await _sender.Send(command);

            return rowsAffected == 0 ? NotFound() : Ok(rowsAffected);
        }
    }
}
