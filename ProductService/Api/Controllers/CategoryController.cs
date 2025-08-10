using Application.Handlers.Categories.Commands.CreateCategories;
using Application.Handlers.Categories.Queries.GetCategory;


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
    public class CategoryController : Controller
    {
        private readonly ISender _sender;
        public CategoryController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateCategoryCommand command)
        {
            return Ok(await _sender.Send(command));
        }

        [HttpGet("{categoriaId}")]
        public async Task<ActionResult> GetById(Guid categoriaId)
        {
            var result = await _sender.Send(new GetCategoryQuery(categoriaId));
            return result is null ? NotFound() : Ok(result);
        }

    }
}
