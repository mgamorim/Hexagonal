using ContratacaoService.Application.Dtos;

namespace ContratacaoService.Application.Services;

public interface IContractService
{
    Task<ContractResponse> CreateAsync(CreateContractRequest request, CancellationToken ct = default);
}
