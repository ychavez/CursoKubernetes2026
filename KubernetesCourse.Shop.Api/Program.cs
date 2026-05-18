using KubernetesCourse.Shop.Application;
using KubernetesCourse.Shop.Application.Dtos;
using KubernetesCourse.Shop.Application.UseCases;
using KubernetesCourse.Shop.Infrastructure;
using KubernetesCourse.Shop.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection no esta configurada.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ShopDbContext>("sqlserver");

var app = builder.Build();

await DatabaseInitializer.InitializeAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"))
    .ExcludeFromDescription();

app.MapHealthChecks("/health");

var products = app.MapGroup("/api/products")
    .WithTags("Products");

products.MapGet("/", async (GetProductsUseCase useCase, CancellationToken cancellationToken) =>
    Results.Ok(await useCase.ExecuteAsync(cancellationToken)))
    .WithName("GetProducts");

products.MapGet("/{id:guid}", async (Guid id, GetProductByIdUseCase useCase, CancellationToken cancellationToken) =>
{
    var product = await useCase.ExecuteAsync(id, cancellationToken);
    return product is null ? Results.NotFound() : Results.Ok(product);
})
.WithName("GetProductById");

var orders = app.MapGroup("/api/orders")
    .WithTags("Orders");

orders.MapGet("/", async (GetOrdersUseCase useCase, CancellationToken cancellationToken) =>
    Results.Ok(await useCase.ExecuteAsync(cancellationToken)))
    .WithName("GetOrders");

orders.MapGet("/{id:guid}", async (Guid id, GetOrderByIdUseCase useCase, CancellationToken cancellationToken) =>
{
    var order = await useCase.ExecuteAsync(id, cancellationToken);
    return order is null ? Results.NotFound() : Results.Ok(order);
})
.WithName("GetOrderById");

orders.MapPost("/", async Task<IResult> (
    CreateOrderRequest request,
    CreateOrderUseCase useCase,
    CancellationToken cancellationToken) =>
{
    try
    {
        var order = await useCase.ExecuteAsync(request, cancellationToken);
        return Results.Created($"/api/orders/{order.Id}", order);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(CreateProblem("Solicitud invalida.", ex.Message, StatusCodes.Status400BadRequest));
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(CreateProblem("No se pudo crear la orden.", ex.Message, StatusCodes.Status400BadRequest));
    }
})
.WithName("CreateOrder");

app.Run();

static ProblemDetails CreateProblem(string title, string detail, int status)
{
    return new ProblemDetails
    {
        Title = title,
        Detail = detail,
        Status = status
    };
}
