using ContratacaoService.Domain;

namespace ContratacaoService.Application.Dtos;

public record ContractResponse(
    Guid Id,
    Guid ProposalId,
    DateTime ContractDate
)
{
    public static ContractResponse FromDomain(Contract c) =>
        new(c.Id, c.ProposalId, c.ContractDate);
}
