using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;

namespace PropostaService.Infrastructure.Persistence;

public class ProposalDbContext : DbContext
{
    public ProposalDbContext(DbContextOptions<ProposalDbContext> options) : base(options)
    {
    }

    public DbSet<Proposal> Proposals => Set<Proposal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var proposal = modelBuilder.Entity<Proposal>();

        proposal.ToTable("Proposals");

        proposal.HasKey(p => p.Id);

        proposal.Property(p => p.CustomerName)
            .IsRequired()
            .HasMaxLength(200);

        proposal.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(200);

        proposal.Property(p => p.Premium)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        proposal.Property(p => p.Status)
            .IsRequired();

        proposal.Property(p => p.CreatedAt)
            .IsRequired();
    }
}
