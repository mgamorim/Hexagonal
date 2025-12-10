using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;

namespace PropostaService.Infrastructure.Persistence;

public class EfCoreProposalRepository : IProposalRepository
{
    private readonly ProposalDbContext _context;

    public EfCoreProposalRepository(ProposalDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Proposal proposal, CancellationToken ct = default)
    {
        await _context.Proposals.AddAsync(proposal, ct);
    }

    public async Task<Proposal?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Proposals.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<IReadOnlyList<Proposal>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Proposals
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}
