using FluentValidation;
using LuniShop.Module.Products.Core.Application.Categories.Commands;
using LuniShop.Module.Products.Core.Application.Categories.Queries;
using LuniShop.Module.Products.Core.Application.Validators;
using LuniShop.Shared.Abstractions.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace LuniShop.Module.Products.Core.Api.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediatorDispatcher _mediator;
        private readonly IValidator<CreateCategoryCommand> _createCategoryValidator;
        private readonly IValidator<PutCategoryCommand> _putCategoryValidator;
        public CategoriesController(
            IMediatorDispatcher mediator,
            IValidator<CreateCategoryCommand> createCategoryValidator,
            IValidator<PutCategoryCommand> putCategoryValidator)
        {
            _mediator = mediator;
            _createCategoryValidator = createCategoryValidator;
            _putCategoryValidator = putCategoryValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryCommand request, CancellationToken ct)
        {
            var validationResult = await _createCategoryValidator.ValidateAsync(request, ct);

            if (!validationResult.IsValid)
                return BadRequest(validationResult
                    .Errors
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessage));

            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
                return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);

            return BadRequest(new {result.ErrorMessage});
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetCategoriesQuery request, CancellationToken ct)
        {
            var result = await _mediator.SendAsync(request, ct);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await _mediator.SendAsync(new GetCategoryByIdQuery(id), ct);

            if (result.IsSuccess)
                return Ok(result.Value);

            return NotFound(new {result.ErrorMessage});
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] PutCategoryCommand request, CancellationToken ct)
        {
            var validationResult = await _putCategoryValidator.ValidateAsync(request, ct);

            if (!validationResult.IsValid)
                return BadRequest(validationResult
                    .Errors
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessage));

            var result = await _mediator.SendAsync(request, ct);

            if (result.IsSuccess)
                return Ok(result.Value); // This might be redesigned

            return BadRequest(new {result.ErrorMessage});
        }
    }
}
