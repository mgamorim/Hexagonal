using System.Net;
using System.Net.Http.Json;
using ContratacaoService.Application.Services;

namespace ContratacaoService.Infrastructure.External;

public class HttpProposalStatusProvider : IProposalStatusProvider
{
    private readonly HttpClient _client;

    public HttpProposalStatusProvider(HttpClient client)
    {
        _client = client;
    }

    private sealed record ProposalDto(Guid Id, string CustomerName, string ProductName, decimal Premium, string Status);

    public async Task<string?> GetProposalStatusAsync(Guid proposalId, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"/api/proposals/{proposalId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<ProposalDto>(cancellationToken: ct);
        return body?.Status;
    }
}
