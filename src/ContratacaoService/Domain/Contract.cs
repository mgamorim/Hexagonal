namespace ContratacaoService.Domain;

public class Contract
{
    private Contract() { }

    public Contract(Guid proposalId)
    {
        Id = Guid.NewGuid();
        ProposalId = proposalId;
        ContractDate = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid ProposalId { get; private set; }
    public DateTime ContractDate { get; private set; }
}
