using HR_Project.Balances;
using HR_Project.Basic;
using HR_Project.EmployeeBalances;
using HR_Project.EmployeeVacation;
using HR_Project.EmployeeVavcation;
using HR_Project.Permissions;
using HR_Project.VacationBalances;
using HR_Project.Vacations;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace HR_Project.Employees
{
    public class EmployeeService : BaseAppService, IEmployeeService
    {
        private readonly IRepository<Employee,Guid> _empRepository;
        private readonly IRepository<Vacation, Guid> _vacRepository;
        private readonly IRepository<Balance, Guid> _balanceRepo;
        private readonly IRepository<EmployeeBalance> _employeeBalanceRepo;



        public EmployeeService(IRepository<Employee,Guid> empRepository, 
            IRepository<Vacation, Guid> vacRepository,IRepository<Balance,Guid> balanceRepo,IRepository<EmployeeBalance> employeeBalanceRepo)
        {
            _empRepository = empRepository;
            _vacRepository = vacRepository;
            _balanceRepo = balanceRepo;
            _employeeBalanceRepo = employeeBalanceRepo;


           


            
        }
        

        //[Authorize(HR_ProjectPermissions.Employees.Create)]

        public async Task<EmployeeDto>CreateEmployeeAsync(CreateUpdateEmployeeDto input)
        {
            var employee = ObjectMapper.Map<CreateUpdateEmployeeDto, Employee>(input);

            var AddedEmp = await _empRepository.InsertAsync(employee);
            await AssignDefaultBalancesToEmployeeAsync(employee.Id);



            return ObjectMapper.Map<Employee, EmployeeDto>(AddedEmp);

        }
        private async Task AssignDefaultBalancesToEmployeeAsync(Guid employeeId)
        {
            var defaultTypes = new[] { "Annual", "Sick" };

            foreach (var type in defaultTypes)
            {
                var balanceType = await _balanceRepo.FirstOrDefaultAsync(b => b.Type == type);
                if (balanceType == null)
                {
                    balanceType = new Balance
                    {
                        Type = type,
                        TotalDays = 10,
                    };
                    await _balanceRepo.InsertAsync(balanceType, autoSave: true);
                }

                var employeeBalance = new EmployeeBalance
                {
                    EmployeeId = employeeId,
                    BalanceId = balanceType.Id,
                    RemainingDays = 10
                };

                await _employeeBalanceRepo.InsertAsync(employeeBalance, autoSave: true);
            }
        }


        [Authorize(HR_ProjectPermissions.Employees.Delete)]
        public async Task<bool> DeleteEmployee(Guid id)
        {

            var employee = await _empRepository.GetAsync(id);
            if(employee == null)
            {
                return false;
            }
            await _empRepository.DeleteAsync(employee);
            return true;
        }

        public async Task<EmployeeDto> GetEmployee(Guid id)
        {

            var employee = await _empRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null)
            {
                throw new KeyNotFoundException();
            }
            return ObjectMapper.Map<Employee, EmployeeDto>(employee);
        }

        public async Task<ListResultDto<EmployeeDto>> GetEmployeesList()
        {
            var listing = (await _empRepository.GetQueryableAsync())
                .OrderBy(e => e.firstName)
                .ThenBy(e => e.secondName);

            var employees = await AsyncExecuter.ToListAsync(listing);

            return new ListResultDto<EmployeeDto>(
             ObjectMapper.Map<List<Employee>, List<EmployeeDto>>(employees));

        }


        //public async Task<ListResultDto<EmployeeVacationDto>> GetVacationsByEmployee(Guid employeeId)
        //{
        //    var existedEmployee = await _empRepository.GetAsync(employeeId);
        //    if(existedEmployee == null)
        //    {
        //        throw new KeyNotFoundException(); 
        //    }


        //}

        //public async Task<PagedResultDto<EmployeeDto>> GetListAsync(EmployeeListDto list)
        //{

        //    //////we donot apply any filtration yet ............

        //    var employees = await _empRepository.GetListAsync();

        //    return ObjectMapper.Map<Employee, EmployeeDto>(employees);
        //}
        [Authorize(HR_ProjectPermissions.Employees.Update)]

        public async Task<EmployeeDto> UpdateEmployeeAsync(Guid id, CreateUpdateEmployeeDto input)
        {
            var existedOne = await _empRepository.GetAsync(id);
            if (existedOne == null)
            {
                throw new KeyNotFoundException();                                                                                                                       
            }
            var updateEmp = ObjectMapper.Map<CreateUpdateEmployeeDto, Employee>(input,existedOne);
            var updated = await _empRepository.UpdateAsync(updateEmp ,autoSave:true);
            return ObjectMapper.Map<Employee, EmployeeDto>(updated);

        }



       


    }
}
