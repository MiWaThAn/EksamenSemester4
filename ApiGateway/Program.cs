using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient("openapi")
    .AddServiceDiscovery();
var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapGet("/upstream-openapi/{service}.json", async (string service, IHttpClientFactory factory, IConfiguration config) =>
    {
        var destinationAddress = config
            .GetSection($"ReverseProxy:Clusters:{service}-cluster:Destinations")
            .GetChildren()
            .FirstOrDefault()?["Address"];

        if (string.IsNullOrWhiteSpace(destinationAddress))
            return Results.NotFound();

        var client = factory.CreateClient("openapi");
        var response = await client.GetAsync($"{destinationAddress.TrimEnd('/')}/openapi/v1.json");
        if (!response.IsSuccessStatusCode)
            return Results.StatusCode((int)response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        return Results.Content(json, "application/json");
    });

    var clusters = builder.Configuration
        .GetSection("ReverseProxy:Clusters")
        .GetChildren();

    app.MapScalarApiReference(options =>
    {
        foreach (var cluster in clusters)
        {
            var name = cluster.Key.Replace("-cluster", "");
            options.AddDocument(name, name, $"/upstream-openapi/{name}.json");
        }
    });
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapReverseProxy();

app.Run();
