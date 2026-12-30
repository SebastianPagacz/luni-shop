using Microsoft.AspNetCore.Mvc;
using LuniShop.Module.Products.Core.Application.Products.Commands;
using LuniShop.Shared.Abstractions.Mediator;
using LuniShop.Module.Products.Core.Application.Products.Queries;
using LuniShop.Module.Products.Core.Api.Requests;
using FluentValidation;

namespace LuniShop.Module.Products.Core.Api.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediatorDispatcher _mediator;
        private readonly IValidator<CreateProductCommand> _createProductValidator;
        private readonly IValidator<PatchProductCommand> _patchProductValidator;
        public ProductsController(
            IMediatorDispatcher mediator,
            IValidator<CreateProductCommand> createProductValidator,
            IValidator<PatchProductCommand> patchProductValidator)
        {
            _mediator = mediator;
            _createProductValidator = createProductValidator;
            _patchProductValidator = patchProductValidator;
        }

        // Wedlug mojego rozumenia to nie moze byc internal, kontrolery beda uzywane w bootstraperze dla ktorego internal nie przejdzie
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateProductCommand request, CancellationToken ct = default)
        {
            var validationResult = await _createProductValidator.ValidateAsync(request, ct);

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

            return BadRequest(new {result.ErrorMessage});
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
        {
            var result = await _mediator.SendAsync(new GetProductByIdQuery(id), ct);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return NotFound(new {result.ErrorMessage});
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetProductsQuery request, CancellationToken ct = default)
        {
            return Ok(await _mediator.SendAsync(request, ct));
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(Guid id, [FromBody] PatchProductRequest request, CancellationToken ct = default)
        {
            var command = new PatchProductCommand(id, request.Name, request.Price, request.Stock, request.CategoryIds);
            var validationResult = await _patchProductValidator.ValidateAsync(command, ct);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult
                    .Errors
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessage));
            }

            var result = await _mediator.SendAsync(command, ct);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return BadRequest(new {result.ErrorMessage});
        }
    }
}
