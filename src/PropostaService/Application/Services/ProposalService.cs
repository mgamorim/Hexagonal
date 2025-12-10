using PropostaService.Application.Dtos;
using PropostaService.Domain;
using PropostaService.Infrastructure.Persistence;

namespace PropostaService.Application.Services;

public class ProposalService : IProposalService
{
    private readonly IProposalRepository _repository;

    public ProposalService(IProposalRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProposalResponse> CreateAsync(CreateProposalRequest request, CancellationToken ct = default)
    {
        var entity = new Proposal(request.CustomerName, request.ProductName, request.Premium);

        await _repository.AddAsync(entity, ct);
        await _repository.SaveChangesAsync(ct);

        return ProposalResponse.FromDomain(entity);
    }

    public async Task<IReadOnlyList<ProposalResponse>> ListAsync(CancellationToken ct = default)
    {
        var proposals = await _repository.GetAllAsync(ct);
        return proposals.Select(ProposalResponse.FromDomain).ToList();
    }

    public async Task<ProposalResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var proposal = await _repository.GetByIdAsync(id, ct);
        return proposal is null ? null : ProposalResponse.FromDomain(proposal);
    }

    public async Task<ProposalResponse> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default)
    {
        var proposal = await _repository.GetByIdAsync(id, ct)
                       ?? throw new KeyNotFoundException("Proposta não encontrada.");

        if (!Enum.TryParse<ProposalStatus>(request.Status, ignoreCase: true, out var newStatus))
            throw new ArgumentException("Status inválido.", nameof(request));

        proposal.ChangeStatus(newStatus);

        await _repository.SaveChangesAsync(ct);

        return ProposalResponse.FromDomain(proposal);
    }
}
