using HR_Project.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace HR_Project.Vacations
{
    public class VacationService : BaseAppService, IVacationService
    {

        private readonly IRepository<Vacation, Guid> _vacRepository;

        public VacationService(IRepository<Vacation,Guid> vacRepository)
        {
            _vacRepository = vacRepository;
            
        }
        public async Task<VacationDto> CreateVacationAsync(CreateUpdateVacationDto input)
        {
            var vacation = ObjectMapper.Map<CreateUpdateVacationDto, Vacation>(input);
            var newVacation = await _vacRepository.InsertAsync(vacation);
            return ObjectMapper.Map<Vacation, VacationDto>(newVacation);

        }

        public async Task<bool> DeleteVacationAsync(Guid id)
        {
            var selectedVac = await _vacRepository.GetAsync(id);
            if (selectedVac == null)
            {
                return false;
            }
            await _vacRepository.DeleteAsync(selectedVac);
            return true;
        }

        public async Task<VacationDto> GetVacationAsync(Guid id)
        {
            var vacation = await _vacRepository.FirstOrDefaultAsync(x => x.Id == id);
            if(vacation == null)
            {
                throw new KeyNotFoundException();
            }
            return ObjectMapper.Map<Vacation, VacationDto>(vacation);

        }

        public async Task<VacationDto> UpdateVacationAsync(Guid id, CreateUpdateVacationDto input)
        {
            var existedVacation = await _vacRepository.GetAsync(id);
            if (existedVacation == null)
            {
                throw new KeyNotFoundException();
            }
            var updatVac = ObjectMapper.Map<CreateUpdateVacationDto,Vacation>(input,existedVacation);
            var updated = await _vacRepository.UpdateAsync(updatVac);
            return ObjectMapper.Map<Vacation, VacationDto>(updated);
        }
    }
}
