using PropostaService.Application.Dtos;

namespace PropostaService.Application.Services;

public interface IProposalService
{
    Task<ProposalResponse> CreateAsync(CreateProposalRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ProposalResponse>> ListAsync(CancellationToken ct = default);
    Task<ProposalResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProposalResponse> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default);
}
