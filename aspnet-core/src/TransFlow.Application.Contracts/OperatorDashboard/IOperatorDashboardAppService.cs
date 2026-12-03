using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TransFlow.OperatorDashboard;

public interface IOperatorDashboardAppService : IApplicationService
{
    Task<OperatorDashboardDto> GetAsync(DateOnly? date = null);
}
