using LuniShop.Module.Products.Core.Application.Categories.Commands;
using LuniShop.Module.Products.Core.Application.Categories.Queries;
using LuniShop.Shared.Abstractions.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace LuniShop.Module.Products.Core.Api.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediatorDispatcher _mediator;
        public CategoriesController(IMediatorDispatcher mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryCommand request)
        {
            var result = await _mediator.SendAsync(request);

            if (result.IsSuccess)
                return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);

            return BadRequest(result.ErrorMessage);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetCategoriesQuery request)
        {
            var result = await _mediator.SendAsync(request);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
