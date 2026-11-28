using Microsoft.AspNetCore.Mvc;
using LuniShop.Module.Products.Core.Application.Products.Commands;
using LuniShop.Shared.Abstractions.Mediator;
using LuniShop.Module.Products.Core.Application.Products.Queries;

namespace LuniShop.Module.Products.Core.Api.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediatorDispatcher _mediator;
        public ProductsController(IMediatorDispatcher mediator)
        {
            _mediator = mediator;
        }

        // Wedlug mojego rozumenia to nie moze byc internal, kontrolery beda uzywane w bootstraperze dla ktorego internal nie przejdzie
        [HttpPost]
        internal async Task<IActionResult> Create(CreateProductCommand request, CancellationToken ct = default)
        {
            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
                return CreatedAtAction(nameof(this.GetById), new { id = result.Value.Id });

            return BadRequest(result.ErrorMessage);
        }

        [HttpGet("{id}")]
        internal async Task<IActionResult> GetById([FromQuery] Guid id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        internal async Task<IActionResult> Get([FromQuery] GetProductsQuery request, CancellationToken ct = default)
        {
            return Ok(await _mediator.SendAsync(request, ct));
        }
    }
}
