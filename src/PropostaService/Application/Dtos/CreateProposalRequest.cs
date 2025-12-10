namespace PropostaService.Application.Dtos;

public record CreateProposalRequest(
    string CustomerName,
    string ProductName,
    decimal Premium
);
