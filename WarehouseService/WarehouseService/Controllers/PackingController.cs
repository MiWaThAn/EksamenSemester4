
using Dapr;
using Dapr.Client;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseService.Features.PackOrder;

public sealed record PackOrderItemDto(Guid ProductId, int Quantity);

public sealed record PackOrderRequestDto(Guid OrderId, IReadOnlyList<PackOrderItemDto> Items);

public sealed record OrderPackRequestedEvent(string WorkflowInstanceId, PackOrderRequestDto Request);

[ApiController]
[Route("api/packing")]
public sealed class PackingSimulationController : ControllerBase
{
    private readonly DaprClient _daprClient;
    private readonly ILogger<PackingSimulationController> _logger;

    public PackingSimulationController(DaprClient daprClient, ILogger<PackingSimulationController> logger)
    {
    _daprClient = daprClient;
    _logger = logger;
    }

    
    [Topic("orderpubsub", "order-pack-request")]
    [HttpPost("simulate")]
    public async Task<IActionResult> HandlePackRequest([FromBody] OrderPackRequestedEvent payload,CancellationToken cancellationToken)
    {
        _logger.LogInformation("Simulating packing for OrderId {OrderId} (WorkflowInstanceId: {InstanceId})", payload.Request.OrderId, payload.WorkflowInstanceId);

        
        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

        await _daprClient.PublishEventAsync(pubsubName: "orderpubsub", topicName: "order-packed",data: new { payload.WorkflowInstanceId, OrderId = payload.Request.OrderId, Status = "Packed" },cancellationToken: cancellationToken);

        _logger.LogInformation(
            "Published OrderPacked event for WorkflowInstanceId {InstanceId}",
            payload.WorkflowInstanceId);

        return Ok();
    }
}