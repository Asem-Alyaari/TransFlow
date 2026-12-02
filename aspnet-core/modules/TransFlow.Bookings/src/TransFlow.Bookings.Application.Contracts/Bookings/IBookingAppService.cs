using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Bookings.Bookings;

public interface IBookingAppService : IApplicationService
{
    Task<PagedResultDto<BookingListDto>> GetListAsync(GetBookingsInputDto input);

    Task<BookingDetailDto> GetAsync(Guid id);

    Task<CancellationPreviewDto> PreviewCancellationAsync(Guid id);

    Task<BookingDetailDto> CancelAsync(Guid id, CancelBookingDto input);

    Task<BookingModificationOptionsDto> GetModificationOptionsAsync(Guid id);

    Task<BookingDetailDto> ModifyAsync(Guid id, ModifyBookingDto input);
}
