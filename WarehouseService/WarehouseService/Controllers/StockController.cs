using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WarehouseService.Features.ReleaseStock;
using WarehouseService.Features.ReserveStock;

namespace WarehouseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public sealed class StockController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveStock([FromBody] ReserveStockCommand command, CancellationToken cancellationToken)
        {
            if (command is null) { return BadRequest(); }
            var reserved = await _mediator.Send(command, cancellationToken);
            return reserved ? Ok() : Conflict("Unable to reserve requested stock.");
        }

        [HttpPost("release")]
        public async Task<IActionResult> ReleaseStock([FromBody] ReleaseStockCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            { return BadRequest(); }
            await _mediator.Send(command, cancellationToken);
            return Ok();
        }




    }
}
