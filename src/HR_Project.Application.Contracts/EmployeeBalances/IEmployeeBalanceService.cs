using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HR_Project.EmployeeBalances
{
    public interface IEmployeeBalanceService:IApplicationService
    {
        Task<PagedResultDto<EmployeeBalanceDto>> GetListAsync(Guid employeeId);
    }
}
