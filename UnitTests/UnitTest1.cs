using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Xunit;

namespace UnitTests;

public class UnitTest1
{
    [Fact]
    public void Should_Not_Allow_Skipping_Status()
    {
        var proposal = new RentalProposal();

        Assert.Throws<BusinessException>(() =>
            proposal.UpdateStatus(ProposalStatus.Assinado));
    }

    [Fact]
    public void Should_Allow_Valid_Status_Transition()
    {
        var proposal = new RentalProposal();

        proposal.UpdateStatus(ProposalStatus.AnaliseCredito);

        Assert.Equal(ProposalStatus.AnaliseCredito, proposal.Status);
    }
}