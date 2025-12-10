using Microsoft.AspNetCore.Mvc;
using ContratacaoService.Application.Dtos;
using ContratacaoService.Application.Services;

namespace ContratacaoService.Api;

public static class ContractsEndpoints
{
    public static IEndpointRouteBuilder MapContractsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/contracts");

        group.MapPost("", async ([FromBody] CreateContractRequest request, IContractService service, CancellationToken ct) =>
        {
            try
            {
                var result = await service.CreateAsync(request, ct);
                return Results.Created($"/api/contracts/{result.Id}", result);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        return app;
    }
}
