using Microsoft.EntityFrameworkCore;
using ContratacaoService.Domain;

namespace ContratacaoService.Infrastructure.Persistence;

public class ContractDbContext : DbContext
{
    public ContractDbContext(DbContextOptions<ContractDbContext> options) : base(options)
    {
    }

    public DbSet<Contract> Contracts => Set<Contract>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var contract = modelBuilder.Entity<Contract>();

        contract.ToTable("Contracts");
        contract.HasKey(c => c.Id);

        contract.Property(c => c.ProposalId)
            .IsRequired();

        contract.Property(c => c.ContractDate)
            .IsRequired();
    }
}
