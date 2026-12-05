using Dapr.Workflow;
using OrderWorkflow.Activities.OrderProcessingWorkflow;
using OrderWorkflow.Activities.OrderProcessingWorkflow.GetCartActivity;
using OrderWorkflow.Workflows;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHttpClient<GetProductsCatalogActivity>(client =>
{
    var daprPort = Environment.GetEnvironmentVariable("DAPR_HTTP_PORT") ?? "3503";
    client.BaseAddress = new Uri($"http://localhost:{daprPort}/");
    client.DefaultRequestHeaders.Add("dapr-app-id", "productcatalogservice");
});

builder.Services.AddHttpClient<GetCartActivity>(client =>
{
    var daprPort = Environment.GetEnvironmentVariable("DAPR_HTTP_PORT") ?? "3504";
    client.BaseAddress = new Uri($"http://localhost:{daprPort}/");
    client.DefaultRequestHeaders.Add("dapr-app-id", "shoppingcartservice");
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
    options.RegisterActivity<GetCartActivity>();
    options.RegisterActivity<GetProductsCatalogActivity>();
    options.RegisterActivity<ReserveStockActivity>();
    options.RegisterActivity<ReleaseStockActivity>();
    options.RegisterActivity<CreatePendingOrderActivity>();
    options.RegisterActivity<ProcessPaymentActivity>();
    options.RegisterActivity<MarkOrderPaidActivity>();
    options.RegisterActivity<RequestOrderPackingActivity>();
    options.RegisterActivity<MarkOrderCompletedActivity>();
    options.RegisterActivity<PublishOrderCompensationStatusActivity>();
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
    app.MapScalarApiReference();
}

app.UseCloudEvents();
app.UseAuthorization();

app.MapControllers();
app.MapSubscribeHandler();

app.Run();
