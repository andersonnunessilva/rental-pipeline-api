using Domain.Enums;

namespace Domain.Entities;

public class ProposalHistory
{
    public Guid Id { get; set; }
    public ProposalStatus From { get; set; }
    public ProposalStatus To { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProposalHistory(ProposalStatus from, ProposalStatus to)
    {
        From = from;
        To = to;
    }
}