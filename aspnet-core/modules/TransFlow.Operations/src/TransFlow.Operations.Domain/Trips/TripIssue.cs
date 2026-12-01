using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Operations.Trips;

public class TripIssue : CreationAuditedEntity<Guid>
{
    public Guid TripId { get; internal set; }
    public TripIssueType Type { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public bool IsResolved { get; private set; }
    public DateTime? ResolvedAt { get; private set; }

    private TripIssue()
    {
    }

    public TripIssue(Guid id, Guid tripId, TripIssueType type, string description)
        : base(id)
    {
        TripId = tripId;
        Type = type;
        SetDescription(description);
        IsResolved = false;
    }

    public void SetDescription(string description)
    {
        Description = Check.NotNullOrWhiteSpace(description, nameof(description), maxLength: 1000).Trim();
    }

    public void Resolve(DateTime clockNow)
    {
        IsResolved = true;
        ResolvedAt = clockNow;
    }
}
