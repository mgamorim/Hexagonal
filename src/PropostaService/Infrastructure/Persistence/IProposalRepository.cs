using PropostaService.Domain;

namespace PropostaService.Infrastructure.Persistence;

public interface IProposalRepository
{
    Task AddAsync(Proposal proposal, CancellationToken ct = default);
    Task<Proposal?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Proposal>> GetAllAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
