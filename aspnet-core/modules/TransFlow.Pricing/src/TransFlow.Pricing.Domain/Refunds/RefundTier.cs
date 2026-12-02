using System;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Pricing.Refunds;

public class RefundTier : Entity<Guid>
{
    public Guid RefundPolicyId { get; internal set; }
    public int HoursBeforeDeparture { get; private set; }
    public int RefundPercent { get; private set; }

    private RefundTier()
    {
    }

    public RefundTier(
        Guid id,
        Guid refundPolicyId,
        int hoursBeforeDeparture,
        int refundPercent)
        : base(id)
    {
        RefundPolicyId = refundPolicyId;
        Update(hoursBeforeDeparture, refundPercent);
    }

    public void Update(int hoursBeforeDeparture, int refundPercent)
    {
        HoursBeforeDeparture = Math.Clamp(hoursBeforeDeparture, 0, 200);
        RefundPercent = Math.Clamp(refundPercent, 0, 100);
    }
}
