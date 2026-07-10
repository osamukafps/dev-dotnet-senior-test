using DevDotnetSrTest.API.Contracts.Orders;
using DevDotnetSrTest.API.Extensions;
using DevDotnetSrTest.Application.Orders.CancelOrder;
using DevDotnetSrTest.Application.Orders.CreateOrder;
using DevDotnetSrTest.Application.Orders.GetOrderById;
using DevDotnetSrTest.Application.Orders.GetOrders;
using MediatR;

namespace DevDotnetSrTest.API.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders")
            .RequireAuthorization()
            .WithTags("Orders");

        group.MapPost("/", async (CreateOrderRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new CreateOrderCommand(request.CustomerId, request.Items);
                var result = await sender.Send(command, cancellationToken);

                return result.ToCreated(order => $"/api/orders/{order.Id}");
            })
            .WithName("CreateOrder");

        group.MapGet("/", async (int? page, int? pageSize, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetOrdersQuery(page ?? 1, pageSize ?? 10);
                var result = await sender.Send(query, cancellationToken);

                return result.ToOk();
            })
            .WithName("GetOrders");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetOrderByIdQuery(id), cancellationToken);

                return result.ToOk();
            })
            .WithName("GetOrderById");

        group.MapPatch("/{id:guid}/cancel", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new CancelOrderCommand(id), cancellationToken);

                return result.ToNoContent();
            })
            .WithName("CancelOrder");

        return app;
    }
}
