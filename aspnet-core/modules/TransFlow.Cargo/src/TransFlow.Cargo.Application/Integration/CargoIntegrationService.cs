using System;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Cargo.Integration;

[IntegrationService]
public class CargoIntegrationService : ApplicationService, ICargoIntegrationService
{
    private readonly IRepository<ParcelShipment, Guid> _parcelRepository;
    private readonly IRepository<PassengerBaggage, Guid> _baggageRepository;

    public CargoIntegrationService(
        IRepository<ParcelShipment, Guid> parcelRepository,
        IRepository<PassengerBaggage, Guid> baggageRepository)
    {
        _parcelRepository = parcelRepository;
        _baggageRepository = baggageRepository;
    }

    public async Task<DailyCargoMetricsDto> GetDailyCargoMetricsAsync(DateOnly date)
    {
        var startOfDay = date.ToDateTime(TimeOnly.MinValue);
        var endOfDay = startOfDay.AddDays(1);

        var parcelQueryable = await _parcelRepository.GetQueryableAsync();

        var paidParcelsToday = await AsyncExecuter.ToListAsync(
            parcelQueryable
                .Where(p =>
                    p.IsPaid &&
                    p.PaidAt >= startOfDay &&
                    p.PaidAt < endOfDay &&
                    p.Status != ParcelStatus.Cancelled)
                .Select(p => p.TotalFee));

        var baggageQueryable = await _baggageRepository.GetQueryableAsync();

        var paidBaggageToday = await AsyncExecuter.ToListAsync(
            baggageQueryable
                .Where(b =>
                    b.IsPaid &&
                    b.ExcessFee > 0m &&
                    b.PaidAt >= startOfDay &&
                    b.PaidAt < endOfDay &&
                    b.Status != BaggageStatus.Cancelled)
                .Select(b => b.ExcessFee));

        var pendingOriginCount = await _parcelRepository.CountAsync(
            p => p.Status == ParcelStatus.ReceivedAtOrigin);
        var arrivedUnclaimedCount = await _parcelRepository.CountAsync(
            p => p.Status == ParcelStatus.ArrivedAtDestination);
        var inTransitCount = await _parcelRepository.CountAsync(
            p => p.Status == ParcelStatus.InTransit);

        return new DailyCargoMetricsDto
        {
            Date = date,
            TodayParcelRevenue = paidParcelsToday.Sum(),
            TodayBaggageRevenue = paidBaggageToday.Sum(),
            PendingOriginParcelsCount = pendingOriginCount,
            ArrivedUnclaimedParcelsCount = arrivedUnclaimedCount,
            InTransitParcelsCount = inTransitCount,
        };
    }
}
