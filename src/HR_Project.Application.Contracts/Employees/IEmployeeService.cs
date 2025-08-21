using HR_Project.EmployeeVavcation;
using HR_Project.Permissions;
using HR_Project.Vacations;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace HR_Project.Employees
{
    public interface IEmployeeService 
    {
        Task<EmployeeDto> GetEmployee(Guid id);
        Task<EmployeeDto> CreateEmployeeAsync(CreateUpdateEmployeeDto iput);
        Task<EmployeeDto> UpdateEmployeeAsync(Guid id, CreateUpdateEmployeeDto input);
        Task<bool> DeleteEmployee(Guid id);
        Task<ListResultDto<EmployeeDto>> GetEmployeesList();

        //Task<ListResultDto<EmployeeVacationDto>> GetVacationsByEmployee(Guid employeeId);


        //Task<PagedResultDto<EmployeeDto>> GetListAsync(EmployeeListDto list);
       




    }
}

