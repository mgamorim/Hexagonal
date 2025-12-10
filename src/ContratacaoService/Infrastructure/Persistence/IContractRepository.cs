using ContratacaoService.Domain;

namespace ContratacaoService.Infrastructure.Persistence;

public interface IContractRepository
{
    Task AddAsync(Contract contract, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
