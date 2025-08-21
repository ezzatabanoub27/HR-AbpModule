using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HR_Project.EmployeeVavcation
{
    public interface IEmployeeVacationService:IApplicationService
    {


        Task RequestVacationAsync(CreateUpdateEmployeeVacationDto input);
        Task CancelVacationRequest(Guid employeeId, Guid vacationId);

        Task<List<EmployeeVacationDto>> GetVacationRquests();

        Task ApproveVacationRequestAsync(Guid employeeId, Guid vacationId);
        Task RejectVacationRequestAsync(Guid employeeId, Guid vacationId);


        Task UpdateVacationRequest(UpdateVacationRequestDto input);



    }
}
