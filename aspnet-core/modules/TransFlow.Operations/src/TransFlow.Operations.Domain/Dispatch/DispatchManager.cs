using System;
using System.Threading.Tasks;
using TransFlow.Operations.Trips;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Timing;

namespace TransFlow.Operations.Dispatch;

public class DispatchManager : DomainService
{
    private readonly IRepository<Trip, Guid> _tripRepository;
    private readonly IRepository<TripIssue, Guid> _issueRepository;
    private readonly IClock _clock;

    public DispatchManager(
        IRepository<Trip, Guid> tripRepository,
        IRepository<TripIssue, Guid> issueRepository,
        IClock clock)
    {
        _tripRepository = tripRepository;
        _issueRepository = issueRepository;
        _clock = clock;
    }

    public async Task<Trip> MarkDepartedAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        trip.Start(_clock.Now);
        return await _tripRepository.UpdateAsync(trip);
    }

    public async Task<Trip> MarkArrivedAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        trip.Complete(_clock.Now);
        return await _tripRepository.UpdateAsync(trip);
    }

    public async Task<TripIssue> ReportIssueAsync(Guid tripId, TripIssueType type, string description)
    {
        var trip = await _tripRepository.GetAsync(tripId);
        if (trip.Status != TripStatus.Running)
        {
            throw new BusinessException(OperationsErrorCodes.IssueCanOnlyBeReportedForRunningTrip);
        }

        var issue = new TripIssue(GuidGenerator.Create(), tripId, type, description);
        return await _issueRepository.InsertAsync(issue);
    }

    public async Task<TripIssue> ResolveIssueAsync(Guid issueId)
    {
        var issue = await _issueRepository.GetAsync(issueId);
        issue.Resolve(_clock.Now);
        return await _issueRepository.UpdateAsync(issue);
    }
}
