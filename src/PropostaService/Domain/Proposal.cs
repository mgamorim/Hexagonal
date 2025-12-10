namespace PropostaService.Domain;

public class Proposal
{
    private Proposal() { }

    public Proposal(string customerName, string productName, decimal premium)
    {
        Id = Guid.NewGuid();
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        Premium = premium;
        Status = ProposalStatus.EmAnalise;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public decimal Premium { get; private set; }
    public ProposalStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void ChangeStatus(ProposalStatus newStatus)
    {
        Status = newStatus;
    }
}
