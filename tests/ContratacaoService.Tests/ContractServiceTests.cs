using System;
using System.Threading;
using System.Threading.Tasks;
using ContratacaoService.Application.Dtos;
using ContratacaoService.Application.Services;
using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;
using Moq;
using Xunit;

namespace ContratacaoService.Tests;

public class ContractServiceTests
{
    [Fact]
    public async Task CreateAsync_Deve_Lancar_Se_Proposta_Nao_Aprovada()
    {
        var repoMock = new Mock<IContractRepository>();
        var providerMock = new Mock<IProposalStatusProvider>();

        var proposalId = Guid.NewGuid();

        providerMock
            .Setup(p => p.GetProposalStatusAsync(proposalId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("EmAnalise");

        var service = new ContractService(repoMock.Object, providerMock.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await service.CreateAsync(new CreateContractRequest(proposalId));
        });
    }

    [Fact]
    public async Task CreateAsync_Deve_Criar_Contrato_Quando_Proposta_Aprovada()
    {
        var repoMock = new Mock<IContractRepository>();
        var providerMock = new Mock<IProposalStatusProvider>();

        var proposalId = Guid.NewGuid();

        providerMock
            .Setup(p => p.GetProposalStatusAsync(proposalId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("Aprovada");

        var service = new ContractService(repoMock.Object, providerMock.Object);

        var result = await service.CreateAsync(new CreateContractRequest(proposalId));

        Assert.Equal(proposalId, result.ProposalId);
        repoMock.Verify(r => r.AddAsync(It.IsAny<Contract>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
