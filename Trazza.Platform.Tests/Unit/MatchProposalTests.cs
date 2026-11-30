using Trazza.Platform.Matchmaking.Domain.Model.Aggregates;
using Trazza.Platform.Matchmaking.Domain.Model.ValueObjects;
using Trazza.Platform.Shared.Domain.Model.ValueObjects;

namespace Trazza.Platform.Tests.Unit;

public class MatchProposalTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);

    private static MatchProposal NewProposal() =>
        new(new ShipmentRequestId(1), new ReturnRouteId(2), new Money(150m));

    [Fact]
    public void NewProposal_IsPending()
    {
        var proposal = NewProposal();

        Assert.True(proposal.IsPending);
        Assert.Equal(EMatchProposalStatus.Pending, proposal.Status);
        Assert.Null(proposal.RespondedAt);
    }

    [Fact]
    public void Accept_PendingProposal_MarksItAccepted()
    {
        var proposal = NewProposal();

        var error = proposal.Accept(Now);

        Assert.True(error.IsNone);
        Assert.True(proposal.IsAccepted);
        Assert.Equal(Now, proposal.RespondedAt);
    }

    [Fact]
    public void Accept_RejectedProposal_ReturnsConflict()
    {
        var proposal = NewProposal();
        proposal.Reject(Now);

        var error = proposal.Accept(Now);

        Assert.False(error.IsNone);
        Assert.Equal(EMatchProposalStatus.Rejected, proposal.Status);
    }

    [Fact]
    public void Cancel_AcceptedProposal_KeepsFirstResponseDate()
    {
        var proposal = NewProposal();
        proposal.Accept(Now);

        var error = proposal.Cancel(Now.AddHours(1));

        Assert.True(error.IsNone);
        Assert.Equal(EMatchProposalStatus.Cancelled, proposal.Status);
        Assert.Equal(Now, proposal.RespondedAt);
    }

    [Fact]
    public void Expire_AcceptedProposal_ReturnsConflict()
    {
        var proposal = NewProposal();
        proposal.Accept(Now);

        Assert.False(proposal.Expire().IsNone);
    }
}
