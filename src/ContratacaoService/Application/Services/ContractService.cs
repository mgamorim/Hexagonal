using ContratacaoService.Application.Dtos;
using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;

namespace ContratacaoService.Application.Services;

public class ContractService : IContractService
{
    private readonly IContractRepository _repository;
    private readonly IProposalStatusProvider _proposalStatusProvider;

    public ContractService(
        IContractRepository repository,
        IProposalStatusProvider proposalStatusProvider)
    {
        _repository = repository;
        _proposalStatusProvider = proposalStatusProvider;
    }

    public async Task<ContractResponse> CreateAsync(CreateContractRequest request, CancellationToken ct = default)
    {
        var status = await _proposalStatusProvider.GetProposalStatusAsync(request.ProposalId, ct);

        if (status is null)
            throw new InvalidOperationException("Proposta não encontrada.");

        if (!status.Equals("Aprovada", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Somente propostas aprovadas podem ser contratadas.");

        var contract = new Contract(request.ProposalId);

        await _repository.AddAsync(contract, ct);
        await _repository.SaveChangesAsync(ct);

        return ContractResponse.FromDomain(contract);
    }
}
