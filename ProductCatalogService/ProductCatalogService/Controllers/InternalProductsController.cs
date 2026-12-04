using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductCatalogService.Features.GetBatchByIds;

namespace ProductCatalogService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalProductsController : ControllerBase
    {

        private readonly IMediator _mediator;

        public InternalProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("BatchQuery")]
        public async Task<IActionResult> GetBatchFromId([FromBody] GetBatchByIdsCommand command, CancellationToken cancellationToken)
        {


            if (command == null) return BadRequest("Request-body mangler.");
            try
            {
                var productsInformation = await _mediator.Send(command, cancellationToken);
                return Ok(productsInformation);
            }
            catch (FluentValidation.ValidationException ex)
            {

                var errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
                return BadRequest(new { Message = "ProduktId fejlede", Errors = errors });
            }

        }
    }
}
