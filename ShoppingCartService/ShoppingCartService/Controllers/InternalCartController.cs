using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingCartService.Features.GetCart;
using ShoppingCartService.Features.Shared;
using System.Security.Claims;

namespace ShoppingCartService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalCartController : ControllerBase
    {

        private readonly IMediator _mediator;

        public InternalCartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ShoppingCartDto>> GetCart([FromQuery] Guid CustomerId, CancellationToken ct)
        {
            

            try
            {
                var result = await _mediator.Send(new GetCartQuery(CustomerId), ct);
                return Ok(result);
            }
            catch (FluentValidation.ValidationException ex)
            {
                var errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
                return BadRequest(new { Message = "Opslag af kurv fejlede", Errors = errors });
            }
        }
    }
}
