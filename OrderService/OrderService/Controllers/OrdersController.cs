
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Features.CreateOrder;
using System.Security.Claims;

namespace OrderService.Controllers
{




    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        private readonly IMediator _mediator;
        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> StartOrderWorkflow([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);


                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return BadRequest(new { Message = "Something went wrong" });
                }
            try
            {
                var customerId = Guid.Parse(userIdClaim);
               
                CreateOrderCommand commandWithUserId = command with { CustomerId = customerId };
               var result = await _mediator.Send(commandWithUserId, cancellationToken);
            }
            catch (FluentValidation.ValidationException ex)
            {
                var errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
                return BadRequest(new { Message = "Validation failed ..", Errors = errors });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }

            return Ok();




        }
    }
}