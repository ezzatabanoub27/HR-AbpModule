using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_Project.Vacations
{
    public interface IVacationService
    {
        Task<VacationDto> CreateVacationAsync(CreateUpdateVacationDto input);
        Task<VacationDto> GetVacationAsync(Guid id);
        Task<VacationDto> UpdateVacationAsync(Guid id, CreateUpdateVacationDto input);
        Task<bool> DeleteVacationAsync(Guid id);

    }
}
