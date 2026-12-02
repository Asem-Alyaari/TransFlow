using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Bookings.Bookings;

[Area(BookingsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = BookingsRemoteServiceConsts.RemoteServiceName)]
[Route("api/bookings/tickets")]
public class BookingController : BookingsController, IBookingAppService
{
    private readonly IBookingAppService _bookingAppService;

    public BookingController(IBookingAppService bookingAppService)
    {
        _bookingAppService = bookingAppService;
    }

    [HttpGet]
    public Task<PagedResultDto<BookingListDto>> GetListAsync([FromQuery] GetBookingsInputDto input)
        => _bookingAppService.GetListAsync(input);

    [HttpGet]
    [Route("{id}")]
    public Task<BookingDetailDto> GetAsync(Guid id)
        => _bookingAppService.GetAsync(id);

    [HttpGet]
    [Route("{id}/cancellation-preview")]
    public Task<CancellationPreviewDto> PreviewCancellationAsync(Guid id)
        => _bookingAppService.PreviewCancellationAsync(id);

    [HttpPost]
    [Route("{id}/cancel")]
    public Task<BookingDetailDto> CancelAsync(Guid id, CancelBookingDto input)
        => _bookingAppService.CancelAsync(id, input);

    [HttpGet]
    [Route("{id}/modification-options")]
    public Task<BookingModificationOptionsDto> GetModificationOptionsAsync(Guid id)
        => _bookingAppService.GetModificationOptionsAsync(id);

    [HttpPost]
    [Route("{id}/modify")]
    public Task<BookingDetailDto> ModifyAsync(Guid id, ModifyBookingDto input)
        => _bookingAppService.ModifyAsync(id, input);
}
