namespace ContratacaoService.Application.Services;

public interface IProposalStatusProvider
{
    Task<string?> GetProposalStatusAsync(Guid proposalId, CancellationToken ct = default);
}
