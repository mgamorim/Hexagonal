using Microsoft.AspNetCore.Mvc;
using PropostaService.Application.Dtos;
using PropostaService.Application.Services;

namespace PropostaService.Api;

public static class ProposalsEndpoints
{
    public static IEndpointRouteBuilder MapProposalsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/proposals");

        group.MapPost("", async ([FromBody] CreateProposalRequest request, IProposalService service, CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return Results.Created($"/api/proposals/{result.Id}", result);
        });

        group.MapGet("", async (IProposalService service, CancellationToken ct) =>
        {
            var list = await service.ListAsync(ct);
            return Results.Ok(list);
        });

        group.MapGet("{id:guid}", async (Guid id, IProposalService service, CancellationToken ct) =>
        {
            var proposal = await service.GetByIdAsync(id, ct);
            return proposal is null ? Results.NotFound() : Results.Ok(proposal);
        });

        group.MapPut("{id:guid}/status", async (Guid id, [FromBody] ChangeStatusRequest request, IProposalService service, CancellationToken ct) =>
        {
            var result = await service.ChangeStatusAsync(id, request, ct);
            return Results.Ok(result);
        });

        return app;
    }
}
