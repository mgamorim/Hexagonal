using PropostaService.Domain;

namespace PropostaService.Application.Dtos;

public record ProposalResponse(
    Guid Id,
    string CustomerName,
    string ProductName,
    decimal Premium,
    string Status,
    DateTime CreatedAt
)
{
    public static ProposalResponse FromDomain(Proposal p) =>
        new(
            p.Id,
            p.CustomerName,
            p.ProductName,
            p.Premium,
            p.Status.ToString(),
            p.CreatedAt
        );
}
