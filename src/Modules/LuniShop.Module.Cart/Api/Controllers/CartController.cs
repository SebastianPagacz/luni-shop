using FluentValidation;
using LuniShop.Module.Cart.Application.Carts.Commands;
using LuniShop.Module.Cart.Application.Carts.Queries;
using LuniShop.Module.Cart.Application.Validators;
using LuniShop.Shared.Abstractions.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace LuniShop.Module.Cart.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly IMediatorDispatcher _mediator;
        private readonly IValidator<CreateCartCommand> _createCartValidator;
        private readonly IValidator<UpdateCartCommand> _updateCartValidator;
        public CartController(
            IMediatorDispatcher mediator,
            IValidator<CreateCartCommand> createCartValidator,
            IValidator<UpdateCartCommand> updateCartValidator)
        {
            _createCartValidator = createCartValidator;
            _updateCartValidator = updateCartValidator;
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCartCommand request, CancellationToken ct)
        {
            var validationResult = await _createCartValidator.ValidateAsync(request, ct);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult
                    .Errors
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessage));
            }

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
            var validationResult = await _updateCartValidator.ValidateAsync(request, ct);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult
                    .Errors
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessage));
            }

            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return BadRequest(result.ErrorMessage);
        }

        [HttpDelete]
        [Route("api/Cart/Product/{cartId}")]
        public async Task<IActionResult> DeleteProduct(Guid cartId,[FromBody] IList<Guid> productIds, CancellationToken ct)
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
