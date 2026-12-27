using LuniShop.Module.Cart.Application.Carts.Commands;
using LuniShop.Module.Cart.Application.Carts.Queries;
using LuniShop.Shared.Abstractions.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace LuniShop.Module.Cart.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly IMediatorDispatcher _mediator;
        public CartController(IMediatorDispatcher mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCartCommand request, CancellationToken ct)
        {
            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
            {
                return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
            }

            return BadRequest(result.ErrorMessage);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var request = new GetCartByIdQuery(id);
            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return NotFound(result.ErrorMessage);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCartCommand request, CancellationToken ct)
        {
            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return BadRequest(result.ErrorMessage);
        }

        [HttpDelete]
        [Route("api/cart/product")]
        public async Task<IActionResult> DeleteProduct([FromQuery] Guid cartId,[FromBody] IList<Guid> productIds, CancellationToken ct)
        {
            var request = new DeleteProductIdFromCartCommand(cartId, productIds);
            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return BadRequest(result.ErrorMessage);
        }
    }
}
