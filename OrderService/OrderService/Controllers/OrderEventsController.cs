using Dapr;
using Dapr.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Entities;
using OrderService.Entities.Value_Objects;
using OrderService.Events;
using OrderService.Repositories.OrderRepository;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public sealed class OrderEventsController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly DaprClient _daprClient;
        private readonly ILogger<OrderEventsController> _logger;

        public OrderEventsController(IOrderRepository orderRepository, DaprClient daprClient, ILogger<OrderEventsController> logger)
        {
            _orderRepository = orderRepository;
            _daprClient = daprClient;
            _logger = logger;
        }

        [HttpPost("order-create-requested")]
        [Topic("orderpubsub", "order-create-requested")]
        public async Task<IActionResult> HandleOrderCreateRequested(OrderCreateRequestedEvent message, CancellationToken cancellationToken)
        {
            if (message?.Request is null || string.IsNullOrWhiteSpace(message.WorkflowInstanceId))
            {
                _logger.LogWarning("Invalid OrderCreateRequestedEvent payload: missing WorkflowInstanceId or Request.");
                return BadRequest("WorkflowInstanceId and Request is required.");
            }

            var shipping = message.Request.ShippingAddress;
            var shippingAddress = Address.Create(
                shipping.StreetNumber,
                shipping.Street,
                shipping.City,
                shipping.ZipCode,
                shipping.Country);

            var billing = message.Request.BillingAddress ?? shipping;
            var billingAddress = Address.Create(
                billing.StreetNumber,
                billing.Street,
                billing.City,
                billing.ZipCode,
                billing.Country);

            var orderLines = message.Request.Lines
                .Select(line => OrderLine.Create(
                    line.ProductId,
                    line.ProductName,
                    line.UnitPrice,
                    line.Quantity))
                .ToList();

            var order = Order.Create(
                message.Request.CustomerId,
                message.Request.CustomerName,
                shippingAddress,
                billingAddress,
                orderLines);

            await _orderRepository.AddAsync(order, cancellationToken);
            await _orderRepository.SaveChangesAsync();

            if (order.Id == Guid.Empty)
            {
                _logger.LogWarning("Order created with Guid.Empty for workflow {WorkflowInstanceId}", message.WorkflowInstanceId);
            }

            var createdEvent = new OrderCreatedEvent(
                WorkflowInstanceId: message.WorkflowInstanceId,
                OrderId: order.Id,
                TotalPrice: order.TotalPrice);

            await _daprClient.PublishEventAsync(
                pubsubName: "orderpubsub",
                topicName: "order-created",
                data: createdEvent,
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Created pending order {OrderId} for workflow {WorkflowInstanceId}",
                order.Id,
                message.WorkflowInstanceId);

            return Ok();
        }












    }
}
