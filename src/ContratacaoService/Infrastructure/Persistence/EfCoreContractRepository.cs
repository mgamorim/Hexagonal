using ContratacaoService.Domain;

namespace ContratacaoService.Infrastructure.Persistence;

public class EfCoreContractRepository : IContractRepository
{
    private readonly ContractDbContext _context;

    public EfCoreContractRepository(ContractDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Contract contract, CancellationToken ct = default)
    {
        await _context.Contracts.AddAsync(contract, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}
