using Dapr.Workflow;
using OrderWorkflow.Activities.OrderProcessingWorkflow;
using OrderWorkflow.Workflows;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHttpClient<GetProductsCatalogActivity>(client =>
{
    var daprPort = Environment.GetEnvironmentVariable("DAPR_HTTP_PORT") ?? "3504";
    client.BaseAddress = new Uri($"http://localhost:{daprPort}/");
    client.DefaultRequestHeaders.Add("dapr-app-id", "productcatalogservice");
});

builder.Services.AddHttpClient("warehouseservice", client =>
{
    var daprPort = Environment.GetEnvironmentVariable("DAPR_HTTP_PORT") ?? "3505";
    client.BaseAddress = new Uri($"http://localhost:{daprPort}/");
    client.DefaultRequestHeaders.Add("dapr-app-id", "warehouseservice");
});

builder.Services.AddDaprClient();
builder.Services.AddDaprWorkflow(options =>
{
    options.RegisterWorkflow<OrderProcessingWorkflow>();

    options.RegisterActivity<GetCatalogProductActivity>();
    options.RegisterActivity<ReserveStockActivity>();
    options.RegisterActivity<ReleaseStockActivity>();
    options.RegisterActivity<CreatePendingOrderActivity>();
    options.RegisterActivity<ProcessPaymentActivity>();
    options.RegisterActivity<MarkOrderPaidActivity>();
    options.RegisterActivity<RequestOrderPackingActivity>();
    options.RegisterActivity<MarkOrderPackedActivity>();
    options.RegisterActivity<MarkOrderCompletedActivity>();
    options.RegisterActivity<MarkOrderCancelledActivity>();
    options.RegisterActivity<MarkOrderFailedActivity>();
});

// Add services to the container.


builder.Services.AddControllers().AddDapr();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapSubscribeHandler();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
