using HR_Project.Balances;
using HR_Project.Basic;
using HR_Project.EmployeeBalances;
using HR_Project.Employees;
using HR_Project.EmployeeVavcation;
using HR_Project.Permissions;
using HR_Project.Vacations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace HR_Project.EmployeeVacation
{
    [RemoteService(isEnabled:true)]
    public class EmployeeVacationService : BaseAppService, IEmployeeVacationService
    {
        private readonly IRepository<VacationTypes> _repository;
        private readonly IRepository<Employee, Guid> _employeeRepository;
        private readonly IRepository<Vacation, Guid> _vacationRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<Balance, Guid> _balanceRepo;
        private readonly IRepository<EmployeeBalance> _employeeBalanceRepo;

       public EmployeeVacationService(
            IRepository<Employee, Guid> employeeRepository
            ,IRepository<Vacation,Guid>vacationRepository
           ,IRepository<VacationTypes>repoistory
           ,ICurrentUser currentUser,
            IRepository<Balance,Guid> balanceRepo,
            IRepository<EmployeeBalance> employeeBalanceRepo)
        {

            _repository = repoistory;
            _employeeRepository = employeeRepository;
            _vacationRepository = vacationRepository;
            _currentUser = currentUser;
            _balanceRepo = balanceRepo;
            _employeeBalanceRepo = employeeBalanceRepo;

        }

        public async Task ApproveVacationRequestAsync(Guid employeeId, Guid vacationId)
        {
           
            var vacationRequest = await _vacationRepository.GetAsync(vacationId);

            if (vacationRequest.Status == VacationStatus.Approved)
            {
                throw new UserFriendlyException("Vacation is already approved.");
            }

            vacationRequest.Status = VacationStatus.Approved;
            await _vacationRepository.UpdateAsync(vacationRequest, autoSave: true);

            var balanceType = await _balanceRepo.FirstOrDefaultAsync(b => b.Type == vacationRequest.Type.ToString());
            if (balanceType == null)
            {
                throw new UserFriendlyException("No balance type found for this vacation.");
            }

            var employeeBalance = await _employeeBalanceRepo.FirstOrDefaultAsync(eb =>
                eb.EmployeeId == employeeId && eb.BalanceId == balanceType.Id);

            if (employeeBalance == null)
            {
                throw new UserFriendlyException("This employee has no balance assigned for this type.");
            }

            var daysRequested = (vacationRequest.End - vacationRequest.Start).Days + 1;

            if (employeeBalance.RemainingDays < daysRequested)
            {
                throw new UserFriendlyException($"Insufficient balance. Needed: {daysRequested}, Available: {employeeBalance.RemainingDays}");
            }

            employeeBalance.RemainingDays -= daysRequested;
            await _employeeBalanceRepo.UpdateAsync(employeeBalance, autoSave: true);
        }




        public async Task CancelVacationRequest(Guid employeeId, Guid vacationId)
        {

            var existedVacation = await _vacationRepository.GetAsync(vacationId);


            var employeeWithVacation = await _repository.FirstOrDefaultAsync
                (ev => ev.EmployeeId == employeeId && ev.VacationId == vacationId);

            if (employeeWithVacation == null)
            {
                throw new UserFriendlyException("No vacation Request for this User !");
            }
            if (existedVacation.Status == VacationStatus.Approved)
            {
                throw new UserFriendlyException("Vacation Can not be Cancelled");
            }
            existedVacation.Status = VacationStatus.Cancelled;
            await _vacationRepository.UpdateAsync(existedVacation, autoSave: true);

           
        }

        



   


              [Authorize(HR_ProjectPermissions.Vacation.ViewMenu)]
        public async Task<List<EmployeeVacationDto>> GetVacationRquests()
        {

            var vacationRequests = await _repository.WithDetailsAsync(x => x.Employee,x => x.Vacation);
            var result = vacationRequests.Select(s => new EmployeeVacationDto
            {
                EmployeeId = s.EmployeeId,
                VacationId = s.VacationId,
                EmployeefirstName = s.Employee.firstName,
                EmployeesecondName = s.Employee.secondName,
                EmployeeDepartment = s.Employee.Department,
                EmployeeJob_Title = s.Employee.Job_Title,


                VacationStart = s.Vacation.Start,
                VacationEnd = s.Vacation.End,
                VacationDuration = s.Vacation.Duration,
                VacationStatus = s.Vacation.Status,
                VacationType = s.Vacation.Type
            }).ToList();

            return result;
        }

        public async Task RejectVacationRequestAsync(Guid employeeId, Guid vacationId)
        {
            var existedVacation = await _vacationRepository.GetAsync(vacationId);


            var employeeWithVacation = await _repository.FirstOrDefaultAsync
                (ev => ev.EmployeeId == employeeId && ev.VacationId == vacationId);

            if (employeeWithVacation == null)
            {
                throw new UserFriendlyException("No vacation Request for this User !");
            }
            if (existedVacation.Status == VacationStatus.Approved)
            {
                throw new UserFriendlyException("Vacation Can not be Rejected");
            }
            existedVacation.Status = VacationStatus.Rejected;
            await _vacationRepository.UpdateAsync(existedVacation, autoSave: true);
        }

        public async Task RequestVacationAsync(CreateUpdateEmployeeVacationDto input)
        {

            if (input.Start == default || input.End == default)
            {
                throw new BusinessException(HR_ProjectDomainErrorCodes.DteError);
            }

            if (input.End < input.Start)
            {
                throw new BusinessException(HR_ProjectDomainErrorCodes.Befor);
            }
            var vacation = new Vacation
            {
                Type = input.Type,
                Start = input.Start,
                End = input.End,
                Description = input.Description
            };

            await _vacationRepository.InsertAsync(vacation ,autoSave:true);
            var requestVacation = new VacationTypes
            {
                EmployeeId = input.EmployeeId,
                VacationId = vacation.Id
            };

            await _repository.InsertAsync(requestVacation ,autoSave:true);
        }




        public Task UpdateVacationRequest(UpdateVacationRequestDto input)
        {
            throw new NotImplementedException();
        }
    }
}
